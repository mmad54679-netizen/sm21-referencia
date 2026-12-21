// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215481-215589

internal sealed class ReflectTypeDescriptionProvider : TypeDescriptionProvider // TypeDefIndex: 2707
{
	// Fields
	private Hashtable _typeData; // 0x20
	private static Type[] _typeConstructor; // 0x0
	private static Hashtable _intrinsicTypeConverters; // 0x8
	private static object _intrinsicReferenceKey; // 0x10
	private static object _intrinsicNullableKey; // 0x18
	private static object _dictionaryKey; // 0x20
	private static Hashtable _propertyCache; // 0x28
	private static Hashtable _attributeCache; // 0x30
	private static Hashtable _extendedPropertyCache; // 0x38
	private static readonly Guid _extenderProviderKey; // 0x40
	private static readonly Guid _extenderPropertiesKey; // 0x50
	private static readonly Guid _extenderProviderPropertiesKey; // 0x60
	private static readonly Type[] _skipInterfaceAttributeList; // 0x70
	private static object _internalSyncObject; // 0x78

	// Properties
	private static Hashtable IntrinsicTypeConverters { get; }

	// Methods

	// RVA: 0x238B118 Offset: 0x238B118 VA: 0x238B118
	internal void .ctor() { }

	// RVA: 0x238B128 Offset: 0x238B128 VA: 0x238B128
	private static Hashtable get_IntrinsicTypeConverters() { }

	// RVA: 0x238B9D0 Offset: 0x238B9D0 VA: 0x238B9D0 Slot: 4
	public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args) { }

	// RVA: 0x238BB9C Offset: 0x238BB9C VA: 0x238BB9C
	private static object CreateInstance(Type objectType, Type callingType) { }

	// RVA: 0x238BCA4 Offset: 0x238BCA4 VA: 0x238BCA4
	internal AttributeCollection GetAttributes(Type type) { }

	// RVA: 0x238C43C Offset: 0x238C43C VA: 0x238C43C Slot: 5
	public override IDictionary GetCache(object instance) { }

	// RVA: 0x238C794 Offset: 0x238C794 VA: 0x238C794
	internal TypeConverter GetConverter(Type type, object instance) { }

	// RVA: 0x238CC48 Offset: 0x238CC48 VA: 0x238CC48
	internal AttributeCollection GetExtendedAttributes(object instance) { }

	// RVA: 0x238CCB0 Offset: 0x238CCB0 VA: 0x238CCB0
	internal TypeConverter GetExtendedConverter(object instance) { }

	// RVA: 0x238CCF0 Offset: 0x238CCF0 VA: 0x238CCF0
	internal PropertyDescriptorCollection GetExtendedProperties(object instance) { }

	// RVA: 0x238E0E4 Offset: 0x238E0E4 VA: 0x238E0E4 Slot: 7
	protected internal override IExtenderProvider[] GetExtenderProviders(object instance) { }

	// RVA: 0x238E54C Offset: 0x238E54C VA: 0x238E54C
	private static IExtenderProvider[] GetExtenders(ICollection components, object instance, IDictionary cache) { }

	// RVA: 0x238F024 Offset: 0x238F024 VA: 0x238F024
	internal object GetExtendedPropertyOwner(object instance, PropertyDescriptor pd) { }

	// RVA: 0x238F0D0 Offset: 0x238F0D0 VA: 0x238F0D0 Slot: 6
	public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	// RVA: 0x238F0D8 Offset: 0x238F0D8 VA: 0x238F0D8
	internal PropertyDescriptorCollection GetProperties(Type type) { }

	// RVA: 0x238F05C Offset: 0x238F05C VA: 0x238F05C
	internal object GetPropertyOwner(Type type, object instance, PropertyDescriptor pd) { }

	// RVA: 0x238FA00 Offset: 0x238FA00 VA: 0x238FA00 Slot: 8
	public override Type GetReflectionType(Type objectType, object instance) { }

	// RVA: 0x238BCC4 Offset: 0x238BCC4 VA: 0x238BCC4
	private ReflectTypeDescriptionProvider.ReflectedTypeData GetTypeData(Type type, bool createIfNeeded) { }

	// RVA: 0x238FA34 Offset: 0x238FA34 VA: 0x238FA34 Slot: 9
	public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

	// RVA: 0x238FA3C Offset: 0x238FA3C VA: 0x238FA3C
	private static Type GetTypeFromName(string typeName) { }

	// RVA: 0x238FB78 Offset: 0x238FB78 VA: 0x238FB78
	internal bool IsPopulated(Type type) { }

	// RVA: 0x238FBC8 Offset: 0x238FBC8 VA: 0x238FBC8
	private static Attribute[] ReflectGetAttributes(Type type) { }

	// RVA: 0x2390000 Offset: 0x2390000 VA: 0x2390000
	internal static Attribute[] ReflectGetAttributes(MemberInfo member) { }

	// RVA: 0x238D2B4 Offset: 0x238D2B4 VA: 0x238D2B4
	private static PropertyDescriptor[] ReflectGetExtendedProperties(IExtenderProvider provider) { }

	// RVA: 0x2390580 Offset: 0x2390580 VA: 0x2390580
	private static PropertyDescriptor[] ReflectGetProperties(Type type) { }

	// RVA: 0x2390BB4 Offset: 0x2390BB4 VA: 0x2390BB4
	internal void Refresh(Type type) { }

	// RVA: 0x2390BFC Offset: 0x2390BFC VA: 0x2390BFC
	private static object SearchIntrinsicTable(Hashtable table, Type callingType) { }

	// RVA: 0x2391500 Offset: 0x2391500 VA: 0x2391500
	private static void .cctor() { }
}

// Namespace: 
