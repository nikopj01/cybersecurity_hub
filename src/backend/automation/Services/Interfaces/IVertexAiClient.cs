using CyberPortal.Automation.Services.Models;

namespace CyberPortal.Automation.Services.Interfaces;

public interface IVertexAiClient
{
    Task<VertexAiResponse> GenerateAsync(string prompt, CancellationToken cancellationToken);
}
