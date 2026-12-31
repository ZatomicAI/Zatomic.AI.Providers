using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatContainer
	{
		[JsonProperty("expires_at", NullValueHandling = NullValueHandling.Ignore)]
		public string ExpiresAt { get; set; }

		[JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
		public string Id { get; set; }

		[JsonProperty("skills", NullValueHandling = NullValueHandling.Ignore)]
		public List<AnthropicChatContainerSkill> Skills { get; set; }

		public AnthropicChatContainer()
		{
			Skills = new List<AnthropicChatContainerSkill>();
		}
	}
}
