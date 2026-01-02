#ifndef PACKETMANAGER_H
#define PACKETMANAGER_H

#include <Arduino.h>

struct __attribute__((packed)) DataPacket {
    byte startByte = '*';   // Header
    byte joy1X;              // Veri okunduğu değerden 4'e bölünerek int16 durumundan kurtularak 2byte yerine 1 byte'a azaldı bu da totale tek joystick ile toplam pakette 2 azaltma ile optimizasyon sağladı.
    byte joy1Y;   
    byte joy2Y;           
    byte potVal;
    byte endByte = '#';     // Footer
};

#endif
