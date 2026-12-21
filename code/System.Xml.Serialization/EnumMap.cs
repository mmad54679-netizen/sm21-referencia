// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 193391-193430

internal class EnumMap : ObjectMap // TypeDefIndex: 2119
{
	// Fields
	private readonly EnumMap.EnumMapMember[] _members; // 0x10
	private readonly bool _isFlags; // 0x18
	private readonly string[] _enumNames; // 0x20
	private readonly string[] _xmlNames; // 0x28
	private readonly long[] _values; // 0x30

	// Properties
	public bool IsFlags { get; }
	public string[] EnumNames { get; }
	public string[] XmlNames { get; }
	public long[] Values { get; }

	// Methods

	// RVA: 0x1B159B0 Offset: 0x1B159B0 VA: 0x1B159B0
	public void .ctor(EnumMap.EnumMapMember[] members, bool isFlags) { }

	// RVA: 0x1B15B4C Offset: 0x1B15B4C VA: 0x1B15B4C
	public bool get_IsFlags() { }

	// RVA: 0x1B15B54 Offset: 0x1B15B54 VA: 0x1B15B54
	public string[] get_EnumNames() { }

	// RVA: 0x1B15B5C Offset: 0x1B15B5C VA: 0x1B15B5C
	public string[] get_XmlNames() { }

	// RVA: 0x1B15B64 Offset: 0x1B15B64 VA: 0x1B15B64
	public long[] get_Values() { }

	// RVA: 0x1B15B6C Offset: 0x1B15B6C VA: 0x1B15B6C
	public string GetXmlName(string typeName, object enumValue) { }

	// RVA: 0x1B16194 Offset: 0x1B16194 VA: 0x1B16194
	public string GetEnumName(string typeName, string xmlName) { }
}

// Namespace: 
