using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;
using System.Net;
using System;
using System.Text;


public class ClientSocket : MonoBehaviour
{
    private string iPAddress = "127.0.0.1";
    private Socket clientSocket;
    private byte[] buffer = new byte[1024];

    private Action <MessageData> OnSendResponse;

    private Queue<MessageData> queueDatas = new Queue<MessageData>();

    private bool connectedOnce = false;

    void Start()
    {
        clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        ConnectServer();
    }

    private void ConnectServer()
    {
        IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Parse(iPAddress), 10006);
        clientSocket.BeginConnect(iPEndPoint, ConnectCallBack, clientSocket);
    }

    private void ConnectCallBack(IAsyncResult ar)
    {
        Debug.Log("ar=" + ar.AsyncState + "Connected=" + clientSocket.Connected);

        try
        {
            clientSocket.EndConnect(ar);
            if(clientSocket.Connected)
            {
                if (!connectedOnce)
                {
                    connectedOnce = true;
                    Debug.Log("[ClientSocket] 第一次成功连接上服务器！");
                }
                ReceiveMessageFromServer();
            }
        }
        catch (Exception e)
        {
            Debug.Log("ConnectCallBack Error:" + e.Message);
        }
    }
    //接收来自服务器的消息
    private void ReceiveMessageFromServer()
    {
        
        clientSocket.BeginReceive(buffer,0,buffer.Length,SocketFlags.None,ReceiveCallBack,clientSocket);
    }
    //接受来自服务器消息的回调
    private void ReceiveCallBack(IAsyncResult ar)
    {
        Debug.Log("进入 ReceiveCallBack");

    try
    {
        int length = clientSocket.EndReceive(ar);
        Debug.Log("接收到字节长度: " + length);

        if (length <= 0)
        {
            Debug.LogWarning("接收到长度为0，服务端可能断开");
            return;
        }

        
        string message = Encoding.UTF8.GetString(buffer,0,length);
        MessageData messageData = LitJson.JsonMapper.ToObject<MessageData>(message);
        Debug.Log("收到服务器消息:"+messageData.msg);
        queueDatas.Enqueue(messageData);
        
        
        
        // 只有在连接仍然有效的情况下才继续接收
        if (clientSocket != null && clientSocket.Connected)
        {
            ReceiveMessageFromServer();
        }
        }
        catch(Exception e)
        {
            Debug.Log("ReceiveCallBack Error:" + e.Message);
        }
    }
// 往服务端发送消息
    public void SendMessageToServer(MessageData data, Action<MessageData> _OnSendResponse)
    {
        OnSendResponse = _OnSendResponse;
        string msg=LitJson.JsonMapper.ToJson(data);
        Debug.Log("准备发送的 JSON 数据：" + msg);
        byte[] buffer=Encoding.UTF8.GetBytes(msg);
        SendBytesMessageToServer(buffer,0,buffer.Length);
    }

    private void SendBytesMessageToServer(byte[] bytes, int offset, int length)
    {
       Debug.Log("进入发送字节方法，长度：" + length); 
        clientSocket.BeginSend(bytes,offset,length,SocketFlags.None,SendCallBack,clientSocket);
    }

    private void SendCallBack(IAsyncResult ar)
    {
       Debug.Log("进入 SendCallBack 回调");
        Debug.Log("发送结束");
        int length = clientSocket.EndSend(ar);
        Debug.Log("发送长度:"+length);
    }

    void Update()
    {
        if(queueDatas.Count>0)
        {
            MessageData messageData = queueDatas.Dequeue();
            if(OnSendResponse!=null)
            {
                OnSendResponse(messageData);
                Debug.Log("处理队列中的消息: " + messageData.msgType);
                OnSendResponse = null; // ✅ 添加这行，防止旧回调干扰
            }
           
        }
    }

    
}
