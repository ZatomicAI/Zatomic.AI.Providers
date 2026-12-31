using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatTextEditorToolContent
	{
		[JsonProperty("content")]
		public string Content { get; set; }

		[JsonProperty("file_type")]
		public string FileType { get; set; }

		[JsonProperty("is_file_update")]
		public bool IsFileUpdate { get; set; }

		[JsonProperty("lines")]
		public int Lines { get; set; }

		[JsonProperty("new_lines")]
		public int NewLines { get; set; }

		[JsonProperty("new_start")]
		public int NewStart { get; set; }

		[JsonProperty("num_lines")]
		public int NumLines { get; set; }

		[JsonProperty("old_lines")]
		public int OldLines { get; set; }

		[JsonProperty("old_start")]
		public int OldStart { get; set; }

		[JsonProperty("start_line")]
		public int StartLine { get; set; }

		[JsonProperty("total_lines")]
		public int TotalLines { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
