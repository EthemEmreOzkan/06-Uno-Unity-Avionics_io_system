using System.Runtime.InteropServices;

namespace SerialSystem.Logic
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct OutputPacket
    {
        public byte Header;     // 0: '>'
        //--------------------------------------------------------------//
        public sbyte Pitch;     
        public sbyte Roll;    
        public byte Heading;   
        public byte Speed;     
        public byte Altitude;   
        public byte GForce;     
        public byte Vibration;  
        public byte FpmX;       // 8: Flight Path Marker X (0-255)
        public byte FpmY;       // 9: Flight Path Marker Y (0-255)
        //------------------------------------------------------------//
        
        public byte Footer;     // 10: '<'

        public int PacketSize => Marshal.SizeOf(typeof(OutputPacket));

        public void Initialize()
        {
            Header = 62; // '>'
            Footer = 60; // '<'
            
            FpmX = 127;
            FpmY = 127;
        }
    }
}