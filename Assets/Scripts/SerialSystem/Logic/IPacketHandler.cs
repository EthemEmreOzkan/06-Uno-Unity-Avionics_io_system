namespace SerialSystem.Core
{
    public interface IPacketHandler<T>
    {
        void HandlePacket(T packet);
    }
}