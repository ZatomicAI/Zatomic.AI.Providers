using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Zatomic.AI.Providers.Anthropic
{
	public class AnthropicChatContentListConverter : JsonConverter<List<AnthropicChatBaseContent>>
	{
		public override List<AnthropicChatBaseContent> ReadJson(JsonReader reader, Type objectType, List<AnthropicChatBaseContent> existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			var array = JArray.Load(reader);
			var items = new List<AnthropicChatBaseContent>();

			foreach (var token in array)
			{
				AnthropicChatBaseContent item;

				var type = token["type"]?.Value<string>() ?? "";

				if (type == "bash_code_execution_tool_result") item = token.ToObject<AnthropicChatBashCodeExecutionToolResultContent>(serializer);
				else if (type == "code_execution_tool_result") item = token.ToObject<AnthropicChatCodeExecutionToolResultContent>(serializer);
				else if (type == "container_upload") item = token.ToObject<AnthropicChatContainerUploadResultContent>(serializer);
				else if (type == "image") item = token.ToObject<AnthropicChatImageContent>(serializer);
				else if (type == "redacted_thinking") item = token.ToObject<AnthropicChatRedactedThinkingContent>(serializer);
				else if (type == "server_tool_use") item = token.ToObject<AnthropicChatServerToolUseContent>(serializer);
				else if (type == "text") item = token.ToObject<AnthropicChatTextContent>(serializer);
				else if (type == "text_editor_code_execution_tool_result") item = token.ToObject<AnthropicChatTextEditorCodeExecutionToolResultContent>(serializer);
				else if (type == "thinking") item = token.ToObject<AnthropicChatThinkingContent>(serializer);
				else if (type == "tool_result") item = token.ToObject<AnthropicChatToolResultContent>(serializer);
				else if (type == "tool_use") item = token.ToObject<AnthropicChatToolUseContent>(serializer);
				else if (type == "web_fetch_tool_result") item = token.ToObject<AnthropicChatWebFetchToolResultContent>(serializer);
				else if (type == "web_search_tool_result") item = token.ToObject<AnthropicChatWebSearchToolResultContent>(serializer);
				else throw new JsonSerializationException($"Unknown type: {type}");

				items.Add(item);
			}

			return items;
		}

		public override void WriteJson(JsonWriter writer, List<AnthropicChatBaseContent> value, JsonSerializer serializer)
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
