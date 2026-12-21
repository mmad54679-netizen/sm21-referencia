// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 192729-192852

internal class XmlTypeMapElementInfo // TypeDefIndex: 2104
{
	// Fields
	private string _elementName; // 0x10
	private string _namespace; // 0x18
	private XmlSchemaForm _form; // 0x20
	private XmlTypeMapMember _member; // 0x28
	private object _choiceValue; // 0x30
	private bool _isNullable; // 0x38
	private int _nestingLevel; // 0x3C
	private XmlTypeMapping _mappedType; // 0x40
	private TypeData _type; // 0x48
	private bool _wrappedElement; // 0x50
	private int _explicitOrder; // 0x54

	// Properties
	public TypeData TypeData { get; }
	public object ChoiceValue { get; set; }
	public string ElementName { get; set; }
	public string Namespace { get; set; }
	public string DataTypeNamespace { get; }
	public string DataTypeName { get; }
	public XmlSchemaForm Form { get; set; }
	public XmlTypeMapping MappedType { get; set; }
	public bool IsNullable { get; set; }
	public XmlTypeMapMember Member { get; }
	public int NestingLevel { set; }
	public bool MultiReferenceType { get; }
	public bool WrappedElement { get; set; }
	public bool IsTextElement { get; set; }
	public bool IsUnnamedAnyElement { get; set; }
	public int ExplicitOrder { get; set; }

	// Methods

	// RVA: 0x1AAB880 Offset: 0x1AAB880 VA: 0x1AAB880
	public void .ctor(XmlTypeMapMember member, TypeData type) { }

	// RVA: 0x1AAB934 Offset: 0x1AAB934 VA: 0x1AAB934
	public TypeData get_TypeData() { }

	// RVA: 0x1AAB93C Offset: 0x1AAB93C VA: 0x1AAB93C
	public object get_ChoiceValue() { }

	// RVA: 0x1AAB944 Offset: 0x1AAB944 VA: 0x1AAB944
	public void set_ChoiceValue(object value) { }

	// RVA: 0x1AAB94C Offset: 0x1AAB94C VA: 0x1AAB94C
	public string get_ElementName() { }

	// RVA: 0x1AAB954 Offset: 0x1AAB954 VA: 0x1AAB954
	public void set_ElementName(string value) { }

	// RVA: 0x1AAB95C Offset: 0x1AAB95C VA: 0x1AAB95C
	public string get_Namespace() { }

	// RVA: 0x1AAB964 Offset: 0x1AAB964 VA: 0x1AAB964
	public void set_Namespace(string value) { }

	// RVA: 0x1AAB96C Offset: 0x1AAB96C VA: 0x1AAB96C
	public string get_DataTypeNamespace() { }

	// RVA: 0x1AABA5C Offset: 0x1AABA5C VA: 0x1AABA5C
	public string get_DataTypeName() { }

	// RVA: 0x1AABA8C Offset: 0x1AABA8C VA: 0x1AABA8C
	public XmlSchemaForm get_Form() { }

	// RVA: 0x1AABA94 Offset: 0x1AABA94 VA: 0x1AABA94
	public void set_Form(XmlSchemaForm value) { }

	// RVA: 0x1AABA9C Offset: 0x1AABA9C VA: 0x1AABA9C
	public XmlTypeMapping get_MappedType() { }

	// RVA: 0x1AABAA4 Offset: 0x1AABAA4 VA: 0x1AABAA4
	public void set_MappedType(XmlTypeMapping value) { }

	// RVA: 0x1AABAAC Offset: 0x1AABAAC VA: 0x1AABAAC
	public bool get_IsNullable() { }

	// RVA: 0x1AABAB4 Offset: 0x1AABAB4 VA: 0x1AABAB4
	public void set_IsNullable(bool value) { }

	// RVA: 0x1AABAC0 Offset: 0x1AABAC0 VA: 0x1AABAC0
	public XmlTypeMapMember get_Member() { }

	// RVA: 0x1AABAC8 Offset: 0x1AABAC8 VA: 0x1AABAC8
	public void set_NestingLevel(int value) { }

	// RVA: 0x1AABAD0 Offset: 0x1AABAD0 VA: 0x1AABAD0
	public bool get_MultiReferenceType() { }

	// RVA: 0x1AABAF0 Offset: 0x1AABAF0 VA: 0x1AABAF0
	public bool get_WrappedElement() { }

	// RVA: 0x1AABAF8 Offset: 0x1AABAF8 VA: 0x1AABAF8
	public void set_WrappedElement(bool value) { }

	// RVA: 0x1AABB04 Offset: 0x1AABB04 VA: 0x1AABB04
	public bool get_IsTextElement() { }

	// RVA: 0x1AABB58 Offset: 0x1AABB58 VA: 0x1AABB58
	public void set_IsTextElement(bool value) { }

	// RVA: 0x1AABC0C Offset: 0x1AABC0C VA: 0x1AABC0C
	public bool get_IsUnnamedAnyElement() { }

	// RVA: 0x1AABC68 Offset: 0x1AABC68 VA: 0x1AABC68
	public void set_IsUnnamedAnyElement(bool value) { }

	// RVA: 0x1AABD18 Offset: 0x1AABD18 VA: 0x1AABD18
	public int get_ExplicitOrder() { }

	// RVA: 0x1AABD20 Offset: 0x1AABD20 VA: 0x1AABD20
	public void set_ExplicitOrder(int value) { }

	// RVA: 0x1AABD28 Offset: 0x1AABD28 VA: 0x1AABD28 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x1AABE84 Offset: 0x1AABE84 VA: 0x1AABE84 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Xml.Serialization
