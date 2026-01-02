#include "Potentiometer.h"

Potentiometer::Potentiometer(uint8_t pin) {
    _pin = pin;
    _val = 0;
    
    pinMode(_pin, INPUT);
}

void Potentiometer::update() {
    _val = analogRead(_pin) >> 2;
}

uint8_t Potentiometer::getValue() const {
    return _val;
}