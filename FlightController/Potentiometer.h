#ifndef POTENTIOMETER_H
#define POTENTIOMETER_H

#include <Arduino.h>

class Potentiometer {
private:
    uint8_t _pin;
    uint8_t _val; /

public:
    Potentiometer(uint8_t pin);
    void update();
    uint8_t getValue() const;
};

#endif