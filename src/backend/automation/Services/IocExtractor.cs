using System.Text.RegularExpressions;
using CyberPortal.Automation.Services.Interfaces;

namespace CyberPortal.Automation.Services;

public class IocExtractor : IIocExtractor
{
    private static readonly Regex IpRegex = new(@"\b(?:(?:2(?:5[0-5]|[0-4]\d))|(?:1?\d?\d))(?:\.(?:(?:2(?:5[0-5]|[0-4]\d))|(?:1?\d?\d))){3}\b", RegexOptions.Compiled);
    private static readonly Regex Sha256Regex = new(@"\b[A-Fa-f0-9]{64}\b", RegexOptions.Compiled);
    private static readonly Regex Sha1Regex = new(@"\b[A-Fa-f0-9]{40}\b", RegexOptions.Compiled);
    private static readonly Regex Md5Regex = new(@"\b[A-Fa-f0-9]{32}\b", RegexOptions.Compiled);

    public IReadOnlyCollection<string> Extract(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<string>();
        }

        var matches = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in IpRegex.Matches(text))
        {
            matches.Add(match.Value);
        }

        foreach (Match match in Sha256Regex.Matches(text))
        {
            matches.Add(match.Value);
        }

        foreach (Match match in Sha1Regex.Matches(text))
        {
            matches.Add(match.Value);
        }

        foreach (Match match in Md5Regex.Matches(text))
        {
            matches.Add(match.Value);
        }

        return matches.ToArray();
    }
}
