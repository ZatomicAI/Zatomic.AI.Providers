using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchToolResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("content")]
		public AnthropicChatWebFetchToolContent Content { get; set; }

		[JsonProperty("tool_use_id")]
		public string ToolUseId { get; set; }
	}
}
