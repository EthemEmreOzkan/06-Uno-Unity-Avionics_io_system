#ifndef JOYSTICK_H
#define JOYSTICK_H

#include <Arduino.h>

#define JOY_UNUSED 255 

class Joystick {
private:
    uint8_t pinX;
    uint8_t pinY;
    uint8_t valX; 
    uint8_t valY;

public:
    Joystick(uint8_t x = JOY_UNUSED, uint8_t y = JOY_UNUSED);

    void update();
    
    uint8_t getX() const;
    uint8_t getY() const;
};

#endif