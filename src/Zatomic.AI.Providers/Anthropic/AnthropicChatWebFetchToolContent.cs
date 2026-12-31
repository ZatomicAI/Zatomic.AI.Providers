using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchToolContent
	{
		[JsonProperty("content")]
		public AnthropicChatWebFetchBlockContent Content { get; set; }

		[JsonProperty("retrieved_at")]
		public string RetrievedAt { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		[JsonProperty("url")]
		public string Url { get; set; }
	}
}
