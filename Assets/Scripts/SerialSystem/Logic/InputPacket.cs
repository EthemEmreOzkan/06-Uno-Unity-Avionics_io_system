using System.Runtime.InteropServices;
using SerialSystem.Core;

namespace SerialSystem.Logic
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct InputPacket : ISerialPacket
    {
        public byte Header;
        public byte X;
        public byte Y;
        public byte SecondY;
        public byte pot;
        public byte Footer;

        public const byte HeaderByte = 42; // '*'
        public const byte FooterByte = 35; // '#'
        
        public int PacketSize => Marshal.SizeOf(typeof(InputPacket));

        public bool Deserialize(byte[] data)
        {
            if (data == null || data.Length < PacketSize) return false;

            if (data[0] != HeaderByte || data[5] != FooterByte) 
            {
                return false; 
            }

            Header = data[0];
            X = data[1];
            Y = data[2];
            SecondY = data[3];
            pot = data[4];
            Footer = data[5];

            return true; 
        }
    }
}