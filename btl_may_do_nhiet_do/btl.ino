#include <WiFi.h>
#include <PubSubClient.h>
#include <Wire.h>
#include <Adafruit_MLX90614.h>
#include <Adafruit_SSD1306.h>
#include <freertos/FreeRTOS.h>
#include <freertos/task.h>
#include <freertos/semphr.h>

const char* ssid = "1";
const char* password = "quy132003";
const char* mqtt_server = "10.136.237.15";  // Node-RED IP

WiFiClient espClient;
PubSubClient client(espClient);

Adafruit_MLX90614 mlx = Adafruit_MLX90614();
#define SCREEN_WIDTH 128
#define SCREEN_HEIGHT 64
Adafruit_SSD1306 display(SCREEN_WIDTH, SCREEN_HEIGHT, &Wire, -1);

//Button 
#define BUTTON_PIN 17                 
#define DEBOUNCE_DELAY 50              // chống rung

float lastTemp = NAN;
float lastAmbient = NAN;
float analogVoltage = 0.0;
int digitalValue = 0;
bool isMeasuring = false;
String currentStatus = "Wait...";

SemaphoreHandle_t xMutex;

// Hiệu chuẩn
float userOffset = 1.8;   // offset hiệu chỉnh thân nhiệt
float emaTemp = NAN;
const float EMA_ALPHA = 0.25;
// trạng thái nhiệt độ
float lastStableTemp = NAN;       // Giá trị đã chốt
float candidateTemp = NAN;        // Giá trị đang theo dõi
unsigned long stableStartTime = 0;

const float TEMP_STEP = 0.2;       // bước 0.5°C
const unsigned long STABLE_TIME_MS = 1000; // ổn định 1s
float round01(float x) {
  return round(x * 10.0f) / 10.0f;
}
//trạng thái nút bấm 
bool lastButtonState = HIGH;
bool currentButtonState = HIGH;
unsigned long lastDebounceTime = 0;

// loc trung vi
float median(float a[], int n) { // sắp xếp mảng insertionSort
  for (int i = 1; i < n; i++) {
    float key = a[i]; // ví dụ a = [4, 3, 1, 5, 7, 9, 6, 2] 
    int j = i - 1;
    while (j >= 0 && a[j] > key) {
       a[j + 1] = a[j]; 
       j--; 
    } 
    a[j + 1] = key;
  }
  // Bubble sort
  // for (int i = 0; i < n - 1; i++) {
  //   for (int j = i + 1; j < n; j++) {
  //     if (a[i] > a[j]) {
  //       float temp = a[i];
  //       a[i] = a[j];
  //       a[j] = temp;
  //     }
  //   }
  // }
  return (n % 2) ? a[n/2] : (a[n/2 - 1] + a[n/2]) / 2.0; // lẻ thì lấy số ở giữa , chẳn thì 2 số giữa chia đôi
}

// OLED 
void showOLED(float temp, float voltage, int adc, const String &status) {
  display.clearDisplay();
  display.setTextSize(1);
  display.setTextColor(SSD1306_WHITE);

  display.setCursor(0, 0);
  display.println("Thermo IoT Monitor");
  display.drawLine(0, 10, 127, 10, SSD1306_WHITE);

  display.setCursor(0, 18);
  if (!isnan(temp)) display.printf("Body: %.1f C", temp);
  else display.print("Body: --- C");

  display.setCursor(0, 32);
  display.printf("ADC: %d  V: %.2f", adc, voltage);

  display.setCursor(0, 46);
  display.printf("Status: %s", status.c_str());
  display.display();
}

//WiFi
void setup_wifi() {
  Serial.print("Connecting WiFi ");
  WiFi.begin(ssid, password);
  int tries = 0;
  while (WiFi.status() != WL_CONNECTED && tries < 40) {
    delay(500);
    Serial.print(".");
    tries++;
  }
  if (WiFi.status() == WL_CONNECTED) {
    Serial.println("\nWiFi connected!");
    Serial.println(WiFi.localIP());
  } else {
    Serial.println("\nWiFi failed to connect (continuing offline).");
  }
}

// MQTT
void callback(char* topic, byte* payload, unsigned int length) {
  String msg;
  for (unsigned int i = 0; i < length; i++) msg += (char)payload[i];
  msg.trim();

  String t = String(topic);
  t.toLowerCase();

  if (t.endsWith("thermo/control") || t.endsWith("/control")) {
    if (msg.equalsIgnoreCase("ON") || msg.equalsIgnoreCase("START")) {
      isMeasuring = true;
      xSemaphoreTake(xMutex, portMAX_DELAY);
      currentStatus = "Measuring (MQTT)";
      xSemaphoreGive(xMutex);

      // Gửi ACK qua Serial để WinForm biết
      Serial.println("ACK:START");
    } 
    else if (msg.equalsIgnoreCase("OFF") || msg.equalsIgnoreCase("STOP")) {
      isMeasuring = false;
      xSemaphoreTake(xMutex, portMAX_DELAY);
      currentStatus = "Stopped (MQTT)";
      xSemaphoreGive(xMutex);

      Serial.println("ACK:STOP");
    }
  }
  else if (t.endsWith("thermo/status")) {
    xSemaphoreTake(xMutex, portMAX_DELAY);
    currentStatus = msg;
    xSemaphoreGive(xMutex);
  }
}

