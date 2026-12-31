using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchBlockCitations
	{
		[JsonProperty("enabled")]
		public bool Enabled { get; set; }
	}
}
