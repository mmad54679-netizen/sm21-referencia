// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376224-376254

public abstract class JsonConverter // TypeDefIndex: 6744
{
	// Properties
	public virtual bool CanRead { get; }
	public virtual bool CanWrite { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void WriteJson(JsonWriter writer, object value, JsonSerializer serializer);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract bool CanConvert(Type objectType);

	// RVA: 0x1A5578C Offset: 0x1A5578C VA: 0x1A5578C Slot: 7
	public virtual bool get_CanRead() { }

	// RVA: 0x1A55794 Offset: 0x1A55794 VA: 0x1A55794 Slot: 8
	public virtual bool get_CanWrite() { }

	// RVA: 0x1A431E4 Offset: 0x1A431E4 VA: 0x1A431E4
	protected void .ctor() { }
}

// Namespace: Newtonsoft.Json
[NullableContextAttribute] // RVA: 0xE12CB8 Offset: 0xE12CB8 VA: 0xE12CB8
[AttributeUsageAttribute] // RVA: 0xE12CB8 Offset: 0xE12CB8 VA: 0xE12CB8
[NullableAttribute] // RVA: 0xE12CB8 Offset: 0xE12CB8 VA: 0xE12CB8
