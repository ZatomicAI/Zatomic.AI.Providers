using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatToolChoice
	{
		[JsonProperty("disable_parallel_tool_use", NullValueHandling = NullValueHandling.Ignore)]
		public bool? DisableParallelToolUse { get; set; }

		[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
		public string Name { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
