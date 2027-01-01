using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatBashCodeExecutionBlockContent
	{
		[JsonProperty("file_id")]
		public string FileId { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
