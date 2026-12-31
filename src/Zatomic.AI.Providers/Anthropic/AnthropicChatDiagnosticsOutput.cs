using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatDiagnosticsOutput
	{
		[JsonProperty("cache_miss_reason")]
		public AnthropicChatCacheMissReason CacheMissReason { get; set; }
	}
}
