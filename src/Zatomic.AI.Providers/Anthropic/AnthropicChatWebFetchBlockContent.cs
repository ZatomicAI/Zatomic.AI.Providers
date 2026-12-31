using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchBlockContent
	{
		[JsonProperty("citations")]
		public AnthropicChatWebFetchBlockCitations Citations { get; set; }

		[JsonProperty("source")]
		public AnthropicChatWebFetchBlockSource Source { get; set; }

		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
