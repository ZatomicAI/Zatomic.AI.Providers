using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatContainerUploadResultContent : AnthropicChatBaseContent
	{
		[JsonProperty("file_id")]
		public string FileId { get; set; }
	}
}
