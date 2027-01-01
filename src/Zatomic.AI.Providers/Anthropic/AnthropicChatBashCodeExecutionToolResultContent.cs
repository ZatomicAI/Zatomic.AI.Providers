using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatBashCodeExecutionToolResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("content")]
		public AnthropicChatBashCodeExecutionToolContent Content { get; set; }

		[JsonProperty("tool_use_id")]
		public string ToolUseId { get; set; }
	}
}
