using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace VpnTester
{
    internal enum WintunLoggerLevel
    {
        Info = 0,
        Warn = 1,
        Error = 2
    }

    internal delegate void WintunLoggerCallback(
        WintunLoggerLevel level, ulong timestamp, [MarshalAs(UnmanagedType.LPWStr)] string message);

    [StructLayout(LayoutKind.Sequential)]
    [SuppressMessage("ReSharper", "IdentifierTypo")]
    public struct Luid
    {
        public uint LowPart;
        public int HighPart;
    }

    [SuppressMessage("ReSharper", "StringLiteralTypo")]
    [SuppressMessage("ReSharper", "IdentifierTypo")]
    internal static class WinTunApi
    {
        [DllImport("wintun.dll", SetLastError = true)]
        public static extern IntPtr WintunCreateAdapter([MarshalAs(UnmanagedType.LPWStr)] string adapterName, [MarshalAs(UnmanagedType.LPWStr)] string tunnelType, in Guid requestedGuid);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern IntPtr WintunCreateAdapter([MarshalAs(UnmanagedType.LPWStr)] string adapterName, [MarshalAs(UnmanagedType.LPWStr)] string tunnelType, IntPtr requestedGuid);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern IntPtr WintunOpenAdapter([MarshalAs(UnmanagedType.LPWStr)] string adapterName);

        [DllImport("wintun.dll")]
        public static extern void WintunCloseAdapter(IntPtr adapter);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern bool WintunDeleteDriver();

        [DllImport("wintun.dll")]
        public static extern void WintunGetAdapterLUID(IntPtr adapter, ref Luid luid);

        [DllImport("wintun.dll")]
        public static extern int WintunGetRunningDriverVersion();

        [DllImport("wintun.dll", SetLastError = true, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern void WintunSetLogger(WintunLoggerCallback newLogger);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern void WintunSetLogger(IntPtr mustBeNull);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern IntPtr WintunStartSession(IntPtr adapter, int capacity);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern IntPtr WintunAllocateSendPacket(IntPtr session, int packetSize);

        [DllImport("wintun.dll")]
        public static extern void WintunEndSession(IntPtr session);

        [DllImport("wintun.dll")]
        public static extern IntPtr WintunGetReadWaitEvent(IntPtr session);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern IntPtr WintunReceivePacket(IntPtr session, out int size);

        [DllImport("wintun.dll")]
        public static extern void WintunReleaseReceivePacket(IntPtr session, IntPtr packet);

        [DllImport("wintun.dll", SetLastError = true)]
        public static extern void WintunSendPacket(IntPtr session, IntPtr packet);
    }

    internal class WinTunAdapter : ITunAdapter
    {
        public string AdapterName { get; }
        public int AdapterId { get; }
        public Task RemoveAsync()
        {
            throw new NotImplementedException();
        }

        public Task CreateAsync()
        {
            throw new NotImplementedException();
        }

        public Task AddAddressAsync(string ipNetwork)
        {
            throw new NotImplementedException();
        }

        public Task AddRouteAsync(string ipNetwork, string gateway)
        {
            throw new NotImplementedException();
        }

        public int ReadPacket(byte[] buffer)
        {
            throw new NotImplementedException();
        }

        public int WritePacket(byte[] packetBytes, int offset, int len)
        {
            throw new NotImplementedException();
        }

        public void Open()
        {
            throw new NotImplementedException();
        }

        public void Close()
        {
            throw new NotImplementedException();
        }
    }
}
