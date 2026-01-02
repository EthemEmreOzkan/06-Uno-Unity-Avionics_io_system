namespace SerialSystem.Core
{
    public interface ISerialPacket
    {
        int PacketSize { get; } 
        bool Deserialize(byte[] data); 
    }
}