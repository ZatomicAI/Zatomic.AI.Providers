using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public abstract class AnthropicChatBaseTool
	{
		[JsonProperty("allowed_callers", NullValueHandling = NullValueHandling.Ignore)]
		public List<string> AllowedCallers { get; set; }

		[JsonProperty("cache_control", NullValueHandling = NullValueHandling.Ignore)]
		public AnthropicChatToolCacheControl CacheControl { get; set; }

		[JsonProperty("defer_loading", NullValueHandling = NullValueHandling.Ignore)]
		public bool? DeferLoading { get; set; }

		[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
		public string Name { get; set; }

		[JsonProperty("strict", NullValueHandling = NullValueHandling.Ignore)]
		public bool? Strict { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }
	}
}
