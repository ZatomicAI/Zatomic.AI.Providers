using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebSearchToolContent
	{
		[JsonProperty("encrypted_content")]
		public string EncryptedContent { get; set; }

		[JsonProperty("page_age")]
		public string PageAge { get; set; }

		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		[JsonProperty("url")]
		public string Url { get; set; }
	}
}
