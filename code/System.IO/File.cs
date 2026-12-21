// namespace: System.IO
// kind: class
// source: dump.cs lines 68317-68397

public static class File // TypeDefIndex: 660
{
	// Fields
	private static Nullable<DateTime> defaultLocalFileTime; // 0x0

	// Properties
	private static DateTime DefaultLocalFileTime { get; }

	// Methods

	// RVA: 0x1E22D24 Offset: 0x1E22D24 VA: 0x1E22D24
	public static void AppendAllText(string path, string contents) { }

	// RVA: 0x1E22E50 Offset: 0x1E22E50 VA: 0x1E22E50
	public static void Copy(string sourceFileName, string destFileName) { }

	// RVA: 0x1E22E58 Offset: 0x1E22E58 VA: 0x1E22E58
	public static void Copy(string sourceFileName, string destFileName, bool overwrite) { }

	// RVA: 0x1E235C0 Offset: 0x1E235C0 VA: 0x1E235C0
	public static FileStream Create(string path) { }

	// RVA: 0x1E235C8 Offset: 0x1E235C8 VA: 0x1E235C8
	public static FileStream Create(string path, int bufferSize) { }

	// RVA: 0x1E23678 Offset: 0x1E23678 VA: 0x1E23678
	public static StreamWriter CreateText(string path) { }

	// RVA: 0x1E20E14 Offset: 0x1E20E14 VA: 0x1E20E14
	public static void Delete(string path) { }

	// RVA: 0x1E206B8 Offset: 0x1E206B8 VA: 0x1E206B8
	public static bool Exists(string path) { }

	// RVA: 0x1E234CC Offset: 0x1E234CC VA: 0x1E234CC
	public static FileAttributes GetAttributes(string path) { }

	// RVA: 0x1E236E0 Offset: 0x1E236E0 VA: 0x1E236E0
	public static DateTime GetLastWriteTime(string path) { }

	// RVA: 0x1E238F8 Offset: 0x1E238F8 VA: 0x1E238F8
	public static void Move(string sourceFileName, string destFileName) { }

	// RVA: 0x1E23D18 Offset: 0x1E23D18 VA: 0x1E23D18
	public static FileStream Open(string path, FileMode mode) { }

	// RVA: 0x1E23DD8 Offset: 0x1E23DD8 VA: 0x1E23DD8
	public static FileStream OpenRead(string path) { }

	// RVA: 0x1E23E58 Offset: 0x1E23E58 VA: 0x1E23E58
	public static StreamReader OpenText(string path) { }

	// RVA: 0x1E23EBC Offset: 0x1E23EBC VA: 0x1E23EBC
	public static FileStream OpenWrite(string path) { }

	// RVA: 0x1E23F3C Offset: 0x1E23F3C VA: 0x1E23F3C
	public static byte[] ReadAllBytes(string path) { }

	// RVA: 0x1E24148 Offset: 0x1E24148 VA: 0x1E24148
	public static string ReadAllText(string path) { }

	// RVA: 0x1E24274 Offset: 0x1E24274 VA: 0x1E24274
	public static void WriteAllBytes(string path, byte[] bytes) { }

	// RVA: 0x1E2439C Offset: 0x1E2439C VA: 0x1E2439C
	public static void WriteAllText(string path, string contents) { }

	// RVA: 0x1E2441C Offset: 0x1E2441C VA: 0x1E2441C
	public static void WriteAllText(string path, string contents, Encoding encoding) { }

	// RVA: 0x1E23824 Offset: 0x1E23824 VA: 0x1E23824
	private static DateTime get_DefaultLocalFileTime() { }

	// RVA: 0x1E24550 Offset: 0x1E24550 VA: 0x1E24550
	internal static int FillAttributeInfo(string path, ref MonoIOStat data, bool tryagain, bool returnErrorOnNotFound) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FF70 Offset: 0xD8FF70 VA: 0xD8FF70
[FlagsAttribute] // RVA: 0xD8FF70 Offset: 0xD8FF70 VA: 0xD8FF70
[Serializable]
