using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatServerToolUseContent : AnthropicChatBaseContent
	{
		[JsonProperty("caller", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatToolCaller Caller { get; set; }

		[JsonProperty("id")]
		public string Id { get; set; }

		[JsonProperty("input")]
		public JObject Input { get; set; }

		[JsonProperty("name")]
		public string Name { get; set; }
	}
}
