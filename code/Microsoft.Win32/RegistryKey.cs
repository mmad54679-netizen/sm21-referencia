// namespace: Microsoft.Win32
// kind: class
// source: dump.cs lines 3179-3275

public sealed class RegistryKey : MarshalByRefObject, IDisposable // TypeDefIndex: 89
{
	// Fields
	private object handle; // 0x18
	private SafeRegistryHandle safe_handle; // 0x20
	private object hive; // 0x28
	private readonly string qname; // 0x30
	private readonly bool isRemoteRoot; // 0x38
	private readonly bool isWritable; // 0x39
	private static readonly IRegistryApi RegistryApi; // 0x0

	// Properties
	public string Name { get; }
	[MonoTODOAttribute] // RVA: 0xD9C300 Offset: 0xD9C300 VA: 0xD9C300
	[ComVisibleAttribute] // RVA: 0xD9C300 Offset: 0xD9C300 VA: 0xD9C300
	public SafeRegistryHandle Handle { get; }
	internal bool IsRoot { get; }
	internal RegistryHive Hive { get; }
	internal object InternalHandle { get; }

	// Methods

	// RVA: 0x20EA824 Offset: 0x20EA824 VA: 0x20EA824
	private static void .cctor() { }

	// RVA: 0x20EA7D8 Offset: 0x20EA7D8 VA: 0x20EA7D8
	internal void .ctor(RegistryHive hiveId) { }

	// RVA: 0x20EA960 Offset: 0x20EA960 VA: 0x20EA960
	internal void .ctor(RegistryHive hiveId, IntPtr keyHandle, bool remoteRoot) { }

	// RVA: 0x20E7880 Offset: 0x20E7880 VA: 0x20E7880
	internal void .ctor(object data, string keyName, bool writable) { }

	// RVA: 0x20EAB44 Offset: 0x20EAB44 VA: 0x20EAB44
	internal static bool IsEquals(RegistryKey a, RegistryKey b) { }

	// RVA: 0x20EABE8 Offset: 0x20EABE8 VA: 0x20EABE8 Slot: 6
	public void Dispose() { }

	// RVA: 0x20EAD5C Offset: 0x20EAD5C VA: 0x20EAD5C
	public string get_Name() { }

	// RVA: 0x20EAD64 Offset: 0x20EAD64 VA: 0x20EAD64
	public void Flush() { }

	// RVA: 0x20EAC58 Offset: 0x20EAC58 VA: 0x20EAC58
	public void Close() { }

	// RVA: 0x20EAE44 Offset: 0x20EAE44 VA: 0x20EAE44
	public SafeRegistryHandle get_Handle() { }

	// RVA: 0x20EB020 Offset: 0x20EB020 VA: 0x20EB020
	public RegistryKey OpenSubKey(string name) { }

	// RVA: 0x20EB028 Offset: 0x20EB028 VA: 0x20EB028
	public RegistryKey OpenSubKey(string name, bool writable) { }

	// RVA: 0x20EB1FC Offset: 0x20EB1FC VA: 0x20EB1FC
	public object GetValue(string name) { }

	// RVA: 0x20EB204 Offset: 0x20EB204 VA: 0x20EB204
	public object GetValue(string name, object defaultValue) { }

	// RVA: 0x20EB308 Offset: 0x20EB308 VA: 0x20EB308
	public string[] GetSubKeyNames() { }

	// RVA: 0x20EB3F0 Offset: 0x20EB3F0 VA: 0x20EB3F0 Slot: 3
	public override string ToString() { }

	// RVA: 0x20E8DEC Offset: 0x20E8DEC VA: 0x20E8DEC
	internal bool get_IsRoot() { }

	// RVA: 0x20E8DFC Offset: 0x20E8DFC VA: 0x20E8DFC
	internal RegistryHive get_Hive() { }

	// RVA: 0x20EB4D8 Offset: 0x20EB4D8 VA: 0x20EB4D8
	internal object get_InternalHandle() { }

	// RVA: 0x20EAF70 Offset: 0x20EAF70 VA: 0x20EAF70
	private void AssertKeyStillValid() { }

	// RVA: 0x20EB16C Offset: 0x20EB16C VA: 0x20EB16C
	private void AssertKeyNameLength(string name) { }

	// RVA: 0x20EB4E0 Offset: 0x20EB4E0 VA: 0x20EB4E0
	internal static string DecodeString(byte[] data) { }

	// RVA: 0x20EB590 Offset: 0x20EB590 VA: 0x20EB590
	internal static IOException CreateMarkedForDeletionException() { }

	// RVA: 0x20EAA44 Offset: 0x20EAA44 VA: 0x20EAA44
	private static string GetHiveName(RegistryHive hive) { }
}

// Namespace: Microsoft.Win32
[ComVisibleAttribute] // RVA: 0xD8D198 Offset: 0xD8D198 VA: 0xD8D198
