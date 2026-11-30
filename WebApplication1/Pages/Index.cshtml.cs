using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Services;

namespace WebApplication1.Pages;

public class IndexModel : PageModel
{
    private readonly OpsMonitorService _opsService;

    public IndexModel(OpsMonitorService opsService)
    {
        _opsService = opsService;
    }

    public List<EndpointStatus> Endpoints { get; set; } = new();

    [BindProperty]
    public string DomainInput { get; set; } = string.Empty;

    public DomainReadinessResult? ReadinessResult { get; set; }

    public string LastCheckedSast { get; set; } = string.Empty;

    public async Task OnGetAsync()
    {
        await LoadDashboardDataAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadDashboardDataAsync();

        if (!string.IsNullOrWhiteSpace(DomainInput))
        {
            ReadinessResult = await _opsService.CheckPartnerDomainAsync(DomainInput);
        }

        return Page();
    }

    private async Task LoadDashboardDataAsync()
    {
        Endpoints = await _opsService.CheckCloudEndpointsAsync();
        LastCheckedSast = DateTime.UtcNow.AddHours(2).ToString("dd MMM yyyy HH:mm:ss") + " SAST";
    }
}
