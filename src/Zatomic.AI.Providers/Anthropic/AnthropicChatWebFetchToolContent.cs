using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchToolContent
	{
		[JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatWebFetchBlockContent Content { get; set; }

		[JsonProperty("error_code", NullValueHandling = NullValueHandling.Ignore)]
		public string ErrorCode { get; set; }

		[JsonProperty("retrieved_at", NullValueHandling = NullValueHandling.Ignore)]
		public string RetrievedAt { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		[JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
		public string Url { get; set; }

		public AnthropicChatWebFetchToolContent()
		{
			Content = new AnthropicChatWebFetchBlockContent();
		}

		public bool ShouldSerializeContent()
		{
			return ErrorCode == null;
		}
	}
}
