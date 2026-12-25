// SPDX-License-Identifier: MPL-2.0
using System;
using System.Net;
using System.Net.Sockets;

namespace SupraInstaller {
// One bounded TCP attempt to the explicitly supplied endpoint; no polling or automatic retry.
static class TcpConnection {
    internal const int TimeoutMs=6000;
    internal static TcpClient Once(IPAddress ip,int port){
        var client=new TcpClient(AddressFamily.InterNetwork);
        try{
            var pending=client.BeginConnect(ip,port,null,null);
            using(var handle=pending.AsyncWaitHandle){
                if(!handle.WaitOne(TimeoutMs))throw new SocketException((int)SocketError.TimedOut);
            }
            client.EndConnect(pending);
            return client;
        }catch{client.Close();throw;}
    }
}
}
