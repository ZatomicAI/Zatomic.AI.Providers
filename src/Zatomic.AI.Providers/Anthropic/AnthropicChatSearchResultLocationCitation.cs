using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatSearchResultLocationCitation : AnthropicChatBaseCitation
	{
		[JsonProperty("cited_text")]
		public string CitedText { get; set; }

		[JsonProperty("end_block_index")]
		public int EndBlockIndex { get; set; }

		[JsonProperty("search_result_index")]
		public int SearchResultIndex { get; set; }

		[JsonProperty("source")]
		public string Source { get; set; }

		[JsonProperty("start_block_index")]
		public int StartBlockIndex { get; set; }

		[JsonProperty("title")]
		public string Title { get; set; }
	}
}
