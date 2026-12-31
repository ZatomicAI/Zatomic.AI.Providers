using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatTextEditorToolResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("content")]
		public AnthropicChatTextEditorToolContent Content { get; set; }

		[JsonProperty("tool_use_id")]
		public string ToolUseId { get; set; }
	}
}
