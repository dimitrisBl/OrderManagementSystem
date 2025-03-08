namespace OrderManagementSystem.Service;

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

using OrderManagementSystem.Interfaces;


/// <summary>
/// Polymorphic Serialization for 
/// IEntity objects (ICustomerItem/IPerson)
/// </summary>
public class EntitySerializer
{
    /// <summary>
    /// Serializes any object that implements IEntity
    /// </summary>
    /// <param name="entity">The object to be serialized</param>
    /// <returns>The JSON string representation of the object</returns>
    public static string Serialize(IEntity entity)
    {
       var serializeOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new EntityConverter() },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        return JsonSerializer.Serialize(entity, serializeOptions);
    }

    /// <summary>
    /// Deserializes a JSON string into an object that implements IEntity
    /// </summary>
    /// <param name="json">The JSON string</param>
    /// <param name="targetType">The type of the object</param>
    /// <returns>An instance of IEntity</returns>
    public static IEntity Deserialize(string json, string targetType)
    {
        return (IEntity)JsonSerializer.Deserialize(json, Type.GetType(targetType));
    }

    private class EntityConverter : JsonConverter<IEntity>
    {
        public override IEntity? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var jsonObject = JsonDocument.ParseValue(ref reader).RootElement;

            var typeName = jsonObject.GetProperty("type").GetString();
            Type targetType = Type.GetType(typeName);

            return (IEntity)JsonSerializer.Deserialize(jsonObject.GetRawText(), targetType, options);
        }

        public override void Write(Utf8JsonWriter writer, IEntity value, JsonSerializerOptions options)
        {
            var jsonObjectCopy = new JsonObject();
            foreach (var property in value.GetType().GetProperties())
            {
                var propertyValue = property.GetValue(value);
                if (propertyValue != null)
                {
                    JsonNode jsonNode = JsonNode.Parse(JsonSerializer.Serialize(propertyValue, options));
                    jsonObjectCopy.Add(property.Name, jsonNode);
                }
            }
            jsonObjectCopy.WriteTo(writer);
        }
    }
}
