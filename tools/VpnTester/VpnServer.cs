using System.Net;
using System.Net.Sockets;
using System.Text;

namespace VpnTester
{
    internal class VpnServer
    {
        public async Task StartAsync(IPEndPoint endPoint, string localIp, CancellationToken token)
        {
            var tun = AdapterFactory.Create();
            await tun.RemoveAsync();
            await tun.CreateAsync();
            await tun.AddAddressAsync($"{localIp}/24");
            tun.Open();
            var udp = new UdpClient(endPoint);
            Console.WriteLine($"Server is running, ip: {localIp}:8024, name: {tun.AdapterName}, id: {tun.AdapterId}");
            var clientMap = new Dictionary<string, IPEndPoint>();

            _ = Task.Run(async () =>
            {
                var buf = new byte[1500];
                while (!token.IsCancellationRequested)
                {
                    var len = tun.ReadPacket(buf);
                    if (len >= 20)
                    {
                        var dstIp = new IPAddress(buf.Skip(16).Take(4).ToArray());
                        Console.WriteLine($"Read data, DstIP:{dstIp}, Len: {len}");
                        if (clientMap.TryGetValue(dstIp.ToString(), out var ep))
                            await udp.SendAsync(buf, len, ep);
                    }
                }
            });

            while (!token.IsCancellationRequested)
            {
                var res = await udp.ReceiveAsync();
                if (res.Buffer.Length > 1 && res.Buffer[0] == 0xFF)
                {
                    var ip = Encoding.UTF8.GetString(res.Buffer[1..]);
                    Console.WriteLine($"Client connect, ip: {res.RemoteEndPoint.Address}, vpnip: {ip}");
                    clientMap.TryAdd(ip, res.RemoteEndPoint);
                    continue;
                }
                tun.WritePacket(res.Buffer, 0, res.Buffer.Length);
            }
            tun.Close();
        }
    }
}
