// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190577-190608

internal class ReflectionHelper // TypeDefIndex: 2046
{
	// Fields
	private Hashtable _clrTypes; // 0x10
	private Hashtable _schemaTypes; // 0x18
	private static readonly ParameterModifier[] empty_modifiers; // 0x0

	// Methods

	// RVA: 0x1B178A4 Offset: 0x1B178A4 VA: 0x1B178A4
	public void RegisterSchemaType(XmlTypeMapping map, string xmlType, string ns) { }

	// RVA: 0x1B17978 Offset: 0x1B17978 VA: 0x1B17978
	public XmlTypeMapping GetRegisteredSchemaType(string xmlType, string ns) { }

	// RVA: 0x1B17A48 Offset: 0x1B17A48 VA: 0x1B17A48
	public void RegisterClrType(XmlTypeMapping map, Type type, string ns) { }

	// RVA: 0x1B17B8C Offset: 0x1B17B8C VA: 0x1B17B8C
	public XmlTypeMapping GetRegisteredClrType(Type type, string ns) { }

	// RVA: 0x1B17CCC Offset: 0x1B17CCC VA: 0x1B17CCC
	public static void CheckSerializableType(Type type, bool allowPrivateConstructors) { }

	// RVA: 0x1B1801C Offset: 0x1B1801C VA: 0x1B1801C
	public void .ctor() { }

	// RVA: 0x1B180A4 Offset: 0x1B180A4 VA: 0x1B180A4
	private static void .cctor() { }
}

// Namespace: System.Xml.Serialization
