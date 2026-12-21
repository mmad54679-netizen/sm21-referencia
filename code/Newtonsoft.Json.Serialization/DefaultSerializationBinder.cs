// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 382658-382692

public class DefaultSerializationBinder : SerializationBinder, ISerializationBinder // TypeDefIndex: 6881
{
	// Fields
	internal static readonly DefaultSerializationBinder Instance; // 0x0
	[NullableAttribute] // RVA: 0xE177A4 Offset: 0xE177A4 VA: 0xE177A4
	private readonly ThreadSafeStore<StructMultiKey<string, string>, Type> _typeCache; // 0x10

	// Methods

	// RVA: 0x1ADABF0 Offset: 0x1ADABF0 VA: 0x1ADABF0
	public void .ctor() { }

	// RVA: 0x1ADACA4 Offset: 0x1ADACA4 VA: 0x1ADACA4
	private Type GetTypeFromTypeNameKey(StructMultiKey<string, string> typeNameKey) { }

	// RVA: 0x1ADB0F4 Offset: 0x1ADB0F4 VA: 0x1ADB0F4
	private Type GetGenericTypeFromTypeName(string typeName, Assembly assembly) { }

	// RVA: 0x1ADB340 Offset: 0x1ADB340 VA: 0x1ADB340
	private Type GetTypeByName(StructMultiKey<string, string> typeNameKey) { }

	// RVA: 0x1ADB3B0 Offset: 0x1ADB3B0 VA: 0x1ADB3B0 Slot: 5
	public override Type BindToType(string assemblyName, string typeName) { }

	[NullableContextAttribute] // RVA: 0xE1B63C Offset: 0xE1B63C VA: 0xE1B63C
	// RVA: 0x1ADB434 Offset: 0x1ADB434 VA: 0x1ADB434 Slot: 4
	public override void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	// RVA: 0x1ADB4A8 Offset: 0x1ADB4A8 VA: 0x1ADB4A8
	private static void .cctor() { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableAttribute] // RVA: 0xE13FB8 Offset: 0xE13FB8 VA: 0xE13FB8
[NullableContextAttribute] // RVA: 0xE13FB8 Offset: 0xE13FB8 VA: 0xE13FB8
