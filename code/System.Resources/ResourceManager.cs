// namespace: System.Resources
// kind: class
// source: dump.cs lines 61450-61504

public class ResourceManager // TypeDefIndex: 488
{
	// Fields
	[ObsoleteAttribute] // RVA: 0xD95FB4 Offset: 0xD95FB4 VA: 0xD95FB4
	protected Hashtable ResourceSets; // 0x10
	private Dictionary<string, ResourceSet> _resourceSets; // 0x18
	protected Assembly MainAssembly; // 0x20
	private CultureInfo _neutralResourcesCulture; // 0x28
	private ResourceManager.CultureNameResourceSetPair _lastUsedResourceCache; // 0x30
	private bool UseManifest; // 0x38
	[OptionalFieldAttribute] // RVA: 0xD95FEC Offset: 0xD95FEC VA: 0xD95FEC
	private bool UseSatelliteAssem; // 0x39
	[OptionalFieldAttribute] // RVA: 0xD96024 Offset: 0xD96024 VA: 0xD96024
	private UltimateResourceFallbackLocation _fallbackLoc; // 0x3C
	[OptionalFieldAttribute] // RVA: 0xD96034 Offset: 0xD96034 VA: 0xD96034
	private Assembly _callingAssembly; // 0x40
	[OptionalFieldAttribute] // RVA: 0xD9606C Offset: 0xD9606C VA: 0xD9606C
	private RuntimeAssembly m_callingAssembly; // 0x48
	private IResourceGroveler resourceGroveler; // 0x50
	public static readonly int MagicNumber; // 0x0
	public static readonly int HeaderVersionNumber; // 0x4
	private static readonly Type _minResourceSet; // 0x8
	internal static readonly string ResReaderTypeName; // 0x10
	internal static readonly string ResSetTypeName; // 0x18
	internal static readonly string MscorlibName; // 0x20
	internal static readonly int DEBUG; // 0x28

	// Methods

	// RVA: 0x23E6FD8 Offset: 0x23E6FD8 VA: 0x23E6FD8
	private void Init() { }

	// RVA: 0x23E7060 Offset: 0x23E7060 VA: 0x23E7060
	protected void .ctor() { }

	[OnDeserializingAttribute] // RVA: 0xD9926C Offset: 0xD9926C VA: 0xD9926C
	// RVA: 0x23E71C0 Offset: 0x23E71C0 VA: 0x23E71C0
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserializedAttribute] // RVA: 0xD9927C Offset: 0xD9927C VA: 0xD9927C
	// RVA: 0x23E71D0 Offset: 0x23E71D0 VA: 0x23E71D0
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializingAttribute] // RVA: 0xD9928C Offset: 0xD9928C VA: 0xD9928C
	// RVA: 0x23E732C Offset: 0x23E732C VA: 0x23E732C
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x23E739C Offset: 0x23E739C VA: 0x23E739C
	internal static bool CompareNames(string asmTypeName1, string typeName2, AssemblyName asmName2) { }

	// RVA: 0x23E75FC Offset: 0x23E75FC VA: 0x23E75FC
	private static void .cctor() { }
}

// Namespace: 
