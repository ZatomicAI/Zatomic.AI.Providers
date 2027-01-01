using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatWebSearchToolContentConverter : JsonConverter<List<AnthropicChatWebSearchToolContent>>
	{
		public override List<AnthropicChatWebSearchToolContent> ReadJson(JsonReader reader, Type objectType, List<AnthropicChatWebSearchToolContent> existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			var token = JToken.Load(reader);

			if (token.Type == JTokenType.Null) return null;

			// Errors come back as a single object instead of an array
			if (token is JObject) return new List<AnthropicChatWebSearchToolContent> { token.ToObject<AnthropicChatWebSearchToolContent>(serializer) };

			return token.ToObject<List<AnthropicChatWebSearchToolContent>>(serializer);
		}

		public override void WriteJson(JsonWriter writer, List<AnthropicChatWebSearchToolContent> value, JsonSerializer serializer)
		{
			if (value.Count == 1 && value[0].ErrorCode != null) serializer.Serialize(writer, value[0]);
			else serializer.Serialize(writer, value);
		}
	}
}