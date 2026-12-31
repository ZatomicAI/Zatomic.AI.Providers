using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatComputerToolsetTool : AnthropicChatBaseTool
	{
		[JsonProperty("configs", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfigs Configs { get; set; }

		public AnthropicChatComputerToolsetTool()
		{
			Type = AnthropicChatToolTypes.ComputerToolset20260801;
		}
	}
}
