#include "Joystick.h"

Joystick::Joystick(uint8_t x, uint8_t y) {
    pinX = x;
    pinY = y;
    
    valX = 0; 
    valY = 0;

    if (pinX != JOY_UNUSED) pinMode(pinX, INPUT);
    if (pinY != JOY_UNUSED) pinMode(pinY, INPUT);
}

void Joystick::update() {

    if (pinX != JOY_UNUSED) {
        valX = analogRead(pinX) >> 2; 
    } else {
        valX = 127; 
    }
    if (pinY != JOY_UNUSED) {
        valY = analogRead(pinY) >> 2;
    } else {
        valY = 127; 
    }
}

uint8_t Joystick::getX() const {
    return valX;
}

uint8_t Joystick::getY() const {
    return valY;
}