using Newtonsoft.Json;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatContainerSkill
	{
		[JsonProperty("skill_id")]
		public string SkillId { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		[JsonProperty("version")]
		public string Version { get; set; }
	}
}
