using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebFetchTool : AnthropicChatBaseTool
	{
		[JsonProperty("allowed_domains", NullValueHandling = NullValueHandling.Ignore)]
		public List<string> AllowedDomains { get; set; }

		[JsonProperty("blocked_domains", NullValueHandling = NullValueHandling.Ignore)]
		public List<string> BlockedDomains { get; set; }

		[JsonProperty("citations", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatWebFetchCitations Citations { get; set; }

		[JsonProperty("max_content_tokens", NullValueHandling = NullValueHandling.Ignore)]
		public int? MaxContentTokens { get; set; }

		[JsonProperty("max_uses", NullValueHandling = NullValueHandling.Ignore)]
		public int? MaxUses { get; set; }

		[JsonProperty("response_inclusion", NullValueHandling = NullValueHandling.Ignore)]
		public string ResponseInclusion { get; set; }

		[JsonProperty("url_sources", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatWebFetchUrlSources UrlSources { get; set; }

		[JsonProperty("use_cache", NullValueHandling = NullValueHandling.Ignore)]
		public bool? UseCache { get; set; }

		[JsonProperty("user_location", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatUserLocation UserLocation { get; set; }

		public AnthropicChatWebFetchTool()
		{
			Type = AnthropicChatToolTypes.WebFetch20260318;
		}
	}
}
