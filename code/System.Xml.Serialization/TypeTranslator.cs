// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190813-190849

internal class TypeTranslator // TypeDefIndex: 2053
{
	// Fields
	private static Hashtable nameCache; // 0x0
	private static Hashtable primitiveTypes; // 0x8
	private static Hashtable primitiveArrayTypes; // 0x10
	private static Hashtable nullableTypes; // 0x18

	// Methods

	// RVA: 0x1B1A9FC Offset: 0x1B1A9FC VA: 0x1B1A9FC
	private static void .cctor() { }

	// RVA: 0x1B17FB0 Offset: 0x1B17FB0 VA: 0x1B17FB0
	public static TypeData GetTypeData(Type type) { }

	// RVA: 0x1B1CA38 Offset: 0x1B1CA38 VA: 0x1B1CA38
	public static TypeData GetTypeData(Type runtimeType, string xmlDataType, bool underlyingEnumType = False) { }

	// RVA: 0x1B1D44C Offset: 0x1B1D44C VA: 0x1B1D44C
	public static TypeData GetPrimitiveTypeData(string typeName) { }

	// RVA: 0x1B1D4B4 Offset: 0x1B1D4B4 VA: 0x1B1D4B4
	public static TypeData GetPrimitiveTypeData(string typeName, bool nullable) { }

	// RVA: 0x1B1D6CC Offset: 0x1B1D6CC VA: 0x1B1D6CC
	public static TypeData FindPrimitiveTypeData(string typeName) { }

	// RVA: 0x1B186CC Offset: 0x1B186CC VA: 0x1B186CC
	public static string GetArrayName(string elemName) { }

	// RVA: 0x1B1D790 Offset: 0x1B1D790 VA: 0x1B1D790
	public static void ParseArrayType(string arrayType, out string type, out string ns, out string dimensions) { }
}

// Namespace: System.Xml.Serialization
[AttributeUsageAttribute] // RVA: 0xD9DB48 Offset: 0xD9DB48 VA: 0xD9DB48
