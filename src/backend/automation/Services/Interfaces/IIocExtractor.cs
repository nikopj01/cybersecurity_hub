namespace CyberPortal.Automation.Services.Interfaces;

public interface IIocExtractor
{
    IReadOnlyCollection<string> Extract(string text);
}
