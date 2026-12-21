// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215906-216047

public sealed class TypeDescriptor // TypeDefIndex: 2721
{
	// Fields
	private static WeakHashtable _providerTable; // 0x0
	private static Hashtable _providerTypeTable; // 0x8
	private static Hashtable _defaultProviders; // 0x10
	private static WeakHashtable _associationTable; // 0x18
	private static int _metadataVersion; // 0x20
	private static int _collisionIndex; // 0x24
	private static BooleanSwitch TraceDescriptor; // 0x28
	private static readonly Guid[] _pipelineInitializeKeys; // 0x30
	private static readonly Guid[] _pipelineMergeKeys; // 0x38
	private static readonly Guid[] _pipelineFilterKeys; // 0x40
	private static readonly Guid[] _pipelineAttributeFilterKeys; // 0x48
	private static object _internalSyncObject; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xDA42C4 Offset: 0xDA42C4 VA: 0xDA42C4
	private static RefreshEventHandler Refreshed; // 0x58

	// Properties
	[EditorBrowsableAttribute] // RVA: 0xDA4FA4 Offset: 0xDA4FA4 VA: 0xDA4FA4
	public static Type ComObjectType { get; }
	[EditorBrowsableAttribute] // RVA: 0xDA4FB8 Offset: 0xDA4FB8 VA: 0xDA4FB8
	public static Type InterfaceType { get; }
	internal static int MetadataVersion { get; }

	// Methods

	// RVA: 0x23940F0 Offset: 0x23940F0 VA: 0x23940F0
	public static Type get_ComObjectType() { }

	// RVA: 0x2394160 Offset: 0x2394160 VA: 0x2394160
	public static Type get_InterfaceType() { }

	// RVA: 0x23941D0 Offset: 0x23941D0 VA: 0x23941D0
	internal static int get_MetadataVersion() { }

	[EditorBrowsableAttribute] // RVA: 0xDA49E0 Offset: 0xDA49E0 VA: 0xDA49E0
	// RVA: 0x2394238 Offset: 0x2394238 VA: 0x2394238
	public static void AddProvider(TypeDescriptionProvider provider, Type type) { }

	// RVA: 0x2394EEC Offset: 0x2394EEC VA: 0x2394EEC
	private static void CheckDefaultProvider(Type type) { }