// void reconnect() {
//   while (!client.connected()) {
//     if (client.connect("ESP32_Thermo")) {
//       client.subscribe("thermo/control");
//       client.subscribe("thermo/status");
//       Serial.println("MQTT Reconnected");
//     } else {
//       delay(3000);
//     }
//   }
// }

//Sensor Task
void SensorTask(void *pvParameters) {
  const int N_SAMPLES = 5;
  float mlxBuf[N_SAMPLES];

  while (1) {

    if (isMeasuring) {

      /* 1. LẤY MẪU + MEDIAN*/
      for (int i = 0; i < N_SAMPLES; i++) {
        mlxBuf[i] = mlx.readObjectTempC();
        vTaskDelay(pdMS_TO_TICKS(60));
      }

      float raw = median(mlxBuf, N_SAMPLES);

      /* 2. EMA */
      if (isnan(emaTemp)) emaTemp = raw;
      else emaTemp = EMA_ALPHA * raw + (1.0f - EMA_ALPHA) * emaTemp;

      float ambient = mlx.readAmbientTempC();
      float bodyRaw = emaTemp + userOffset;

      if (bodyRaw < 20.0f || bodyRaw > 50.0f)
        bodyRaw = NAN;

      /*  3. ỔN ĐỊNH + LÀM TRÒN 0.5  */
      float bodyStable = NAN;
      unsigned long now = millis();

      if (!isnan(bodyRaw)) {
        float rounded = round01(bodyRaw);

        if (isnan(candidateTemp) || fabs(rounded - candidateTemp) >= TEMP_STEP) {
          candidateTemp = rounded;
          stableStartTime = now;
        } else {
          if ((now - stableStartTime) >= STABLE_TIME_MS) {
            if (isnan(lastStableTemp) || fabs(candidateTemp - lastStableTemp) >= TEMP_STEP) {
              lastStableTemp = candidateTemp;
              bodyStable = lastStableTemp;
            }
          }
        }
      }

      /* 4. ADC & VOLTAGE (CHỈ KHI ỔN ĐỊNH)*/
      if (!isnan(bodyStable)) {
        int mapped = map((int)(bodyStable * 100.0f), 2000, 5000, 0, 4095);
        mapped = constrain(mapped + random(-10, 10), 0, 4095);
        digitalValue = mapped;
        analogVoltage = (digitalValue * 3.3f) / 4095.0f;
      } else {
        digitalValue = 0;
        analogVoltage = 0.0f;
      }

      /* 5. CẬP NHẬT BIẾN CHUNG */
      xSemaphoreTake(xMutex, portMAX_DELAY);
      lastTemp = bodyStable;
      lastAmbient = ambient;
      xSemaphoreGive(xMutex);

      /*  6. MQTT – CHỈ KHI CÓ GIÁ TRỊ ỔN ĐỊNH  */
      if (!isnan(bodyStable) && client.connected()) {
        char buf[16];

        snprintf(buf, sizeof(buf), "%.1f", bodyStable);
        client.publish("thermo/body", buf);

        snprintf(buf, sizeof(buf), "%d", digitalValue);
        client.publish("thermo/adc", buf);

        snprintf(buf, sizeof(buf), "%.3f", analogVoltage);
        client.publish("thermo/voltage", buf);
      }

      /* 7. SERIAL NODE-RED / WINFORM */
      char line[128];

      if (!isnan(bodyStable)) {
        snprintf(line, sizeof(line), "TEMP:%.1f,AMBIENT:%.1f,ADC:%d,VOLT:%.3f\n",bodyStable, ambient, digitalValue, analogVoltage);
      } else {
        snprintf(line, sizeof(line),"TEMP:NaN,AMBIENT:%.1f,ADC:0,VOLT:0.000\n",ambient);
      }
      Serial.print(line);
    }
    vTaskDelay(pdMS_TO_TICKS(300));
  }
}

