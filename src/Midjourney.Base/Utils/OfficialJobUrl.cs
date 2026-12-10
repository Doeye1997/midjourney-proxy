using System.Text.RegularExpressions;

namespace Midjourney.Base.Util
{
    /// <summary>
    /// Pull the official job id from a Discord website-stub message.
    /// MJ now posts [(Open on website for full quality)](https://midjourney.com/jobs/{uuid})
    /// in content, often with an empty InteractionMetadata id and no attachment.
    /// Component urls still use the www host.
    /// </summary>
    public static class OfficialJobUrl
    {
        private static readonly Regex JobIdInText = new(
            @"https://(?:www\.)?midjourney\.com/jobs/([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static string? TryExtractId(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            var match = JobIdInText.Match(text);
            return match.Success ? match.Groups[1].Value : null;
        }

        public static string CdnGridUrl(string jobId)
        {
            return $"https://cdn.midjourney.com/{jobId}/0_0.png";
        }
    }
}
