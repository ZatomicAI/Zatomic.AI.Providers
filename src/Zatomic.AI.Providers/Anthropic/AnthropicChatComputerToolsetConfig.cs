using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatComputerToolsetConfig
	{
		[JsonProperty("defer_loading", NullValueHandling = NullValueHandling.Ignore)]
		public bool? DeferLoading { get; set; }

		[JsonProperty("enabled", NullValueHandling = NullValueHandling.Ignore)]
		public bool? Enabled { get; set; }
	}
}
