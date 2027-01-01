using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatTextEditorCodeExecutionToolContent
	{
		[JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
		public string Content { get; set; }

		[JsonProperty("error_code", NullValueHandling = NullValueHandling.Ignore)]
		public string ErrorCode { get; set; }

		[JsonProperty("error_message", NullValueHandling = NullValueHandling.Ignore)]
		public string ErrorMessage { get; set; }

		[JsonProperty("file_type", NullValueHandling = NullValueHandling.Ignore)]
		public string FileType { get; set; }

		[JsonProperty("is_file_update", NullValueHandling = NullValueHandling.Ignore)]
		public bool? IsFileUpdate { get; set; }

		[JsonProperty("lines", NullValueHandling = NullValueHandling.Ignore)]
		public List<string> Lines { get; set; }

		[JsonProperty("new_lines", NullValueHandling = NullValueHandling.Ignore)]
		public int? NewLines { get; set; }

		[JsonProperty("new_start", NullValueHandling = NullValueHandling.Ignore)]
		public int? NewStart { get; set; }

		[JsonProperty("num_lines", NullValueHandling = NullValueHandling.Ignore)]
		public int? NumLines { get; set; }

		[JsonProperty("old_lines", NullValueHandling = NullValueHandling.Ignore)]
		public int? OldLines { get; set; }

		[JsonProperty("old_start", NullValueHandling = NullValueHandling.Ignore)]
		public int? OldStart { get; set; }

		[JsonProperty("start_line", NullValueHandling = NullValueHandling.Ignore)]
		public int? StartLine { get; set; }

		[JsonProperty("total_lines", NullValueHandling = NullValueHandling.Ignore)]
		public int? TotalLines { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		public AnthropicChatTextEditorCodeExecutionToolContent()
		{
			Lines = new List<string>();
		}

		public bool ShouldSerializeLines()
		{
			return Lines?.Count > 0;
		}
	}
}
