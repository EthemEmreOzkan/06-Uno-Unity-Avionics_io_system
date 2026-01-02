using UnityEngine;
using SerialSystem.Core;
using SerialSystem.Logic;
using System.Collections.Generic;

namespace SerialSystem
{
    public class SerialManager : MonoBehaviour
    {
        [SerializeField] private SerialConnector connector;
        
        public InputPacket LastPacket = new InputPacket();

        private int _packetSize;

        private void Start()
        {
            _packetSize = LastPacket.PacketSize; 
            Debug.Log($"<color=cyan>Beklenen Paket Boyutu: {_packetSize} Byte</color>");

            if (connector != null)
            {
                connector.OnDataReceived += ProcessBuffer;
            }
        }

        private void ProcessBuffer(List<byte> buffer)
        {
            while (buffer.Count >= _packetSize)
            {
                if (buffer[0] == InputPacket.HeaderByte && 
                    buffer[_packetSize - 1] == InputPacket.FooterByte)
                {
                    byte[] candidateData = buffer.GetRange(0, _packetSize).ToArray();

                    if (LastPacket.Deserialize(candidateData))
                    {
                         buffer.RemoveRange(0, _packetSize);
                    }
                    else
                    {
                        buffer.RemoveAt(0); 
                    }
                }
                else
                {
                    buffer.RemoveAt(0);
                }
            }
        }
    }
}