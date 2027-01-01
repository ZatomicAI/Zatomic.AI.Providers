using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatCodeExecutionToolContent
	{
		[JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
		public List<AnthropicChatCodeExecutionBlockContent> Content { get; set; }

		[JsonProperty("encrypted_stdout", NullValueHandling = NullValueHandling.Ignore)]
		public string EncryptedStdout { get; set; }

		[JsonProperty("error_code", NullValueHandling = NullValueHandling.Ignore)]
		public string ErrorCode { get; set; }

		[JsonProperty("return_code", NullValueHandling = NullValueHandling.Ignore)]
		public int? ReturnCode { get; set; }

		[JsonProperty("stderr", NullValueHandling = NullValueHandling.Ignore)]
		public string Stderr { get; set; }

		[JsonProperty("stdout", NullValueHandling = NullValueHandling.Ignore)]
		public string Stdout { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		public AnthropicChatCodeExecutionToolContent()
		{
			Content = new List<AnthropicChatCodeExecutionBlockContent>();
		}

		public bool ShouldSerializeContent()
		{
			return ErrorCode == null;
		}
	}
}
