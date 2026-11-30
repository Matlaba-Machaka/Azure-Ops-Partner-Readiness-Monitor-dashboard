# Azure Ops & Partner Readiness Monitor

<img width="1495" height="402" alt="image" src="https://github.com/user-attachments/assets/78d51726-775d-4662-8409-79f6f5124bd2" />



An automated ASP.NET Core telemetry and pre-flight validation dashboard built to monitor core Microsoft Cloud gateways and verify reseller/client domain readiness prior to Microsoft Partner Center (CSP) onboarding.

<img width="1910" height="1092" alt="image" src="https://github.com/user-attachments/assets/243dbc9b-8a98-428f-a596-119d04cb816f" />


## Key Features
- **Live Cloud Gateway Telemetry:** Parallel health and latency monitoring across Entra ID, Azure Portal, Azure Resource Manager (ARM), Azure Status RSS Feed, Partner Center Portal, and Microsoft Graph API.
- **CSP Domain Pre-Flight Validator:** Automates DNS resolution, MX record verification, SPF (`v=spf1`) TXT validation via Google DNS-over-HTTPS, and HTTPS/SSL reachability checks before tenant onboarding.
- **Regional Telemetry Context:** Live SAST timestamping with configurable latency thresholds (`Operational`, `Degraded`, `Outage`).
- **Automated CI Pipeline:** Built and verified on every push using GitHub Actions.

## Tech Stack
- **Backend:** C# / ASP.NET Core, `HttpClientFactory`, Asynchronous Task Parallelism (`Task.WhenAll`)
- **DNS & Diagnostics:** Google DNS-over-HTTPS JSON API, `System.Net.Dns`, `System.Diagnostics.Stopwatch`
- **Frontend:** Razor Pages / Bootstrap 5
- **CI/CD:** GitHub Actions

## Project Structure
```text
├── .github/workflows/       # .NET CI build & verification pipeline
├── WebApplication1/
│   ├── Pages/               # Razor UI views (Dashboard & Layout)
│   └── Services/
│       └── OpsMonitorService.cs  # Parallel gateway health & DoH DNS checks
└── screenshot.png           # Dashboard UI preview
```

## Getting Started
1. Clone the repository:
   ```bash
    git clone https://github.com
    cd Azure-Ops-Partner-Readiness-Monitor-dashboard
   ```
2. Run the application:
   ```bash
   dotnet run --project WebApplication1
   ```
3. Open the local URL shown in the terminal (e.g., `https://localhost:7xxx`).
