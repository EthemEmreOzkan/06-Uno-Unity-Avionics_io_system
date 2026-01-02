#include "Joystick.h"
#include "PacketManager.h"
#include "Potentiometer.h"
#include "HorizonDisplay.h" 
#include "GForceManager.h" 

// #define DEBUG_MODE  

// --- DONANIM ---
Joystick joy1(A0, A1); 
Joystick joy2(JOY_UNUSED, A2); 
Potentiometer pot1(A3); 
HorizonDisplay horizon;

int gForcePins[] = {2, 3, 4, 5, 6};
GForceManager gManager(gForcePins, 5);

#define VIB_PIN 9 

DataPacket txPacket; 

// --- ALINACAK PAKET ---
struct __attribute__((packed)) OutputPacket {
    byte header;    // 0
    int8_t pitch;   // 1
    int8_t roll;    // 2
    byte heading;   // 3
    byte speed;     // 4
    byte altitude;  // 5
    byte gForce;    // 6
    byte vibration; // 7
    byte fpmX;      // 8
    byte fpmY;      // 9
    byte footer;    // 10
};
OutputPacket rxPacket;

unsigned long lastTime = 0; 
const int interval = 20; 

void setup() {
    Serial.begin(115200);
    Serial.setTimeout(10); 
    
    pinMode(VIB_PIN, OUTPUT);
    analogWrite(VIB_PIN, 0); 

    horizon.begin(); 
    gManager.begin(); 
    
    #ifdef DEBUG_MODE
    delay(1000);
    #endif
}

void loop() {
    checkUnityData();

    if (millis() - lastTime >= interval) {
        lastTime = millis(); 

        joy1.update();
        joy2.update(); 
        pot1.update(); 

txPacket.startByte = '*'; 
txPacket.joy1X = joy1.getX();
txPacket.joy1Y = joy1.getY();
txPacket.joy2Y = joy2.getY(); 
txPacket.potVal = pot1.getValue();
txPacket.endByte = '#';   

        #ifdef DEBUG_MODE
            // --- İNSAN OKUYABİLİR FORMAT (SERIAL MONITOR) ---
            Serial.print("J1_X: "); Serial.print(txPacket.joy1X);
            Serial.print("\t J1_Y: "); Serial.print(txPacket.joy1Y);
            Serial.print("\t J2_Y: "); Serial.print(txPacket.joy2Y);
            Serial.print("\t POT: "); Serial.println(txPacket.potVal);
        #else
            // --- UNITY İÇİN BINARY FORMAT ---
            Serial.write((uint8_t*)&txPacket, sizeof(txPacket));
        #endif
    }
}

void checkUnityData() {
    if (Serial.available() >= sizeof(OutputPacket)) {
        
        if (Serial.peek() == '>') {
            
            Serial.readBytes((char*)&rxPacket, sizeof(OutputPacket));

            if (rxPacket.footer == '<') {
                
                horizon.update(
                    rxPacket.pitch, 
                    rxPacket.roll, 
                    rxPacket.heading, 
                    rxPacket.speed, 
                    rxPacket.altitude,
                    rxPacket.fpmX, 
                    rxPacket.fpmY  
                );

                int gLevel = rxPacket.gForce / 45; 
                gManager.setLevel(gLevel); 

                if (rxPacket.vibration < 20) {
                    analogWrite(VIB_PIN, 0); 
                } else {
                    analogWrite(VIB_PIN, rxPacket.vibration);
                }
                #ifdef DEBUG_MODE
                Serial.print("Recv -> Pitch: "); Serial.println(rxPacket.pitch);
                #endif
            }
        } 
        else {
            Serial.read(); 
        }
    }
}