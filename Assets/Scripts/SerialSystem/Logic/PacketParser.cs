using SerialSystem.Core;

namespace SerialSystem.Logic
{
    public class PacketParser<T> where T : ISerialPacket, new()
    {
        private readonly IPacketHandler<T> _handler;
        private readonly T _packetInstance; 

        public PacketParser(IPacketHandler<T> handler)
        {
            _handler = handler;
            _packetInstance = new T(); 
        }

        public void Parse(byte[] rawData)
        {
            if (rawData == null || rawData.Length != _packetInstance.PacketSize) 
            {
                return;
            }

            T receivedPacket = new T();
            receivedPacket.Deserialize(rawData);

            _handler.HandlePacket(receivedPacket);
        }
    }
}