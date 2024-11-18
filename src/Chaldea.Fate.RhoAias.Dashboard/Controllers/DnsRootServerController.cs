using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chaldea.Fate.RhoAias.Dashboard.Controllers;

public class DnsRootServerDto
{
    public Guid? Id { get; set; }

    public string HostName { get; set; } = default!;

    public string Manager { get; set; } = default!;

    public string IPV4Address { get; set; } = default!;

    public string IPV6Address { get; set; } = default!;
}

[Authorize(Roles = Role.User)]
[ApiController]
[Route("api/dashboard/dns/root-server")]
public class DnsRootServerController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IDnsRootServerManager _dnsRootServerManager;

    public DnsRootServerController(IMapper mapper, IDnsRootServerManager dnsRootServerManager)
    {
        _mapper = mapper;
        _dnsRootServerManager = dnsRootServerManager;
    }

    [HttpGet]
    [Route("list")]
    public async Task<List<DnsRootServerDto>> GetListAsync()
    {
        var list = await _dnsRootServerManager.GetDnsRootServerListAsync();
        return _mapper.Map<List<DnsRootServer>, List<DnsRootServerDto>>(list);
    }
}
