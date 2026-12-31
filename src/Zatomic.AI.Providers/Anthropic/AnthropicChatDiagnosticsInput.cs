using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatDiagnosticsInput
	{
		[JsonProperty("previous_message_id")]
		public string PreviousMessageId { get; set; }
	}
}
