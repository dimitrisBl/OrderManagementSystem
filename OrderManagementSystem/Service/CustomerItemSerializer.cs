namespace OrderManagementSystem.Service;


using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

using OrderManagementSystem.Interfaces;


/// <summary>
/// ICustomerItem Polymorphic Serialization 
/// </summary>
public class CustomerItemSerializer
{
    /// <summary>
    /// Used when we pass ICustomerItem
    /// object from a ContentPage to another
    /// </summary>
    /// <param name="item">ICustomerItem object</param>
    /// <returns>The Json object of this ICustomerItem</returns>
    public static string Serialize(ICustomerItem item)
    {
        var serializeOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new CustomerItemConverter() },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        return JsonSerializer.Serialize(item, serializeOptions);
    }

    /// <summary>
    /// Used when we pass ICustomerItem
    /// object from a ContentPage to another
    /// </summary>
    /// <param name="json">ICustomerItem object as Json</param>
    /// <param name="targetType">The Type of ICustomerItem as string</param>
    /// <returns>ICustomerItem object</returns>
    public static ICustomerItem Deserialize(string json, string targetType)
    {
        return (ICustomerItem)JsonSerializer.Deserialize(json, Type.GetType(targetType));
    }

    private class CustomerItemConverter : JsonConverter<ICustomerItem>
    {
        /// <summary>
        /// Not used
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="typeToConvert"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public override ICustomerItem? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var jsonObject = JsonDocument.ParseValue(ref reader).RootElement;

            var typeName = jsonObject.GetProperty("type").GetString();

            Type targetType = Type.GetType(typeName);

            return (ICustomerItem)JsonSerializer.Deserialize(jsonObject.GetRawText(), targetType, options);
        }

        public override void Write(Utf8JsonWriter writer, ICustomerItem value, JsonSerializerOptions options)
        {
            var jsonObjectCopy = new JsonObject();

            foreach (var property in value.GetType().GetProperties())
            {
                var propertyValue = property.GetValue(value);

                // Αν η ιδιότητα είναι null, την αγνοούμε
                if (propertyValue != null)
                {
                    JsonNode jsonNode = JsonNode.Parse(JsonSerializer.Serialize(propertyValue, options));
                    jsonObjectCopy.Add(property.Name, jsonNode);
                }
            }

            //jsonObjectCopy.Add("type", value.GetType().AssemblyQualifiedName); // Not used

            jsonObjectCopy.WriteTo(writer);
        }
    }

}

