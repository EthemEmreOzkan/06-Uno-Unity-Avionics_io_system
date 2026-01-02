#include "GForceManager.h"

GForceManager::GForceManager(int* pinArray, int count) {
    _ledPins = pinArray;
    _ledCount = count;
}

void GForceManager::begin() {
    for (int i = 0; i < _ledCount; i++) {
        pinMode(_ledPins[i], OUTPUT);
        digitalWrite(_ledPins[i], LOW); 
    }
    testSequence();
}

void GForceManager::setLevel(int level) {
    if (level < 0) level = 0;
    if (level > _ledCount) level = _ledCount;

    for (int i = 0; i < _ledCount; i++) {
        if (i < level) {
            digitalWrite(_ledPins[i], HIGH);
        } else {
            digitalWrite(_ledPins[i], LOW);
        }
    }
}

void GForceManager::testSequence() {
    for (int i = 0; i < _ledCount; i++) {
        digitalWrite(_ledPins[i], HIGH);
        delay(100);
    }
    for (int i = _ledCount - 1; i >= 0; i--) {
        digitalWrite(_ledPins[i], LOW);
        delay(100);
    }
}