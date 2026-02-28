using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

namespace VpnTester
{
    [SuppressMessage("ReSharper", "IdentifierTypo")]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    internal struct Ifreq
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
        public string ifr_name; // Interface name
        public short ifr_flags; // Flags (e.g., IFF_TUN)

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 22)]
        public byte[] padding;
    }

    [StructLayout(LayoutKind.Sequential)]
    [SuppressMessage("ReSharper", "IdentifierTypo")]
    internal struct StructPollfd
    {
        public int Fd;
        public short Events;
        public short Revents;
    }

    [SuppressMessage("ReSharper", "IdentifierTypo")]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    internal static class LinuxAPI
    {
        [DllImport("libc", SetLastError = true)]
        public static extern int fcntl(int fd, int cmd, int arg);

        [DllImport("libc", SetLastError = true)]
        public static extern int open(string pathname, int flags);

        [DllImport("libc", SetLastError = true)]
        public static extern int ioctl(int fd, uint request, ref Ifreq ifr);

        [DllImport("libc", SetLastError = true)]
        public static extern int close(int fd);

        [DllImport("libc", SetLastError = true)]
        public static extern int poll([In, Out] StructPollfd[] fds, int nfds, int timeout);

        [DllImport("libc", SetLastError = true)]
        public static extern int read(int fd, byte[] buffer, int count);

        [DllImport("libc", SetLastError = true)]
        public static extern int write(int fd, byte[] buffer, int count);

        [DllImport("libc", SetLastError = true)]
        public static extern int setsockopt(int sockfd, int level, int optname, byte[] optval, uint optlen);
    }

    [Flags]
    internal enum InterfaceFlag : ushort
    {
        IffTun = 0x0001,  // IFF_TUN
        IffNoPi = 0x1000 // IFF_NO_PI
    }

    [SuppressMessage("ReSharper", "IdentifierTypo")]
    internal static class OsConstants
    {
        public const int ORdwr = 0x0002; // O_RDWR. Open for read/write
        public const int Eagain = 11; // EAGAIN
        public const int Eintr = 4; // EINTR
        public const int ONonblock = 0x800; // O_NONBLOCK
        public const int FSetfl = 4; // F_SETFL
        public const short Pollin = 0x001; // POLLIN
        public const short Pollout = 0x004; // POLLOUT
        public const int Tunsetiff = 0x400454ca; // TUNSETIFF. ioctl request code for TUN device,
        public const int SolSocket = 1; // SOL_SOCKET. Socket level for socket options
        public const int SoBindtodevice = 25; // SO_BINDTODEVICE. Socket option to bind to a specific device
    }

    internal class LinuxTunAdapter : ITunAdapter
    {
        private int _tunAdapterFd = 0;
        public string AdapterName { get; } = "tun0";
        public int AdapterId => _tunAdapterFd;

        public async Task RemoveAsync()
        {
            Close();

            var tunAdapterExists = NetworkInterface
                .GetAllNetworkInterfaces()
                .Any(x => x.Name.Equals(AdapterName, StringComparison.OrdinalIgnoreCase));
            if (tunAdapterExists)
            {
                await Utils.ExecuteCommandAsync($"ip link delete {AdapterName}");
            }
        }

        public async Task CreateAsync()
        {
            await Utils.ExecuteCommandAsync($"ip tuntap add dev {AdapterName} mode tun");
            await Utils.ExecuteCommandAsync($"ip link set {AdapterName} up");
        }

        public async Task AddAddressAsync(string ipNetwork)
        {
            await Utils.ExecuteCommandAsync($"ip addr add {ipNetwork} dev {AdapterName}");
        }

        public async Task AddRouteAsync(string ipNetwork, string gateway)
        {
            await Utils.ExecuteCommandAsync($"ip route add {ipNetwork} via {gateway} dev {AdapterName}");
        }

        public int ReadPacket(byte[] buffer)
        {
            var bytesRead = LinuxAPI.read(_tunAdapterFd, buffer, buffer.Length);
            return bytesRead;
        }

        public int WritePacket(byte[] packetBytes, int offset, int len)
        {
            return LinuxAPI.write(_tunAdapterFd, packetBytes, len);
        }

        public void Open()
        {
            _tunAdapterFd = LinuxAPI.open("/dev/net/tun", OsConstants.ORdwr);
            if (_tunAdapterFd < 0)
                throw new InvalidOperationException("Failed to open TUN device.");

            // Configure the device
            var ifr = new Ifreq
            {
                ifr_name = AdapterName,
                ifr_flags = (short)(InterfaceFlag.IffTun | InterfaceFlag.IffNoPi)
            };

            var ioctlResult = LinuxAPI.ioctl(_tunAdapterFd, OsConstants.Tunsetiff, ref ifr);
            if (ioctlResult < 0)
            {
                LinuxAPI.close(_tunAdapterFd);
                throw new Exception($"Failed to configure TUN device. IoctlResult: {ioctlResult}");
            }
        }

        public void Close()
        {
            if (_tunAdapterFd != 0)
            {
                LinuxAPI.close(_tunAdapterFd);
                _tunAdapterFd = 0;
            }
        }
    }
}
