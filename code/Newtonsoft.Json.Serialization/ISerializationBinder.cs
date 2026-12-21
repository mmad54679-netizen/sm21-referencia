// namespace: Newtonsoft.Json.Serialization
// kind: interface
// source: dump.cs lines 382803-382816

public interface ISerializationBinder // TypeDefIndex: 6887
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Type BindToType(string assemblyName, string typeName);

	[NullableContextAttribute] // RVA: 0xE1B6B0 Offset: 0xE1B6B0 VA: 0xE1B6B0
	// RVA: -1 Offset: -1 Slot: 1
	public abstract void BindToName(Type serializedType, out string assemblyName, out string typeName);
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE14088 Offset: 0xE14088 VA: 0xE14088
