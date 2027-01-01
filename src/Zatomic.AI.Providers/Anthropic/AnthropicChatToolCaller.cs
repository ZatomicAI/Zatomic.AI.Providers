using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatToolCaller
	{
		[JsonProperty("tool_id", NullValueHandling = NullValueHandling.Ignore)]
		public string ToolId { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}