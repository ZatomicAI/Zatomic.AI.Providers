using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatBashBlockContent
	{
		[JsonProperty("file_id")]
		public string FileId { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
