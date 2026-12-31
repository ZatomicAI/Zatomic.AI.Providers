using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatBashToolContent
	{
		[JsonProperty("content")]
		public AnthropicChatBashBlockContent Content { get; set; }

		[JsonProperty("return_code")]
		public int ReturnCode { get; set; }

		[JsonProperty("stderr")]
		public string Stderr { get; set; }

		[JsonProperty("stdout")]
		public string Stdout { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
