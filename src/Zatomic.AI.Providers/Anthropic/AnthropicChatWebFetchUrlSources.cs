using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchUrlSources
	{
		[JsonProperty("client_tool_results", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatWebFetchUrlSource ClientToolResults { get; set; }

		[JsonProperty("server_tool_results", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatWebFetchUrlSource ServerToolResults { get; set; }

		[JsonProperty("user_input", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatWebFetchUrlSource UserInput { get; set; }
	}
}
