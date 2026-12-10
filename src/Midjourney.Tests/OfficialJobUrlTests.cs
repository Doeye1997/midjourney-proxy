using Midjourney.Base.Util;

namespace Midjourney.Tests
{
    public class OfficialJobUrlTests
    {
        [Fact]
        public void ContentMarkdown_ShouldExtractJobId()
        {
            var content = "**Ultra wide panoramic dark fantasy plain --p e6a9poz --v 8.2 --relax --seed 3670938573** - <@1404409533614395474> [(Open on website for full quality)](<https://midjourney.com/jobs/82599ecb-50d7-4478-8f56-1e62fd120b64>) (relaxed)";

            Assert.Equal("82599ecb-50d7-4478-8f56-1e62fd120b64", OfficialJobUrl.TryExtractId(content));
        }

        [Fact]
        public void WwwComponentUrl_ShouldExtractJobId()
        {
            Assert.Equal(
                "3e8ebcc8-cb3a-472b-a63b-8ef558dc9f48",
                OfficialJobUrl.TryExtractId("https://www.midjourney.com/jobs/3e8ebcc8-cb3a-472b-a63b-8ef558dc9f48"));
        }

        [Fact]
        public void MissingLink_ShouldReturnNull()
        {
            Assert.Null(OfficialJobUrl.TryExtractId("**prompt** - <@1> (Waiting to start)"));
        }

        [Fact]
        public void CdnGridUrl_ShouldUseOfficialHost()
        {
            Assert.Equal(
                "https://cdn.midjourney.com/82599ecb-50d7-4478-8f56-1e62fd120b64/0_0.png",
                OfficialJobUrl.CdnGridUrl("82599ecb-50d7-4478-8f56-1e62fd120b64"));
        }
    }
}
