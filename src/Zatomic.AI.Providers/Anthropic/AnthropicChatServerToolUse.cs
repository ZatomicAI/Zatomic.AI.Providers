using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatServerToolUse
	{
		[JsonProperty("web_fetch_requests")]
		public int WebFetchRequests { get; set; }

		[JsonProperty("web_search_requests")]
		public int WebSearchRequests { get; set; }
	}
}
