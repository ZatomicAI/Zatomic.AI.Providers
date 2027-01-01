using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebSearchToolContent
	{
		[JsonProperty("encrypted_content", NullValueHandling = NullValueHandling.Ignore)]
		public string EncryptedContent { get; set; }

		[JsonProperty("error_code", NullValueHandling = NullValueHandling.Ignore)]
		public string ErrorCode { get; set; }

		[JsonProperty("page_age", NullValueHandling = NullValueHandling.Ignore)]
		public string PageAge { get; set; }

		[JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
		public string Title { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		[JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
		public string Url { get; set; }
	}
}
