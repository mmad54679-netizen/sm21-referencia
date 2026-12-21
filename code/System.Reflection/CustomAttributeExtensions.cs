// namespace: System.Reflection
// kind: class
// source: dump.cs lines 61859-61927

public static class CustomAttributeExtensions // TypeDefIndex: 499
{
	// Methods

	[ExtensionAttribute] // RVA: 0xD992B0 Offset: 0xD992B0 VA: 0xD992B0
	// RVA: 0x23D6B68 Offset: 0x23D6B68 VA: 0x23D6B68
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType) { }

	[ExtensionAttribute] // RVA: 0xD992C0 Offset: 0xD992C0 VA: 0xD992C0
	// RVA: 0x23D6B70 Offset: 0x23D6B70 VA: 0x23D6B70
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType) { }

	[ExtensionAttribute] // RVA: 0xD992D0 Offset: 0xD992D0 VA: 0xD992D0
	// RVA: 0x23D6B78 Offset: 0x23D6B78 VA: 0x23D6B78
	public static Attribute GetCustomAttribute(ParameterInfo element, Type attributeType) { }

	[ExtensionAttribute] // RVA: 0xD992E0 Offset: 0xD992E0 VA: 0xD992E0
	// RVA: -1 Offset: -1
	public static T GetCustomAttribute<T>(Assembly element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1722B88 Offset: 0x1722B88 VA: 0x1722B88
	|-CustomAttributeExtensions.GetCustomAttribute<object>
	|-CustomAttributeExtensions.GetCustomAttribute<NeutralResourcesLanguageAttribute>
	*/

	[ExtensionAttribute] // RVA: 0xD992F0 Offset: 0xD992F0 VA: 0xD992F0
	// RVA: -1 Offset: -1
	public static T GetCustomAttribute<T>(MemberInfo element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1722C58 Offset: 0x1722C58 VA: 0x1722C58
	|-CustomAttributeExtensions.GetCustomAttribute<DefaultMemberAttribute>
	|-CustomAttributeExtensions.GetCustomAttribute<XmlTypeConvertorAttribute>
	|-CustomAttributeExtensions.GetCustomAttribute<object>
	*/

	[ExtensionAttribute] // RVA: 0xD99300 Offset: 0xD99300 VA: 0xD99300
	// RVA: -1 Offset: -1
	public static T GetCustomAttribute<T>(ParameterInfo element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1722D28 Offset: 0x1722D28 VA: 0x1722D28
	|-CustomAttributeExtensions.GetCustomAttribute<DecimalConstantAttribute>
	|-CustomAttributeExtensions.GetCustomAttribute<object>
	*/

	[ExtensionAttribute] // RVA: 0xD99310 Offset: 0xD99310 VA: 0xD99310
	// RVA: 0x23D6B80 Offset: 0x23D6B80 VA: 0x23D6B80
	public static Attribute GetCustomAttribute(ParameterInfo element, Type attributeType, bool inherit) { }

	[ExtensionAttribute] // RVA: 0xD99320 Offset: 0xD99320 VA: 0xD99320
	// RVA: -1 Offset: -1
	public static T GetCustomAttribute<T>(ParameterInfo element, bool inherit) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1722DF8 Offset: 0x1722DF8 VA: 0x1722DF8
	|-CustomAttributeExtensions.GetCustomAttribute<DateTimeConstantAttribute>
	|-CustomAttributeExtensions.GetCustomAttribute<MarshalAsAttribute>
	|-CustomAttributeExtensions.GetCustomAttribute<object>
	*/

	[ExtensionAttribute] // RVA: 0xD99330 Offset: 0xD99330 VA: 0xD99330
	// RVA: 0x23D6B8C Offset: 0x23D6B8C VA: 0x23D6B8C
	public static IEnumerable<Attribute> GetCustomAttributes(Assembly element) { }
}

// Namespace: System.Reflection
[ExtensionAttribute] // RVA: 0xD8EC00 Offset: 0xD8EC00 VA: 0xD8EC00