//  Serial Command Handling 
void handleSerialCommands() {
  while (Serial.available()) {
    String cmd = Serial.readStringUntil('\n');
    cmd.trim();
    if (cmd.length() == 0) continue;

    if (cmd.equalsIgnoreCase("START") || cmd.equalsIgnoreCase("ON")) {
      isMeasuring = true;
      xSemaphoreTake(xMutex, portMAX_DELAY);
      currentStatus = "Measuring (WinForm)";
      xSemaphoreGive(xMutex);

      Serial.println("ACK:START");
      if (client.connected()) client.publish("thermo/control", "ON");
    } 
    else if (cmd.equalsIgnoreCase("STOP") || cmd.equalsIgnoreCase("OFF")) {
      isMeasuring = false;
      xSemaphoreTake(xMutex, portMAX_DELAY);
      currentStatus = "Stopped (WinForm)";
      xSemaphoreGive(xMutex);

      Serial.println("ACK:STOP");
      if (client.connected()) client.publish("thermo/control", "OFF");
    } 
    else {
      Serial.print("UNKNOWN_CMD:");
      Serial.println(cmd);
    }
  }
}

// =================== Physical Button Task ===================
void ButtonTask(void *pvParameters) {
  pinMode(BUTTON_PIN, INPUT_PULLUP);

  while (1) {
    int reading = digitalRead(BUTTON_PIN);

    if (reading != lastButtonState) {
      lastDebounceTime = millis();
    }

    if ((millis() - lastDebounceTime) > DEBOUNCE_DELAY) {
      if (reading != currentButtonState) {
        currentButtonState = reading;

        if (currentButtonState == LOW) {  // Nhấn nút (LOW vì pull-up)
          isMeasuring = !isMeasuring;     // Toggle

          xSemaphoreTake(xMutex, portMAX_DELAY);
          currentStatus = isMeasuring ? "Measuring (BUTTON)" : "Stopped (BUTTON)";
          xSemaphoreGive(xMutex);

          // Đồng bộ ngay lập tức cho cả MQTT và Serial
          if (client.connected()) {
            client.publish("thermo/control", isMeasuring ? "ON" : "OFF");
          }
          Serial.println(isMeasuring ? "ACK:START" : "ACK:STOP");

          Serial.println(isMeasuring ? "BUTTON → START" : "BUTTON → STOP");
        }
      }
    }
    lastButtonState = reading;
    vTaskDelay(10 / portTICK_PERIOD_MS);
  }
}

// OLED Task 
void OLEDTask(void *pvParameters) {
  while (1) {
    xSemaphoreTake(xMutex, portMAX_DELAY);
    float t = lastTemp;
    float v = analogVoltage;
    int adc = digitalValue;
    String st = currentStatus;
    xSemaphoreGive(xMutex);

    showOLED(t, v, adc, st);
    vTaskDelay(500 / portTICK_PERIOD_MS);
  }
}

void setup() {
  Serial.begin(115200);
  Wire.begin();
  if (!mlx.begin()) {
    Serial.println("Lỗi: Không thấy cảm biến MLX90614!!");
    //while (1) delay(500);
  }
  if (!display.begin(SSD1306_SWITCHCAPVCC, 0x3C)) {
    Serial.println("OLED chưa thấy");
  } else {
    display.clearDisplay();
    display.display();
  }

  setup_wifi();
  client.setServer(mqtt_server, 1883);
  client.setCallback(callback);

  xMutex = xSemaphoreCreateMutex();

  // Tạo các task
  xTaskCreatePinnedToCore(SensorTask, "SensorTask", 4096, NULL, 1, NULL, 0);
  xTaskCreatePinnedToCore(OLEDTask,   "OLEDTask",   4096, NULL, 1, NULL, 1);
  xTaskCreatePinnedToCore(ButtonTask, "ButtonTask", 3072, NULL, 2, NULL, 1); 

  Serial.println("==================================================");
  Serial.println("Hệ thống ok!");
  Serial.println("Nut nhan vat ly dieu khien");
  Serial.println("Bật/Tắt bằng nút nhấn");
  Serial.println("==================================================");
}

// =================== NON-BLOCKING LOOP ===================
unsigned long lastMqttReconnectAttempt = 0;

void loop() {
  // 1. Kiểm tra WiFi
  if (WiFi.status() == WL_CONNECTED) {
    // 2. Kiểm tra MQTT
    if (!client.connected()) {
      unsigned long now = millis();
      // Chỉ thử kết nối lại mỗi 5 giây (thay vì chặn cứng)
      if (now - lastMqttReconnectAttempt > 5000) {
        lastMqttReconnectAttempt = now;
        // Thử kết nối lại 1 lần
        if (client.connect("ESP32_Thermo")) {
          client.subscribe("thermo/control");
          client.subscribe("thermo/status");
          Serial.println("MQTT Reconnected (Non-blocking)");
        }
      }
    } else {
      // Nếu đã kết nối thì duy trì
      client.loop();
    }
  }

  // 3. LUÔN LUÔN xử lý lệnh Serial (Dù có mạng hay không)
  handleSerialCommands();
  
  delay(10); // Nghỉ nhẹ để CPU không quá tải
}