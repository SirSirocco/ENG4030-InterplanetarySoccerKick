#pragma once

#include <stddef.h>

struct Point
{
    float x;
    float y;
    unsigned long delayMs;
};

// The trajectory advances in 10-degree increments from 180 to 0 degrees.
static const Point trajectory[] = {
    {-50.0f, 0.0f, 100},
    {-49.2404f, 8.6824f, 100},
    {-46.9846f, 17.1010f, 100},
    {-43.3013f, 25.0000f, 100},
    {-38.3022f, 32.1394f, 100},
    {-32.1394f, 38.3022f, 100},
    {-25.0000f, 43.3013f, 100},
    {-17.1010f, 46.9846f, 100},
    {-8.6824f, 49.2404f, 100},
    {0.0f, 50.0f, 100},
    {8.6824f, 49.2404f, 100},
    {17.1010f, 46.9846f, 100},
    {25.0000f, 43.3013f, 100},
    {32.1394f, 38.3022f, 100},
    {38.3022f, 32.1394f, 100},
    {43.3013f, 25.0000f, 100},
    {46.9846f, 17.1010f, 100},
    {49.2404f, 8.6824f, 100},
    {50.0f, 0.0f, 100},
};

constexpr size_t TRAJECTORY_SIZE = sizeof(trajectory) / sizeof(trajectory[0]);
