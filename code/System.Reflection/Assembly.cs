// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63133-63288

public class Assembly : ICustomAttributeProvider, ISerializable, _Assembly // TypeDefIndex: 552
{
	// Fields
	internal IntPtr _mono_assembly; // 0x10
	private Assembly.ResolveEventHolder resolve_event_holder; // 0x18
	private object _evidence; // 0x20
	private object _minimum; // 0x28
	private object _optional; // 0x30
	private object _refuse; // 0x38
	private object _granted; // 0x40
	private object _denied; // 0x48
	private bool fromByteArray; // 0x50
	private string assemblyName; // 0x58

	// Properties
	public virtual string CodeBase { get; }
	public virtual string FullName { get; }
	public virtual string Location { get; }
	[MonoTODOAttribute] // RVA: 0xD9C424 Offset: 0xD9C424 VA: 0xD9C424
	public bool IsFullyTrusted { get; }

	// Methods

	// RVA: 0x1FE7C10 Offset: 0x1FE7C10 VA: 0x1FE7C10
	protected void .ctor() { }

	// RVA: 0x1FE7C68 Offset: 0x1FE7C68 VA: 0x1FE7C68
	private string get_code_base(bool escaped) { }

	// RVA: 0x1FE7C70 Offset: 0x1FE7C70 VA: 0x1FE7C70
	private string get_fullname() { }

	// RVA: 0x1FE7C74 Offset: 0x1FE7C74 VA: 0x1FE7C74
	private string get_location() { }

	// RVA: 0x1FE7C78 Offset: 0x1FE7C78 VA: 0x1FE7C78
	internal static string GetAotId() { }

	// RVA: 0x1FE7C7C Offset: 0x1FE7C7C VA: 0x1FE7C7C
	private string GetCodeBase(bool escaped) { }

	// RVA: 0x1FE7C84 Offset: 0x1FE7C84 VA: 0x1FE7C84 Slot: 8
	public virtual string get_CodeBase() { }

	// RVA: 0x1FE7C8C Offset: 0x1FE7C8C VA: 0x1FE7C8C Slot: 9
	public virtual string get_FullName() { }

	// RVA: 0x1FE7C98 Offset: 0x1FE7C98 VA: 0x1FE7C98 Slot: 10
	public virtual string get_Location() { }

	// RVA: 0x1FE7D00 Offset: 0x1FE7D00 VA: 0x1FE7D00 Slot: 11
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FE7D5C Offset: 0x1FE7D5C VA: 0x1FE7D5C Slot: 12
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x1FE7DD8 Offset: 0x1FE7DD8 VA: 0x1FE7DD8 Slot: 13
	public virtual object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x1FE7E4C Offset: 0x1FE7E4C VA: 0x1FE7E4C Slot: 14
	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x1FE7EC8 Offset: 0x1FE7EC8 VA: 0x1FE7EC8
	internal IntPtr GetManifestResourceInternal(string name, out int size, out Module module) { }

	// RVA: 0x1FE7ECC Offset: 0x1FE7ECC VA: 0x1FE7ECC Slot: 15
	public virtual Stream GetManifestResourceStream(string name) { }

	// RVA: 0x1FE8234 Offset: 0x1FE8234 VA: 0x1FE8234 Slot: 16
	internal virtual Type[] GetTypes(bool exportedOnly) { }

	// RVA: 0x1FE823C Offset: 0x1FE823C VA: 0x1FE823C Slot: 17
	public virtual Type[] GetTypes() { }

	// RVA: 0x1FE8250 Offset: 0x1FE8250 VA: 0x1FE8250 Slot: 18
	public virtual Type GetType(string name, bool throwOnError) { }

	// RVA: 0x1FE8268 Offset: 0x1FE8268 VA: 0x1FE8268 Slot: 19
	public virtual Type GetType(string name) { }

	// RVA: 0x1FE8280 Offset: 0x1FE8280 VA: 0x1FE8280
	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x1FE828C Offset: 0x1FE828C VA: 0x1FE828C Slot: 20
	public virtual AssemblyName GetName(bool copiedName) { }

	// RVA: 0x1FE82E8 Offset: 0x1FE82E8 VA: 0x1FE82E8 Slot: 21
	public virtual AssemblyName GetName() { }

	// RVA: 0x1FE82FC Offset: 0x1FE82FC VA: 0x1FE82FC Slot: 3
	public override string ToString() { }

	// RVA: 0x1FE832C Offset: 0x1FE832C VA: 0x1FE832C
	public static Assembly GetAssembly(Type type) { }

	// RVA: 0x1FE83F4 Offset: 0x1FE83F4 VA: 0x1FE83F4
	public static Assembly Load(string assemblyString) { }

	[ObsoleteAttribute] // RVA: 0xD99404 Offset: 0xD99404 VA: 0xD99404
	// RVA: 0x1FE8428 Offset: 0x1FE8428 VA: 0x1FE8428
	public static Assembly LoadWithPartialName(string partialName) { }

	// RVA: 0x1FE843C Offset: 0x1FE843C VA: 0x1FE843C
	private static Assembly load_with_partial_name(string name, Evidence e) { }

	[ObsoleteAttribute] // RVA: 0xD9943C Offset: 0xD9943C VA: 0xD9943C
	// RVA: 0x1FE8434 Offset: 0x1FE8434 VA: 0x1FE8434
	public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence) { }

	// RVA: 0x1FE8440 Offset: 0x1FE8440 VA: 0x1FE8440
	internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior) { }

	// RVA: 0x1FE84E8 Offset: 0x1FE84E8 VA: 0x1FE84E8 Slot: 22
	internal virtual Module[] GetModulesInternal() { }

	// RVA: 0x1FE84EC Offset: 0x1FE84EC VA: 0x1FE84EC
	public static Assembly GetExecutingAssembly() { }

	// RVA: 0x1FE8534 Offset: 0x1FE8534 VA: 0x1FE8534
	public static Assembly GetCallingAssembly() { }

	// RVA: 0x1FE8538 Offset: 0x1FE8538 VA: 0x1FE8538
	private bool GetManifestResourceInfoInternal(string name, ManifestResourceInfo info) { }

	// RVA: 0x1FE853C Offset: 0x1FE853C VA: 0x1FE853C Slot: 23
	public virtual ManifestResourceInfo GetManifestResourceInfo(string resourceName) { }

	// RVA: 0x1FE863C Offset: 0x1FE863C VA: 0x1FE863C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1FE8640 Offset: 0x1FE8640 VA: 0x1FE8640 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x1FE86FC Offset: 0x1FE86FC VA: 0x1FE86FC
	private static Exception CreateNIE() { }

	// RVA: 0x1FE8778 Offset: 0x1FE8778 VA: 0x1FE8778
	public bool get_IsFullyTrusted() { }

	// RVA: 0x1FE8780 Offset: 0x1FE8780 VA: 0x1FE8780 Slot: 24
	public virtual Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x1FE87C4 Offset: 0x1FE87C4 VA: 0x1FE87C4 Slot: 25
	public virtual Module GetModule(string name) { }

	// RVA: 0x1FE8808 Offset: 0x1FE8808 VA: 0x1FE8808 Slot: 26
	public virtual Module[] GetModules(bool getResourceModules) { }

	// RVA: 0x1FD91B4 Offset: 0x1FD91B4 VA: 0x1FD91B4
	public static bool op_Equality(Assembly left, Assembly right) { }

	// RVA: 0x1FD9204 Offset: 0x1FD9204 VA: 0x1FD9204
	public static bool op_Inequality(Assembly left, Assembly right) { }
}

// Namespace: 
