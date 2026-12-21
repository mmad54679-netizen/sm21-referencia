// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191595-191636

public class XmlReflectionMember // TypeDefIndex: 2078
{
	// Fields
	private bool isReturnValue; // 0x10
	private string memberName; // 0x18
	private Type memberType; // 0x20
	private XmlAttributes xmlAttributes; // 0x28
	private Type declaringType; // 0x30

	// Properties
	public bool IsReturnValue { get; }
	public string MemberName { get; }
	public Type MemberType { get; }
	public XmlAttributes XmlAttributes { get; }
	internal Type DeclaringType { get; set; }

	// Methods

	// RVA: 0x21A650C Offset: 0x21A650C VA: 0x21A650C
	internal void .ctor(string name, Type type, XmlAttributes attributes) { }

	// RVA: 0x21A863C Offset: 0x21A863C VA: 0x21A863C
	public bool get_IsReturnValue() { }

	// RVA: 0x21A8644 Offset: 0x21A8644 VA: 0x21A8644
	public string get_MemberName() { }

	// RVA: 0x21A864C Offset: 0x21A864C VA: 0x21A864C
	public Type get_MemberType() { }

	// RVA: 0x21A5918 Offset: 0x21A5918 VA: 0x21A5918
	public XmlAttributes get_XmlAttributes() { }

	// RVA: 0x21A8654 Offset: 0x21A8654 VA: 0x21A8654
	internal Type get_DeclaringType() { }

	// RVA: 0x21A865C Offset: 0x21A865C VA: 0x21A865C
	internal void set_DeclaringType(Type value) { }
}

// Namespace: System.Xml.Serialization
[AttributeUsageAttribute] // RVA: 0xD9DDDC Offset: 0xD9DDDC VA: 0xD9DDDC
