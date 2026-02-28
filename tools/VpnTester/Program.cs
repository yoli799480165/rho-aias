using System.CommandLine;
using VpnTester;

var returnCode = 0;
var listenOption = new Option<string>("--listen");
var serverOption = new Option<string>("--server");
var localOption = new Option<string>("--local");
var routeOption = new Option<string>("--route");
var rootCommand = new RootCommand("Vpn Tester.");
rootCommand.Options.Add(listenOption);
rootCommand.Options.Add(serverOption);
rootCommand.Options.Add(localOption);
rootCommand.Options.Add(routeOption);

rootCommand.SetAction(async (parse, token) =>
{
    var listen = parse.GetValue(listenOption);
    if (!string.IsNullOrEmpty(listen))
    {
        var local = parse.GetRequiredValue(localOption);
        var vpnServer = new VpnServer();
        await vpnServer.StartAsync(listen.ToEndPoint(), local, token);
    }
    else
    {
        var server = parse.GetRequiredValue(serverOption);
        var local = parse.GetRequiredValue(localOption);
        var route = parse.GetValue(routeOption);
        var vpnClient = new VpnClient();
        var ep = server.ToEndPoint();
        await vpnClient.StartAsync(ep, local, route, token);
    }
});

var result = rootCommand.Parse(args);
await result.InvokeAsync();
return returnCode;
