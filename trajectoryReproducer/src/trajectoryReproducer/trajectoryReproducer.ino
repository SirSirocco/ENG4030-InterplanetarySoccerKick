#include <stdio.h>
#include "../firmware/RoboticArm.h"
#include "trajectory.h"

#define END_FLAG "END"
#define EXTERNAL_MODE 0
#define POINT_FORMAT " %f , %f , %lu"

constexpr uint8_t AUX_SERVO_PIN = 10,
                  MAIN_SERVO_PIN = 9;
constexpr unsigned long SERIAL_BAUD_RATE = 115200,
                        SERIAL_READ_TIMEOUT_MS = 50;

RoboticArm trajectoryReproducer(MAIN_SERVO_PIN, AUX_SERVO_PIN);

Point externalPoint;
bool externalTrajectoryFinished = false;
unsigned long previousExternalMoveTime = 0,
              externalDelayMs = 0;

size_t trajectoryIndex = 0;
unsigned long previousInternalMoveTime = 0,
              internalDelayMs = 0;

void readNextPoint(void)
{
    if (Serial.available() == 0)
        return;

    String line = Serial.readStringUntil('\n');
    line.trim();

    if (line == END_FLAG || line.length() == 0)
    {
        externalTrajectoryFinished = true;
        return;
    }

    const char *lineAsCString = line.c_str();
    sscanf(lineAsCString, POINT_FORMAT, &externalPoint.x, &externalPoint.y, &externalPoint.delayMs);
    externalTrajectoryFinished = false;
}

void playExternalTrajectory(void)
{
    trajectoryReproducer.moveToPosition(externalPoint.x, externalPoint.y);
    externalDelayMs = externalPoint.delayMs;
}

void runExternalTrajectory(void)
{
    readNextPoint();
    if (externalTrajectoryFinished)
        return;
    playExternalTrajectory();
}

void runInternalTrajectory(void)
{
    const Point &point = trajectory[trajectoryIndex];
    trajectoryReproducer.moveToPosition(point.x, point.y);
    internalDelayMs = point.delayMs;
    trajectoryIndex = (trajectoryIndex + 1) % TRAJECTORY_SIZE;
}

void run(void routine(void), unsigned long now, unsigned long *previous, unsigned long delay)
{
    if (now > *previous + delay)
    {
        routine();
        *previous = now;
    }
}

void setup(void)
{
    Serial.begin(SERIAL_BAUD_RATE);
    Serial.setTimeout(SERIAL_READ_TIMEOUT_MS);
    trajectoryReproducer.begin();
}

void loop(void)
{
    unsigned long now = millis();

#if EXTERNAL_MODE
    run(runExternalTrajectory, now, &previousExternalMoveTime, externalDelayMs);
#else
    run(runInternalTrajectory, now, &previousInternalMoveTime, internalDelayMs);
#endif
}
