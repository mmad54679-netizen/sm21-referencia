// namespace: System.Data
// kind: class
// source: dump.cs lines 327554-327655

internal sealed class SimpleType : ISerializable // TypeDefIndex: 5418
{
	// Fields
	private string _baseType; // 0x10
	private SimpleType _baseSimpleType; // 0x18
	private XmlQualifiedName _xmlBaseType; // 0x20
	private string _name; // 0x28
	private int _length; // 0x30
	private int _minLength; // 0x34
	private int _maxLength; // 0x38
	private string _pattern; // 0x40
	private string _ns; // 0x48
	private string _maxExclusive; // 0x50
	private string _maxInclusive; // 0x58
	private string _minExclusive; // 0x60
	private string _minInclusive; // 0x68
	internal string _enumeration; // 0x70

	// Properties
	internal string BaseType { get; }
	internal XmlQualifiedName XmlBaseType { get; }
	internal string Name { get; }
	internal string Namespace { get; }
	internal int Length { get; }
	internal int MaxLength { get; set; }
	internal SimpleType BaseSimpleType { get; }
	public string SimpleTypeQualifiedName { get; }

	// Methods

	// RVA: 0x1B7370C Offset: 0x1B7370C VA: 0x1B7370C
	internal void .ctor(string baseType) { }

	// RVA: 0x1B737E4 Offset: 0x1B737E4 VA: 0x1B737E4
	internal void .ctor(XmlSchemaSimpleType node) { }

	// RVA: 0x1B7403C Offset: 0x1B7403C VA: 0x1B7403C Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1B73940 Offset: 0x1B73940 VA: 0x1B73940
	internal void LoadTypeValues(XmlSchemaSimpleType node) { }

	// RVA: 0x1B7409C Offset: 0x1B7409C VA: 0x1B7409C
	internal bool IsPlainString() { }

	// RVA: 0x1B741D8 Offset: 0x1B741D8 VA: 0x1B741D8
	internal string get_BaseType() { }

	// RVA: 0x1B741E0 Offset: 0x1B741E0 VA: 0x1B741E0
	internal XmlQualifiedName get_XmlBaseType() { }

	// RVA: 0x1B741E8 Offset: 0x1B741E8 VA: 0x1B741E8
	internal string get_Name() { }

	// RVA: 0x1B741F0 Offset: 0x1B741F0 VA: 0x1B741F0
	internal string get_Namespace() { }

	// RVA: 0x1B741F8 Offset: 0x1B741F8 VA: 0x1B741F8
	internal int get_Length() { }

	// RVA: 0x1B74200 Offset: 0x1B74200 VA: 0x1B74200
	internal int get_MaxLength() { }

	// RVA: 0x1B74208 Offset: 0x1B74208 VA: 0x1B74208
	internal void set_MaxLength(int value) { }

	// RVA: 0x1B74210 Offset: 0x1B74210 VA: 0x1B74210
	internal SimpleType get_BaseSimpleType() { }

	// RVA: 0x1B74218 Offset: 0x1B74218 VA: 0x1B74218
	public string get_SimpleTypeQualifiedName() { }

	// RVA: 0x1B74290 Offset: 0x1B74290 VA: 0x1B74290
	internal string QualifiedName(string name) { }

	// RVA: 0x1B74314 Offset: 0x1B74314 VA: 0x1B74314
	internal XmlNode ToNode(XmlDocument dc, Hashtable prefixes, bool inRemoting) { }

	// RVA: 0x1B74704 Offset: 0x1B74704 VA: 0x1B74704
	internal static SimpleType CreateEnumeratedType(string values) { }

	// RVA: 0x1B74778 Offset: 0x1B74778 VA: 0x1B74778
	internal static SimpleType CreateByteArrayType(string encoding) { }

	// RVA: 0x1B747DC Offset: 0x1B747DC VA: 0x1B747DC
	internal static SimpleType CreateLimitedStringType(int length) { }

	// RVA: 0x1B74850 Offset: 0x1B74850 VA: 0x1B74850
	internal static SimpleType CreateSimpleType(StorageType typeCode, Type type) { }

	// RVA: 0x1B74934 Offset: 0x1B74934 VA: 0x1B74934
	internal string HasConflictingDefinition(SimpleType otherSimpleType) { }

	// RVA: 0x1B74A14 Offset: 0x1B74A14 VA: 0x1B74A14
	internal bool CanHaveMaxLength() { }

	// RVA: 0x1B74A80 Offset: 0x1B74A80 VA: 0x1B74A80
	internal void ConvertToAnnonymousSimpleType() { }
}

// Namespace: System.Data
[DefaultPropertyAttribute] // RVA: 0xDF8C74 Offset: 0xDF8C74 VA: 0xDF8C74
