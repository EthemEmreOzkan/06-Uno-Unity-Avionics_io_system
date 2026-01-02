#ifndef HORIZONDISPLAY_H
#define HORIZONDISPLAY_H

#include <Arduino.h>
#include <Wire.h>
#include <Adafruit_GFX.h>
#include <Adafruit_SSD1306.h>

class HorizonDisplay {
private:
    Adafruit_SSD1306 display; 
    void drawCompassDirection(int currentHeading, int targetAngle, String label);

public:
    HorizonDisplay(); 
    void begin();
    
    void update(int pitch, int roll, int heading, int speed, int alt, int fpmX, int fpmY); 
};

#endif