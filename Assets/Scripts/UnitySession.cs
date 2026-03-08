using System;
using System.Net.Sockets.Kcp;
using System.Threading;
using KcpExampleProtocol;
using KCPNet;
using UnityEngine;

namespace DefaultNamespace
{
    public class UnitySession:KCPSession<NetMsg>
    {
        protected override void OnDisconnected()
        {
            Debug.Log($"Thread:{Thread.CurrentThread.ManagedThreadId} DisConnected");
        }

        private DateTime sendTime;
        private int checkCount;
        private DateTime checkTime = DateTime.UtcNow.AddSeconds(5);
        protected override void OnUpdate(DateTime now)
        {
            if (now > checkTime)
            {
                sendTime = now;
                checkTime = now.AddSeconds(5);
                checkCount++;
                NetMsg pingMsg = new NetMsg() { type = PortoType.Ping };
                if (checkCount > 3)
                {
                    pingMsg.ping = new NetPing() { isOver = true };
                    OnReceiveMsg(pingMsg);
                }
                else
                {
                    pingMsg.ping = new NetPing() { isOver = false };
                    SendMsg(pingMsg);
                }

            }
        }

        protected override void OnReceiveMsg(NetMsg msg)
        {
            Debug.Log($"Thread:{Thread.CurrentThread.ManagedThreadId} Receive Msg");
            if (msg.type == PortoType.Ping)
            {
                if (msg.ping.isOver)
                {
                    CloseSession();
                }
                else
                {
                    checkCount = 0;
                    int delay = (int)DateTime.UtcNow.Subtract(sendTime).TotalMilliseconds;
                    Debug.Log($"Thread:{Thread.CurrentThread.ManagedThreadId} delay {delay}");
                    
                }
            }
        }

        protected override void OnConnected()
        {
            Debug.Log($"Thread:{Thread.CurrentThread.ManagedThreadId} Connected");
        }
    }
}