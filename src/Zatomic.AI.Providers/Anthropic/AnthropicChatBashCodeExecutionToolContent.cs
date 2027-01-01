using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatBashCodeExecutionToolContent
	{
		[JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
		public List<AnthropicChatBashCodeExecutionBlockContent> Content { get; set; }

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

		public AnthropicChatBashCodeExecutionToolContent()
		{
			Content = new List<AnthropicChatBashCodeExecutionBlockContent>();
		}

		public bool ShouldSerializeContent()
		{
			return ErrorCode == null;
		}
	}
}
