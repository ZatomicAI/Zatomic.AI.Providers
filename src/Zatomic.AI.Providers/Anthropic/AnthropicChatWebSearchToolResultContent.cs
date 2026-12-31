using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebSearchToolResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("content")]
		public List<AnthropicChatWebSearchToolContent> Content { get; set; }

		[JsonProperty("tool_use_id")]
		public string ToolUseId { get; set; }

		public AnthropicChatWebSearchToolResultContent()
		{
			Content = new List<AnthropicChatWebSearchToolContent>();
		}
	}
}
