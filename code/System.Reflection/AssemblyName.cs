// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63317-63421

public sealed class AssemblyName : ICloneable, ISerializable, IDeserializationCallback, _AssemblyName // TypeDefIndex: 555
{
	// Fields
	private string name; // 0x10
	private string codebase; // 0x18
	private int major; // 0x20
	private int minor; // 0x24
	private int build; // 0x28
	private int revision; // 0x2C
	private CultureInfo cultureinfo; // 0x30
	private AssemblyNameFlags flags; // 0x38
	private AssemblyHashAlgorithm hashalg; // 0x3C
	private StrongNameKeyPair keypair; // 0x40
	private byte[] publicKey; // 0x48
	private byte[] keyToken; // 0x50
	private AssemblyVersionCompatibility versioncompat; // 0x58
	private Version version; // 0x60
	private ProcessorArchitecture processor_architecture; // 0x68
	private AssemblyContentType contentType; // 0x6C

	// Properties
	public string Name { get; }
	public CultureInfo CultureInfo { get; }
	public AssemblyNameFlags Flags { get; }
	public string FullName { get; }
	public Version Version { get; set; }
	private bool IsPublicKeyValid { get; }

	// Methods

	// RVA: 0x1FE8A64 Offset: 0x1FE8A64 VA: 0x1FE8A64
	public void .ctor() { }

	// RVA: 0x1FE8A70 Offset: 0x1FE8A70 VA: 0x1FE8A70
	private static bool ParseAssemblyName(IntPtr name, out MonoAssemblyName aname, out bool is_version_definited, out bool is_token_defined) { }

	// RVA: 0x1FE8A74 Offset: 0x1FE8A74 VA: 0x1FE8A74
	public void .ctor(string assemblyName) { }

	// RVA: 0x1FE8F08 Offset: 0x1FE8F08 VA: 0x1FE8F08
	internal void .ctor(SerializationInfo si, StreamingContext sc) { }

	// RVA: 0x1FE928C Offset: 0x1FE928C VA: 0x1FE928C
	public string get_Name() { }

	// RVA: 0x1FE9294 Offset: 0x1FE9294 VA: 0x1FE9294
	public CultureInfo get_CultureInfo() { }

	// RVA: 0x1FE929C Offset: 0x1FE929C VA: 0x1FE929C
	public AssemblyNameFlags get_Flags() { }

	// RVA: 0x1FE92A4 Offset: 0x1FE92A4 VA: 0x1FE92A4
	public string get_FullName() { }

	// RVA: 0x1FE96BC Offset: 0x1FE96BC VA: 0x1FE96BC
	public Version get_Version() { }

	// RVA: 0x1FE96C4 Offset: 0x1FE96C4 VA: 0x1FE96C4
	public void set_Version(Version value) { }

	// RVA: 0x1FE9778 Offset: 0x1FE9778 VA: 0x1FE9778 Slot: 3
	public override string ToString() { }

	// RVA: 0x1FE97AC Offset: 0x1FE97AC VA: 0x1FE97AC
	public byte[] GetPublicKeyToken() { }

	// RVA: 0x1FE9894 Offset: 0x1FE9894 VA: 0x1FE9894
	private bool get_IsPublicKeyValid() { }

	// RVA: 0x1FE95D4 Offset: 0x1FE95D4 VA: 0x1FE95D4
	private byte[] InternalGetPublicKeyToken() { }

	// RVA: 0x1FE99B8 Offset: 0x1FE99B8 VA: 0x1FE99B8
	private static void get_public_token(byte* token, byte* pubkey, int len) { }

	// RVA: 0x1FE9924 Offset: 0x1FE9924 VA: 0x1FE9924
	private byte[] ComputePublicKeyToken() { }

	// RVA: 0x1FE99BC Offset: 0x1FE99BC VA: 0x1FE99BC
	public static bool ReferenceMatchesDefinition(AssemblyName reference, AssemblyName definition) { }

	// RVA: 0x1FE9A78 Offset: 0x1FE9A78 VA: 0x1FE9A78 Slot: 5
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FE9CE0 Offset: 0x1FE9CE0 VA: 0x1FE9CE0 Slot: 4
	public object Clone() { }

	// RVA: 0x1FE9DB8 Offset: 0x1FE9DB8 VA: 0x1FE9DB8 Slot: 6
	public void OnDeserialization(object sender) { }

	// RVA: 0x1FE9DC0 Offset: 0x1FE9DC0 VA: 0x1FE9DC0
	private static MonoAssemblyName* GetNativeName(IntPtr assembly_ptr) { }

	// RVA: 0x1FE8C78 Offset: 0x1FE8C78 VA: 0x1FE8C78
	internal void FillName(MonoAssemblyName* native, string codeBase, bool addVersion, bool addPublickey, bool defaultToken, bool assemblyRef) { }

	// RVA: 0x1FE9DC4 Offset: 0x1FE9DC4 VA: 0x1FE9DC4
	internal static AssemblyName Create(Assembly assembly, bool fillCodebase) { }
}

// Namespace: System.Reflection
[ComDefaultInterfaceAttribute] // RVA: 0xD8F77C Offset: 0xD8F77C VA: 0xD8F77C
[ClassInterfaceAttribute] // RVA: 0xD8F77C Offset: 0xD8F77C VA: 0xD8F77C
[ComVisibleAttribute] // RVA: 0xD8F77C Offset: 0xD8F77C VA: 0xD8F77C
[Serializable]
