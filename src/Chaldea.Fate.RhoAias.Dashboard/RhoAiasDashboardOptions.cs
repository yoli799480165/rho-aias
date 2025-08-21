namespace Chaldea.Fate.RhoAias.Dashboard;

public class RhoAiasDashboardOptions
{
    public int Port { get; set; } = 8080;
    public string UserName { get; set; } = "admin";
    public string Password { get; set; } = "123456Aa";
    public bool CreateDefaultUser { get; set; } = true;
    public bool CreateDefaultClient { get; set; } = true;
}
