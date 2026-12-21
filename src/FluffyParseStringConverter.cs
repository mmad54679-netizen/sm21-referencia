using System;
using Newtonsoft.Json;

internal class FluffyParseStringConverter : JsonConverter
{
	public static readonly FluffyParseStringConverter Singleton;

	public override bool CanConvert(Type t)
	{
		throw null;
	}

	public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
	{
		throw null;
	}

	public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
	{
		throw null;
	}

	public FluffyParseStringConverter()
	{
		throw null;
	}

	static FluffyParseStringConverter()
	{
		throw null;
	}
}
