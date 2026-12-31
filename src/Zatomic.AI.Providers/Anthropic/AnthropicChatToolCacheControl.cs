using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatToolCacheControl
	{
		[JsonProperty("ttl", NullValueHandling = NullValueHandling.Ignore)]
		public string Ttl { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
