using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatUsage
	{
		[JsonProperty("cache_creation_input_tokens", NullValueHandling = NullValueHandling.Ignore)]
		public int CacheCreationInputTokens { get; set; }

		[JsonProperty("cache_read_input_tokens", NullValueHandling = NullValueHandling.Ignore)]
		public int CacheReadInputTokens { get; set; }

		[JsonProperty("inference_geo")]
		public string InferenceGeo { get; set; }

		[JsonProperty("input_tokens", NullValueHandling = NullValueHandling.Ignore)]
		public int InputTokens { get; set; }

		[JsonProperty("output_tokens")]
		public int OutputTokens { get; set; }

		[JsonProperty("output_tokens_details")]
		public AnthropicChatOutputTokensDetails OutputTokensDetails { get; set; }

		[JsonProperty("server_tool_use")]
		public AnthropicChatServerToolUse ServerToolUse { get; set; }

		[JsonProperty("service_tier")]
		public string ServiceTier { get; set; }

		[JsonProperty("total_tokens")]
		public int TotalTokens { get { return InputTokens + OutputTokens; } }
	}
}
