// namespace: Microsoft.Win32
// kind: class
// source: dump.cs lines 3435-3476

internal class UnixRegistryApi : IRegistryApi // TypeDefIndex: 95
{
	// Methods

	// RVA: 0x20EB994 Offset: 0x20EB994 VA: 0x20EB994
	private static string ToUnix(string keyname) { }

	// RVA: 0x20EB9F0 Offset: 0x20EB9F0 VA: 0x20EB9F0
	private static bool IsWellKnownKey(string parentKeyName, string keyname) { }

	// RVA: 0x20EBB1C Offset: 0x20EBB1C VA: 0x20EBB1C Slot: 4
	public RegistryKey OpenSubKey(RegistryKey rkey, string keyname, bool writable) { }

	// RVA: 0x20EBC08 Offset: 0x20EBC08 VA: 0x20EBC08 Slot: 5
	public void Flush(RegistryKey rkey) { }

	// RVA: 0x20EBC84 Offset: 0x20EBC84 VA: 0x20EBC84 Slot: 6
	public void Close(RegistryKey rkey) { }

	// RVA: 0x20EBCE8 Offset: 0x20EBCE8 VA: 0x20EBCE8 Slot: 7
	public object GetValue(RegistryKey rkey, string name, object default_value, RegistryValueOptions options) { }

	// RVA: 0x20EBDA8 Offset: 0x20EBDA8 VA: 0x20EBDA8 Slot: 8
	public string[] GetSubKeyNames(RegistryKey rkey) { }

	// RVA: 0x20EBE1C Offset: 0x20EBE1C VA: 0x20EBE1C Slot: 9
	public string ToString(RegistryKey rkey) { }

	// RVA: 0x20EBBFC Offset: 0x20EBBFC VA: 0x20EBBFC
	private RegistryKey CreateSubKey(RegistryKey rkey, string keyname, bool writable) { }

	// RVA: 0x20EBE34 Offset: 0x20EBE34 VA: 0x20EBE34
	private RegistryKey CreateSubKey(RegistryKey rkey, string keyname, bool writable, bool is_volatile) { }

	// RVA: 0x20EBF6C Offset: 0x20EBF6C VA: 0x20EBF6C Slot: 10
	public IntPtr GetHandle(RegistryKey key) { }

	// RVA: 0x20EA958 Offset: 0x20EA958 VA: 0x20EA958
	public void .ctor() { }
}

// Namespace: Microsoft.Win32
