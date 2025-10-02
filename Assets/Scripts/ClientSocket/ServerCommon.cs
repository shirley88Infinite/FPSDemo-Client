using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    public class MessageData
    {
        //消息内容
        public string msg;
        public MessageType msgType;

        //消息类型
    }
    public enum MessageType
    {
        Register,
        Login,
    }

