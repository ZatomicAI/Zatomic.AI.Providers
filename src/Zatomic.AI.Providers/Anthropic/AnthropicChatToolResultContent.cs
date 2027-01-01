using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatToolResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("content")]
		[JsonConverter(typeof(AnthropicChatContentListConverter))]
		public List<AnthropicChatBaseContent> Content { get; set; }

		[JsonProperty("is_error", NullValueHandling = NullValueHandling.Ignore)]
		public bool? IsError { get; set; }

		[JsonProperty("tool_use_id")]
		public string ToolUseId { get; set; }

		[JsonProperty("toolset_name", NullValueHandling = NullValueHandling.Ignore)]
		public string ToolsetName { get; set; }

		public AnthropicChatToolResultContent()
		{
			Type = "tool_result";
			Content = new List<AnthropicChatBaseContent>();
		}
	}
}