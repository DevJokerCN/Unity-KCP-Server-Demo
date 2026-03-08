using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using KcpExampleProtocol;
using KCPNet;
using UnityEngine;

public class NetSvr : MonoBehaviour
{
    // Start is called before the first frame update
    public string ip="192.168.123.223";
    private KCPNet<UnitySession, NetMsg> client;
    void Start()
    {
        client = new KCPNet<UnitySession, NetMsg>();
        client.StartAsClient(ip,17666);
        client.Connect2Server(200, 500);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            client.CloseClientSession();
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            client.clientSession.SendMsg(new NetMsg()
            {
                info = "测试数据",
                type=PortoType.CUSTOM
            });
        }
    }
}
