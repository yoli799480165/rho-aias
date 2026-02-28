using System.Net;
using System.Net.Sockets;
using System.Text;

namespace VpnTester
{
    internal class VpnClient
    {
        public async Task StartAsync(IPEndPoint endPoint, string localIp, string? route, CancellationToken token)
        {
            var tun = AdapterFactory.Create();
            await tun.RemoveAsync();
            await tun.CreateAsync();
            await tun.AddAddressAsync($"{localIp}/24");
            if (route != null)
            {
                await tun.AddRouteAsync(route, localIp);
            }
            tun.Open();
            var udp = new UdpClient();
            udp.Connect(endPoint);

            var data = new byte[] { 0xFF }.Concat(Encoding.UTF8.GetBytes(localIp)).ToArray();
            await udp.SendAsync(data, data.Length);
            Console.WriteLine($"Client is running, ip:{localIp}, name: {tun.AdapterName}, id: {tun.AdapterId}");

            _ = Task.Run(async () =>
            {
                var buf = new byte[1500];
                while (true)
                {
                    int len = tun.ReadPacket(buf);
                    if (len > 20)
                    {
                        var dstIp = new IPAddress(buf.Skip(16).Take(4).ToArray());
                        Console.WriteLine($"Read data, DstIP:{dstIp}, Len: {len}");
                        await udp.SendAsync(buf, len);
                    }
                    
                }
            });

            while (true)
            {
                var res = await udp.ReceiveAsync();
                tun.WritePacket(res.Buffer, 0, res.Buffer.Length);
            }
        }
    }
}
