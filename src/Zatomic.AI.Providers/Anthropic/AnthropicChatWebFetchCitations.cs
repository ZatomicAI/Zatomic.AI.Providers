using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchCitations
	{
		[JsonProperty("enabled", NullValueHandling = NullValueHandling.Ignore)]
		public bool? Enabled { get; set; }
	}
}
