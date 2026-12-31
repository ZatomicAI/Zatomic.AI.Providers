using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatTextEditorTool : AnthropicChatBaseTool
	{
		[JsonProperty("max_characters", NullValueHandling = NullValueHandling.Ignore)]
		public int? MaxCharacters { get; set; }

		public AnthropicChatTextEditorTool()
		{
			Type = AnthropicChatToolTypes.TextEditor20250728;
		}
	}
}
