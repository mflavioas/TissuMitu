using System.Threading.Tasks;

namespace OrquestradorIA.Data.Services;

public class DeviceFlowResponse
{
    public string DeviceCode { get; set; } = string.Empty;
    public string UserCode { get; set; } = string.Empty;
    public string VerificationUri { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public int Interval { get; set; }
}

public interface IGitHubAuthService
{
    Task<DeviceFlowResponse> InitiateDeviceFlowAsync();
    Task<string> PollForAccessTokenAsync(DeviceFlowResponse deviceFlow);
}
