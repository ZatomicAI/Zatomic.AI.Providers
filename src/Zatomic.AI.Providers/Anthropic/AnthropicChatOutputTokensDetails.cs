using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatOutputTokensDetails
	{
		[JsonProperty("thinking_tokens")]
		public int ThinkingTokens { get; set; }
	}
}
