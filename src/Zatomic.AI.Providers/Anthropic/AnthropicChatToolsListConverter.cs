using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatToolsListConverter : JsonConverter<List<AnthropicChatBaseTool>>
	{
		public override List<AnthropicChatBaseTool> ReadJson(JsonReader reader, Type objectType, List<AnthropicChatBaseTool> existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			var array = JArray.Load(reader);
			var items = new List<AnthropicChatBaseTool>();

			foreach (var token in array)
			{
				AnthropicChatBaseTool item;

				var type = token["type"]?.Value<string>();

				if (type == AnthropicChatToolTypes.Custom) item = token.ToObject<AnthropicChatCustomTool>(serializer);
				else if (type.StartsWith("bash_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatBashTool>(serializer);
				else if (type.StartsWith("code_execution_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatCodeExecutionTool>(serializer);
				else if (type.StartsWith("computer_toolset_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatComputerToolsetTool>(serializer);
				else if (type.StartsWith("computer_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatComputerUseTool>(serializer);
				else if (type.StartsWith("memory_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatMemoryTool>(serializer);
				else if (type.StartsWith("text_editor_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatTextEditorTool>(serializer);
				else if (type.StartsWith("web_fetch_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatWebFetchTool>(serializer);
				else if (type.StartsWith("web_search_", StringComparison.Ordinal)) item = token.ToObject<AnthropicChatWebSearchTool>(serializer);
				else throw new JsonSerializationException($"Unknown content type: {type}");

				items.Add(item);
			}

			return items;
		}

		public override void WriteJson(JsonWriter writer, List<AnthropicChatBaseTool> value, JsonSerializer serializer)
		{
			writer.WriteStartArray();

			foreach (var item in value)
			{
				JToken.FromObject(item, serializer).WriteTo(writer);
			}

			writer.WriteEndArray();
		}
	}
}
