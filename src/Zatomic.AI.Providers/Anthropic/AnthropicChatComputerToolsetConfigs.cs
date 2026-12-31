using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatComputerToolsetConfigs
	{
		[JsonProperty("cursor_position", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig CursorPosition { get; set; }

		[JsonProperty("double_click", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig DoubleClick { get; set; }

		[JsonProperty("hold_key", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig HoldKey { get; set; }

		[JsonProperty("key", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig Key { get; set; }

		[JsonProperty("left_click", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig LeftClick { get; set; }

		[JsonProperty("left_click_drag", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig LeftClickDrag { get; set; }

		[JsonProperty("left_mouse_down", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig LeftMouseDown { get; set; }

		[JsonProperty("left_mouse_up", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig LeftMouseUp { get; set; }

		[JsonProperty("middle_click", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig MiddleClick { get; set; }

		[JsonProperty("mouse_move", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig MouseMove { get; set; }

		[JsonProperty("right_click", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig RightClick { get; set; }

		[JsonProperty("screenshot", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig Screenshot { get; set; }

		[JsonProperty("scroll", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig Scroll { get; set; }

		[JsonProperty("triple_click", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig TripleClick { get; set; }

		[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig Type { get; set; }

		[JsonProperty("wait", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig Wait { get; set; }

		[JsonProperty("zoom", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatComputerToolsetConfig Zoom { get; set; }
	}
}
