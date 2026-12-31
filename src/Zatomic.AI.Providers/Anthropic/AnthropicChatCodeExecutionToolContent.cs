using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatCodeExecutionToolContent
	{
		[JsonProperty("content")]
		public AnthropicChatCodeExecutionBlockContent Content { get; set; }

		[JsonProperty("encrypted_stdout")]
		public string EncryptedStdout { get; set; }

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
