#ifndef GFORCEMANAGER_H
#define GFORCEMANAGER_H

#include <Arduino.h>

class GForceManager {
private:
    int* _ledPins;   
    int _ledCount;   

public:
    GForceManager(int* pinArray, int count);
    void begin();
    void setLevel(int level);
    void testSequence();
};

#endif