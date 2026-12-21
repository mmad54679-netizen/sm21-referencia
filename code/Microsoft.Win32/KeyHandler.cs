// namespace: Microsoft.Win32
// kind: class
// source: dump.cs lines 3334-3434

internal class KeyHandler // TypeDefIndex: 94
{
	// Fields
	private static Hashtable key_to_handler; // 0x0
	private static Hashtable dir_to_handler; // 0x8
	public string Dir; // 0x10
	private string ActualDir; // 0x18
	public bool IsVolatile; // 0x20
	private Hashtable values; // 0x28
	private string file; // 0x30
	private bool dirty; // 0x38
	private static string user_store; // 0x10
	private static string machine_store; // 0x18

	// Properties
	public bool IsMarkedForDeletion { get; }
	private static string UserStore { get; }
	private static string MachineStore { get; }

	// Methods

	// RVA: 0x20E62C4 Offset: 0x20E62C4 VA: 0x20E62C4
	private static void .cctor() { }

	// RVA: 0x20E65E0 Offset: 0x20E65E0 VA: 0x20E65E0
	private void .ctor(RegistryKey rkey, string basedir) { }

	// RVA: 0x20E65E8 Offset: 0x20E65E8 VA: 0x20E65E8
	private void .ctor(RegistryKey rkey, string basedir, bool is_volatile) { }

	// RVA: 0x20E6878 Offset: 0x20E6878 VA: 0x20E6878
	public void Load() { }

	// RVA: 0x20E6EB0 Offset: 0x20E6EB0 VA: 0x20E6EB0
	private void LoadKey(SecurityElement se) { }

	// RVA: 0x20E7528 Offset: 0x20E7528 VA: 0x20E7528
	public RegistryKey Ensure(RegistryKey rkey, string extra, bool writable, bool is_volatile) { }

	// RVA: 0x20E78C8 Offset: 0x20E78C8 VA: 0x20E78C8
	public RegistryKey Probe(RegistryKey rkey, string extra, bool writable) { }

	// RVA: 0x20E77E0 Offset: 0x20E77E0 VA: 0x20E77E0
	private static string CombineName(RegistryKey rkey, string extra) { }

	// RVA: 0x20E7E60 Offset: 0x20E7E60 VA: 0x20E7E60
	private static long GetSystemBootTime() { }

	// RVA: 0x20E814C Offset: 0x20E814C VA: 0x20E814C
	private static long GetRegisteredBootTime(string path) { }

	// RVA: 0x20E83EC Offset: 0x20E83EC VA: 0x20E83EC
	private static void SaveRegisteredBootTime(string path, long btime) { }

	// RVA: 0x20E63C0 Offset: 0x20E63C0 VA: 0x20E63C0
	private static void CleanVolatileKeys() { }

	// RVA: 0x20E7C4C Offset: 0x20E7C4C VA: 0x20E7C4C
	public static bool VolatileKeyExists(string dir) { }

	// RVA: 0x20E67B8 Offset: 0x20E67B8 VA: 0x20E67B8
	public static string GetVolatileDir(string dir) { }

	// RVA: 0x20E89A0 Offset: 0x20E89A0 VA: 0x20E89A0
	public static KeyHandler Lookup(RegistryKey rkey, bool createNonExisting) { }

	// RVA: 0x20E8860 Offset: 0x20E8860 VA: 0x20E8860
	private static string GetRootFromDir(string dir) { }

	// RVA: 0x20E8EA0 Offset: 0x20E8EA0 VA: 0x20E8EA0
	public static void Drop(RegistryKey rkey) { }

	// RVA: 0x20E932C Offset: 0x20E932C VA: 0x20E932C
	public object GetValue(string name, RegistryValueOptions options) { }

	// RVA: 0x20E9534 Offset: 0x20E9534 VA: 0x20E9534
	public string[] GetSubKeyNames() { }

	// RVA: 0x20E9960 Offset: 0x20E9960 VA: 0x20E9960
	public void Flush() { }

	// RVA: 0x20EA440 Offset: 0x20EA440 VA: 0x20EA440
	public bool ValueExists(string name) { }

	// RVA: 0x20E94A4 Offset: 0x20E94A4 VA: 0x20E94A4
	public bool get_IsMarkedForDeletion() { }

	// RVA: 0x20EA538 Offset: 0x20EA538 VA: 0x20EA538 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x20E9A5C Offset: 0x20E9A5C VA: 0x20E9A5C
	private void Save() { }

	// RVA: 0x20E85B8 Offset: 0x20E85B8 VA: 0x20E85B8
	private static string get_UserStore() { }

	// RVA: 0x20E86C4 Offset: 0x20E86C4 VA: 0x20E86C4
	private static string get_MachineStore() { }
}

// Namespace: Microsoft.Win32
