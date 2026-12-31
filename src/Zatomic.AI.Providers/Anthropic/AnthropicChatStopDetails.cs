using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatStopDetails
	{
		[JsonProperty("category")]
		public string Category { get; set; }

		[JsonProperty("explanation")]
		public string Explanation { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
