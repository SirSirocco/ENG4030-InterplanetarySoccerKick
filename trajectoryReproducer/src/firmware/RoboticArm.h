#pragma once

#include <Servo.h>
#include <stdint.h>

class RoboticArm
{
public:
    RoboticArm(uint8_t pinMainServo, uint8_t pinAuxiliaryServo);
    void begin(void);
    void moveToPosition(float x, float y);

private:
    void setAuxiliaryServo(float theta1Radians);
    void setMainServo(float theta0Radians);
    void setServos(float theta0Radians, float theta1Radians);

    Servo _mainServo;
    Servo _auxiliaryServo;
    uint8_t _pinMainServo;
    uint8_t _pinAuxiliaryServo;
};
