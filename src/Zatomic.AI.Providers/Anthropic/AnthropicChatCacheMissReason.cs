using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatCacheMissReason
	{
		[JsonProperty("cache_missed_input_tokens")]
		public int CacheMissedInputTokens { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
