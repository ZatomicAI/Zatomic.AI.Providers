using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatCodeExecutionToolResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("content")]
		public AnthropicChatCodeExecutionToolContent Content { get; set; }

		[JsonProperty("tool_use_id")]
		public string ToolUseId { get; set; }
	}
}
