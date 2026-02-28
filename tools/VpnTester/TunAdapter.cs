using System.Runtime.InteropServices;

namespace VpnTester
{
    internal interface ITunAdapter
    {
        string AdapterName { get; }
        int AdapterId { get; }
        Task RemoveAsync();
        Task CreateAsync();
        Task AddAddressAsync(string ipNetwork);
        Task AddRouteAsync(string ipNetwork, string gateway);
        int ReadPacket(byte[] buffer);
        int WritePacket(byte[] packetBytes, int offset, int len);
        void Open();
        void Close();
    }

    internal class AdapterFactory
    {
        public static ITunAdapter Create()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                return new LinuxTunAdapter();
            }
            throw new Exception("UnSupported os type.");
        }
    }
}
