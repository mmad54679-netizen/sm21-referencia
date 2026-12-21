// namespace: System
// kind: class
// source: dump.cs lines 55386-55448

internal static class MonoCustomAttrs // TypeDefIndex: 373
{
	// Fields
	private static Assembly corlib; // 0x0
	[ThreadStaticAttribute] // RVA: 0xD95E4C Offset: 0xD95E4C VA: 0xD95E4C
	private static Dictionary<Type, AttributeUsageAttribute> usage_cache; // 0x80000000
	private static readonly AttributeUsageAttribute DefaultAttributeUsage; // 0x8

	// Methods

	// RVA: 0x1FD8FE0 Offset: 0x1FD8FE0 VA: 0x1FD8FE0
	private static bool IsUserCattrProvider(object obj) { }

	// RVA: 0x1FD9260 Offset: 0x1FD9260 VA: 0x1FD9260
	internal static object[] GetCustomAttributesInternal(ICustomAttributeProvider obj, Type attributeType, bool pseudoAttrs) { }

	// RVA: 0x1FD9268 Offset: 0x1FD9268 VA: 0x1FD9268
	internal static object[] GetPseudoCustomAttributes(ICustomAttributeProvider obj, Type attributeType) { }

	// RVA: 0x1FD954C Offset: 0x1FD954C VA: 0x1FD954C
	private static object[] GetPseudoCustomAttributes(Type type) { }

	// RVA: 0x1FD96AC Offset: 0x1FD96AC VA: 0x1FD96AC
	internal static object[] GetCustomAttributesBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly) { }

	// RVA: 0x1FD9864 Offset: 0x1FD9864 VA: 0x1FD9864
	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	// RVA: 0x1FDA534 Offset: 0x1FDA534 VA: 0x1FDA534
	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, bool inherit) { }

	// RVA: 0x1FDA6AC Offset: 0x1FDA6AC VA: 0x1FDA6AC
	private static CustomAttributeData[] GetCustomAttributesDataInternal(ICustomAttributeProvider obj) { }

	// RVA: 0x1FDA6B0 Offset: 0x1FDA6B0 VA: 0x1FDA6B0
	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj) { }

	// RVA: 0x1FDA764 Offset: 0x1FDA764 VA: 0x1FDA764
	internal static bool IsDefined(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	// RVA: 0x1FDAA1C Offset: 0x1FDAA1C VA: 0x1FDAA1C
	internal static bool IsDefinedInternal(ICustomAttributeProvider obj, Type AttributeType) { }

	// RVA: 0x1FDAA20 Offset: 0x1FDAA20 VA: 0x1FDAA20
	private static PropertyInfo GetBasePropertyDefinition(MonoProperty property) { }

	// RVA: 0x1FDACDC Offset: 0x1FDACDC VA: 0x1FDACDC
	private static EventInfo GetBaseEventDefinition(MonoEvent evt) { }

	// RVA: 0x1FDA198 Offset: 0x1FDA198 VA: 0x1FDA198
	private static ICustomAttributeProvider GetBase(ICustomAttributeProvider obj) { }

	// RVA: 0x1FDAEA4 Offset: 0x1FDAEA4 VA: 0x1FDAEA4
	private static AttributeUsageAttribute RetrieveAttributeUsageNoCache(Type attributeType) { }

	// RVA: 0x1FDA3C8 Offset: 0x1FDA3C8 VA: 0x1FDA3C8
	private static AttributeUsageAttribute RetrieveAttributeUsage(Type attributeType) { }

	// RVA: 0x1FDB100 Offset: 0x1FDB100 VA: 0x1FDB100
	private static void .cctor() { }
}

// Namespace: 
