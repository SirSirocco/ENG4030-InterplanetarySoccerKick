#include <math.h>
#include "RoboticArm.h"
#include "RoboticArm.config.h"

constexpr float auxAngleAdjust = AUX_ARM_ANGLE_ALLIGNED,
                auxAngleMax = AUX_ARM_ANGLE_MAX,
                auxAngleMin = AUX_ARM_ANGLE_MIN,
                cosLimit = 1.0f,
                l0 = MAIN_ARM_LENGTH,
                l1 = AUX_ARM_LENGTH,
                mainAngleMax = MAIN_ARM_ANGLE_MAX,
                mainAngleMin = MAIN_ARM_ANGLE_MIN;

static float radiansToDegrees(float radians)
{
    return radians * 180.0f / PI;
}

static float calculateTheta1Radians(float x, float y)
{
    float cosTheta1 = (x * x + y * y - l0 * l0 - l1 * l1) / (2.0f * l0 * l1);
    cosTheta1 = constrain(cosTheta1, -cosLimit, cosLimit);
    return acos(cosTheta1);
}

static float calculateTheta0Radians(float x, float y, float theta1Radians)
{
    return atan2(y, x) - atan2(l1 * sin(theta1Radians), l0 + l1 * cos(theta1Radians));
}

RoboticArm::RoboticArm(uint8_t pinMainServo, uint8_t pinAuxiliaryServo)
    : _pinMainServo(pinMainServo),
      _pinAuxiliaryServo(pinAuxiliaryServo) {}

void RoboticArm::begin(void)
{
    _mainServo.attach(_pinMainServo);
    _auxiliaryServo.attach(_pinAuxiliaryServo);
}

void RoboticArm::moveToPosition(float x, float y)
{
    float theta1Radians = calculateTheta1Radians(x, y);
    float theta0Radians = calculateTheta0Radians(x, y, theta1Radians);
    setServos(theta0Radians, theta1Radians);
}

void RoboticArm::setServos(float theta0Radians, float theta1Radians)
{
    setMainServo(theta0Radians);
    setAuxiliaryServo(theta1Radians);
}

void RoboticArm::setMainServo(float theta0Radians)
{
    float mainAngle = constrain(radiansToDegrees(theta0Radians), mainAngleMin, mainAngleMax);
    _mainServo.write(static_cast<int>(roundf(mainAngle)));
}

void RoboticArm::setAuxiliaryServo(float theta1Radians)
{
    float auxiliaryAngle = constrain(radiansToDegrees(theta1Radians) + auxAngleAdjust, auxAngleMin, auxAngleMax);
    _auxiliaryServo.write(static_cast<int>(roundf(auxiliaryAngle)));
}
