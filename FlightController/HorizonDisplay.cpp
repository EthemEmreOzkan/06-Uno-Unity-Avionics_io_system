#include "HorizonDisplay.h"

#define SCREEN_WIDTH 128
#define SCREEN_HEIGHT 64
#define OLED_RESET    -1

HorizonDisplay::HorizonDisplay() : display(SCREEN_WIDTH, SCREEN_HEIGHT, &Wire, OLED_RESET) {}

void HorizonDisplay::begin() {
    if(!display.begin(SSD1306_SWITCHCAPVCC, 0x3C)) {
        // Hata
    }
    display.clearDisplay();
    display.display();
}

void HorizonDisplay::update(int pitch, int roll, int headingRaw, int speedByte, int altByte, int fpmX_Byte, int fpmY_Byte) {
    display.clearDisplay();

    // ==========================================
    // 1. YAPAY UFUK (AYNI)
    // ==========================================
    float angle = roll * DEG_TO_RAD;
    int lineLength = 120;
    int centerY = 32 + pitch; 
    int centerX = 64;

    int x0 = centerX - cos(angle) * lineLength;
    int y0 = centerY - sin(angle) * lineLength;
    int x1 = centerX + cos(angle) * lineLength;
    int y1 = centerY + sin(angle) * lineLength;

    display.drawLine(x0, y0, x1, y1, SSD1306_WHITE);

    // ==========================================
    // 2. FPM (FLIGHT PATH MARKER) - YENİ EKLENTİ
    // ==========================================
    // Unity'den gelen 0-255 verisini ekran koordinatlarına çeviriyoruz.
    // Merkez (127) -> Ekranın ortası (64, 32) olsun.
    // Hassasiyet: 127'den ne kadar uzaklaşırsa ekranda o kadar kaysın.
    // Örnek: +- 40 piksel hareket alanı verelim.
    
    int fpmScreenX = map(fpmX_Byte, 0, 255, 64 - 30, 64 + 30);
    // Y ekseni ekranlarda terstir (aşağı indikçe artar), bu yüzden map'i tersliyoruz veya Unity'den ters yolluyoruz.
    // Standart: Unity yukarı (+), Ekran yukarı (-). 
    int fpmScreenY = map(fpmY_Byte, 0, 255, 32 + 30, 32 - 30); 

    // Çizgiyi kesik kesik yaparsak daha "HUD" gibi durur ama düz çizgi de olur.
    // Merkezden (Uçak burnu) FPM noktasına çizgi (Okun sapı)
    display.drawLine(64, 32, fpmScreenX, fpmScreenY, SSD1306_WHITE);

    // Ucuna Yuvarlak (Hedef noktası)
    display.drawCircle(fpmScreenX, fpmScreenY, 3, SSD1306_WHITE);
    // İstersen içine bir nokta daha koyabilirsin
    // display.drawPixel(fpmScreenX, fpmScreenY, SSD1306_WHITE);


    // ==========================================
    // 3. HUD BİLGİLERİ (AYNI)
    // ==========================================
    display.setTextColor(SSD1306_WHITE);
    display.setTextSize(1);

    // SPEED
    int realSpeed = speedByte * 10; 
    display.setCursor(0, 0); 
    display.print("SPD "); display.print(realSpeed);

    // ALTITUDE
    int realAltitude = altByte * 100;
    int digits = 1;
    if (realAltitude > 9) digits = 2;
    if (realAltitude > 99) digits = 3;
    if (realAltitude > 999) digits = 4;
    if (realAltitude > 9999) digits = 5;

    int textWidth = (digits + 7) * 6; 
    int altX = 128 - textWidth; 
    display.setCursor(altX, 0); 
    display.print("ALT "); display.print(realAltitude); display.print(" FT");

    // ==========================================
    // 4. KAYAN PUSULA & UÇAK SİMGESİ (AYNI)
    // ==========================================
    // Pusula Arkaplanı
    display.fillRect(0, 54, 128, 10, SSD1306_BLACK); 
    display.drawLine(0, 54, 128, 54, SSD1306_WHITE); 
    display.fillTriangle(62, 55, 66, 55, 64, 58, SSD1306_WHITE);

    int trueHeading = map(headingRaw, 0, 255, 0, 360);
    drawCompassDirection(trueHeading, 0, "N");   
    drawCompassDirection(trueHeading, 90, "E");  
    drawCompassDirection(trueHeading, 180, "S"); 
    drawCompassDirection(trueHeading, 270, "W"); 

    // Sabit Uçak Simgesi (En üste çizilsin ki çizgi bunun altından çıksın)
    // FPM çizgisinin uçağın üstüne binmemesi için buraya 'fillRect' ile temizlik atabilirsin ama gerek yok.
    display.fillCircle(64, 32, 2, SSD1306_BLACK); 
    display.drawCircle(64, 32, 2, SSD1306_WHITE); 
    display.drawLine(44, 32, 60, 32, SSD1306_WHITE); 
    display.drawLine(68, 32, 84, 32, SSD1306_WHITE); 
    display.drawLine(64, 28, 64, 32, SSD1306_WHITE); 

    display.display();
}

void HorizonDisplay::drawCompassDirection(int currentHeading, int targetAngle, String label) {
    int diff = targetAngle - currentHeading;
    if (diff < -180) diff += 360;
    if (diff > 180) diff -= 360;
    int xPos = 64 + (diff * 1.5);
    if (xPos > -10 && xPos < 138) { 
        display.setCursor(xPos - 3, 56); 
        display.print(label);
        display.drawLine(xPos, 54, xPos, 55, SSD1306_WHITE); 
    }
}