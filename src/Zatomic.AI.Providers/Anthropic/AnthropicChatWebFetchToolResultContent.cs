using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchToolResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("caller", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatToolCaller Caller { get; set; }

		[JsonProperty("content")]
		public AnthropicChatWebFetchToolContent Content { get; set; }

		[JsonProperty("tool_use_id")]
		public string ToolUseId { get; set; }
	}
}
