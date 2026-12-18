#include <Adafruit_MPU6050.h>
#include <Adafruit_Sensor.h>
#include <Wire.h>

#define BAUD 115200
#define FLAG_END "END_KICK"
#define FLAG_START "START_KICK"
#define PRINT_INTERVAL 250
#define SAMPLE_DELAY 2
#define SEPARATOR ","
#define SETUP_DELAY 10
#define THRESHOLD 40.0 // Resultant acceleration threshold to trigger recording
#define TOTAL 200
#define TRUE 1

Adafruit_MPU6050 mpu;

float ax_array[TOTAL];
float ay_array[TOTAL];
float az_array[TOTAL];
float horizontal_angle = 0.0; // degrees
float vertical_angle = 0.0;   // degrees
unsigned long lastReadTime = 0;

void setup(void) {
  Serial.begin(BAUD);
  while (!Serial)
    delay(SETUP_DELAY);

  if (!mpu.begin()) {
    Serial.println("MPU6050 not found! Check the connections.");
    while (TRUE)
      delay(SETUP_DELAY);
  } else
    Serial.println("MPU initialized successfully!");

  mpu.setAccelerometerRange(MPU6050_RANGE_16_G);
  mpu.setFilterBandwidth(MPU6050_BAND_21_HZ);
}

void record(void) {
  sensors_event_t a, g, temp;

  for (int i = 0; i < TOTAL; i++) {
    mpu.getEvent(&a, &g, &temp);
    ax_array[i] = a.acceleration.x;
    ay_array[i] = a.acceleration.y;
    az_array[i] = a.acceleration.z;
    delay(SAMPLE_DELAY);
  }

  // Finds the exact index of the acceleration peak within the recorded window
  int peak_index = 0;
  float max_res = 0;

  for (int i = 0; i < TOTAL; i++) {
    float res = sqrt(sq(ax_array[i]) + sq(ay_array[i]) + sq(az_array[i]));
    if (res > max_res) {
      max_res = res;
      peak_index = i;
    }
  }

  // Computes the vertical and horizontal angles strictly at the moment of the
  // peak
  float p_x = ax_array[peak_index];
  float p_y = ay_array[peak_index];
  float p_z = az_array[peak_index];

  vertical_angle = atan2(p_y, p_z) * 180.0 / PI;
  horizontal_angle = atan2(p_x, p_z) * 180.0 / PI;
}

void send(void) {
  Serial.println(FLAG_START);

  // Sends only the two angles on the first line after the start marker
  Serial.print(horizontal_angle);
  Serial.print(SEPARATOR);
  Serial.println(vertical_angle);

  // Sends the sequence of sample data
  for (int i = 0; i < TOTAL; i++) {
    Serial.print(ax_array[i]);
    Serial.print(SEPARATOR);
    Serial.print(ay_array[i]);
    Serial.print(SEPARATOR);
    Serial.println(az_array[i]);
  }

  Serial.println(FLAG_END);
}

void loop(void) {
  sensors_event_t a, g, temp;

  mpu.getEvent(&a, &g, &temp);

  float current_res =
      sqrt(sq(a.acceleration.x) + sq(a.acceleration.y) + sq(a.acceleration.z));

  if (current_res >= THRESHOLD) {
    record();
    send();
  }

  delay(SAMPLE_DELAY);
}