	// RVA: 0x23954F4 Offset: 0x23954F4 VA: 0x23954F4
	public static object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args) { }

	// RVA: 0x2395800 Offset: 0x2395800 VA: 0x2395800
	private static ArrayList FilterMembers(IList members, Attribute[] attributes) { }

	[EditorBrowsableAttribute] // RVA: 0xDA49F4 Offset: 0xDA49F4 VA: 0xDA49F4
	// RVA: 0x238F3B0 Offset: 0x238F3B0 VA: 0x238F3B0
	public static object GetAssociation(Type type, object primary) { }

	// RVA: 0x2390438 Offset: 0x2390438 VA: 0x2390438
	public static AttributeCollection GetAttributes(Type componentType) { }

	// RVA: 0x23917C0 Offset: 0x23917C0 VA: 0x23917C0
	public static AttributeCollection GetAttributes(object component) { }

	[EditorBrowsableAttribute] // RVA: 0xDA4A08 Offset: 0xDA4A08 VA: 0xDA4A08
	// RVA: 0x2395CF8 Offset: 0x2395CF8 VA: 0x2395CF8
	public static AttributeCollection GetAttributes(object component, bool noCustomTypeDesc) { }

	// RVA: 0x238D238 Offset: 0x238D238 VA: 0x238D238
	internal static IDictionary GetCache(object instance) { }

	// RVA: 0x239948C Offset: 0x239948C VA: 0x239948C
	public static TypeConverter GetConverter(Type type) { }

	// RVA: 0x2395C04 Offset: 0x2395C04 VA: 0x2395C04
	internal static ICustomTypeDescriptor GetDescriptor(Type type, string typeName) { }

	// RVA: 0x2396160 Offset: 0x2396160 VA: 0x2396160
	internal static ICustomTypeDescriptor GetDescriptor(object component, bool noCustomTypeDesc) { }

	// RVA: 0x239634C Offset: 0x239634C VA: 0x239634C
	internal static ICustomTypeDescriptor GetExtendedDescriptor(object component) { }

	// RVA: 0x23995AC Offset: 0x23995AC VA: 0x23995AC
	private static string GetExtenderCollisionSuffix(MemberDescriptor member) { }

	// RVA: 0x23998B8 Offset: 0x23998B8 VA: 0x23998B8
	private static Type GetNodeForBaseType(Type searchType) { }

	// RVA: 0x23999B4 Offset: 0x23999B4 VA: 0x23999B4
	public static PropertyDescriptorCollection GetProperties(object component) { }

	[EditorBrowsableAttribute] // RVA: 0xDA4A1C Offset: 0xDA4A1C VA: 0xDA4A1C
	// RVA: 0x2399A1C Offset: 0x2399A1C VA: 0x2399A1C
	public static PropertyDescriptorCollection GetProperties(object component, bool noCustomTypeDesc) { }

	// RVA: 0x2399A98 Offset: 0x2399A98 VA: 0x2399A98
	private static PropertyDescriptorCollection GetPropertiesImpl(object component, Attribute[] attributes, bool noCustomTypeDesc, bool noAttributes) { }

	// RVA: 0x239A7A4 Offset: 0x239A7A4 VA: 0x239A7A4
	internal static TypeDescriptionProvider GetProviderRecursive(Type type) { }

	[EditorBrowsableAttribute] // RVA: 0xDA4A30 Offset: 0xDA4A30 VA: 0xDA4A30
	// RVA: 0x239A80C Offset: 0x239A80C VA: 0x239A80C
	public static Type GetReflectionType(Type type) { }

	// RVA: 0x2395798 Offset: 0x2395798 VA: 0x2395798
	private static TypeDescriptor.TypeDescriptionNode NodeFor(Type type) { }

	// RVA: 0x2394488 Offset: 0x2394488 VA: 0x2394488
	private static TypeDescriptor.TypeDescriptionNode NodeFor(Type type, bool createDelegator) { }

	// RVA: 0x2399424 Offset: 0x2399424 VA: 0x2399424
	private static TypeDescriptor.TypeDescriptionNode NodeFor(object instance) { }

	// RVA: 0x239A8FC Offset: 0x239A8FC VA: 0x239A8FC
	private static TypeDescriptor.TypeDescriptionNode NodeFor(object instance, bool createDelegator) { }

	// RVA: 0x239A154 Offset: 0x239A154 VA: 0x239A154
	private static ICollection PipelineAttributeFilter(int pipelineType, ICollection members, Attribute[] filter, object instance, IDictionary cache) { }

	// RVA: 0x23974F0 Offset: 0x23974F0 VA: 0x23974F0
	private static ICollection PipelineFilter(int pipelineType, ICollection members, object instance, IDictionary cache) { }

	// RVA: 0x2398CBC Offset: 0x2398CBC VA: 0x2398CBC
	private static ICollection PipelineInitialize(int pipelineType, ICollection members, IDictionary cache) { }

	// RVA: 0x2396408 Offset: 0x2396408 VA: 0x2396408
	private static ICollection PipelineMerge(int pipelineType, ICollection primary, ICollection secondary, object instance, IDictionary cache) { }

	// RVA: 0x239AB74 Offset: 0x239AB74 VA: 0x239AB74
	private static void RaiseRefresh(Type type) { }

	// RVA: 0x23949D0 Offset: 0x23949D0 VA: 0x23949D0
	public static void Refresh(Type type) { }

	// RVA: 0x2395B70 Offset: 0x2395B70 VA: 0x2395B70
	private static bool ShouldHideMember(MemberDescriptor member, Attribute attribute) { }

	// RVA: 0x239AC24 Offset: 0x239AC24 VA: 0x239AC24
	public static void SortDescriptorArray(IList infos) { }

	// RVA: 0x239AD1C Offset: 0x239AD1C VA: 0x239AD1C
	private static void .cctor() { }
}

// Namespace: 
