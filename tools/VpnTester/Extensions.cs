using System.Net;

namespace VpnTester;

public static class Extensions
{
    public static IPEndPoint ToEndPoint(this string endpoint)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
            throw new ArgumentNullException(nameof(endpoint));

        string addressPart;
        string portPart;

        if (endpoint.StartsWith("["))
        {
            var index = endpoint.IndexOf(']');
            if (index == -1)
                throw new FormatException("Invalid IPv6 endpoint format.");

            addressPart = endpoint.Substring(1, index - 1);
            portPart = endpoint.Substring(index + 1);

            if (portPart.StartsWith(":"))
                portPart = portPart.Substring(1);
        }
        else
        {
            var lastColon = endpoint.LastIndexOf(':');
            if (lastColon == -1)
                throw new FormatException("Missing port separator ':'.");

            addressPart = endpoint.Substring(0, lastColon);
            portPart = endpoint.Substring(lastColon + 1);
        }

        var port = int.Parse(portPart);

        IPAddress address;
        if (addressPart is "0.0.0.0" or "*")
        {
            address = IPAddress.Any;
        }
        else
        {
            var addresses = Dns.GetHostAddresses(addressPart);
            if (addresses.Length == 0)
                throw new ArgumentException($"Unable to resolve host: {addressPart}");
            address = addresses[0];
        }
        
        return new IPEndPoint(address, port);
    }
}
