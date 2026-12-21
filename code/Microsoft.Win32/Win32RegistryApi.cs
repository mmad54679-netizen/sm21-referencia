// namespace: Microsoft.Win32
// kind: class
// source: dump.cs lines 3477-3551

internal class Win32RegistryApi : IRegistryApi // TypeDefIndex: 96
{
	// Fields
	private readonly int NativeBytesPerCharacter; // 0x10

	// Methods

	// RVA: 0x20EC05C Offset: 0x20EC05C VA: 0x20EC05C
	private static extern int RegCloseKey(IntPtr keyHandle) { }

	// RVA: 0x20EC0DC Offset: 0x20EC0DC VA: 0x20EC0DC
	private static extern int RegFlushKey(IntPtr keyHandle) { }

	// RVA: 0x20EC15C Offset: 0x20EC15C VA: 0x20EC15C
	private static extern int RegOpenKeyEx(IntPtr keyBase, string keyName, IntPtr reserved, int access, out IntPtr keyHandle) { }

	// RVA: 0x20EC210 Offset: 0x20EC210 VA: 0x20EC210
	internal static extern int RegEnumKeyEx(IntPtr keyHandle, int dwIndex, char* lpName, ref int lpcbName, int[] lpReserved, [Out] StringBuilder lpClass, int[] lpcbClass, long[] lpftLastWriteTime) { }

	// RVA: 0x20EC32C Offset: 0x20EC32C VA: 0x20EC32C
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, IntPtr zero, ref int dataSize) { }

	// RVA: 0x20EC3F4 Offset: 0x20EC3F4 VA: 0x20EC3F4
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, [Out] byte[] data, ref int dataSize) { }

	// RVA: 0x20EC554 Offset: 0x20EC554 VA: 0x20EC554
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, ref int data, ref int dataSize) { }

	// RVA: 0x20EC61C Offset: 0x20EC61C VA: 0x20EC61C
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, ref long data, ref int dataSize) { }

	// RVA: 0x20EC6E4 Offset: 0x20EC6E4 VA: 0x20EC6E4
	internal static extern int RegQueryInfoKey(IntPtr hKey, [Out] StringBuilder lpClass, int[] lpcbClass, IntPtr lpReserved_MustBeZero, ref int lpcSubKeys, int[] lpcbMaxSubKeyLen, int[] lpcbMaxClassLen, ref int lpcValues, int[] lpcbMaxValueNameLen, int[] lpcbMaxValueLen, int[] lpcbSecurityDescriptor, int[] lpftLastWriteTime) { }

	// RVA: 0x20EC838 Offset: 0x20EC838 VA: 0x20EC838 Slot: 10
	public IntPtr GetHandle(RegistryKey key) { }

	// RVA: 0x20EC8B4 Offset: 0x20EC8B4 VA: 0x20EC8B4
	private static bool IsHandleValid(RegistryKey key) { }

	// RVA: 0x20EC8D4 Offset: 0x20EC8D4 VA: 0x20EC8D4 Slot: 7
	public object GetValue(RegistryKey rkey, string name, object defaultValue, RegistryValueOptions options) { }

	// RVA: 0x20ECD84 Offset: 0x20ECD84 VA: 0x20ECD84
	private int GetBinaryValue(RegistryKey rkey, string name, RegistryValueKind type, out byte[] data, int size) { }

	// RVA: 0x20ECE20 Offset: 0x20ECE20 VA: 0x20ECE20 Slot: 11
	public int SubKeyCount(RegistryKey rkey) { }

	// RVA: 0x20ECEAC Offset: 0x20ECEAC VA: 0x20ECEAC Slot: 4
	public RegistryKey OpenSubKey(RegistryKey rkey, string keyName, bool writable) { }

	// RVA: 0x20ED030 Offset: 0x20ED030 VA: 0x20ED030 Slot: 5
	public void Flush(RegistryKey rkey) { }

	// RVA: 0x20ED05C Offset: 0x20ED05C VA: 0x20ED05C Slot: 6
	public void Close(RegistryKey rkey) { }

	// RVA: 0x20ED0B8 Offset: 0x20ED0B8 VA: 0x20ED0B8 Slot: 8
	public string[] GetSubKeyNames(RegistryKey rkey) { }

	// RVA: 0x20ECC10 Offset: 0x20ECC10 VA: 0x20ECC10
	private void GenerateException(int errorCode) { }

	// RVA: 0x20ED26C Offset: 0x20ED26C VA: 0x20ED26C Slot: 9
	public string ToString(RegistryKey rkey) { }

	// RVA: 0x20ECFC4 Offset: 0x20ECFC4 VA: 0x20ECFC4
	internal static string CombineName(RegistryKey rkey, string localName) { }

	// RVA: 0x20EA8E0 Offset: 0x20EA8E0 VA: 0x20EA8E0
	public void .ctor() { }
}

// Namespace: Microsoft.Win32
