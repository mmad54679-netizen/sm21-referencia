// namespace: System.IO
// kind: class
// source: dump.cs lines 68747-68915

internal static class MonoIO // TypeDefIndex: 671
{
	// Fields
	public static readonly IntPtr InvalidHandle; // 0x0
	private static bool dump_handles; // 0x8

	// Properties
	public static IntPtr ConsoleOutput { get; }
	public static IntPtr ConsoleInput { get; }
	public static IntPtr ConsoleError { get; }
	public static char VolumeSeparatorChar { get; }
	public static char DirectorySeparatorChar { get; }
	public static char AltDirectorySeparatorChar { get; }
	public static char PathSeparator { get; }

	// Methods

	// RVA: 0x1F92C08 Offset: 0x1F92C08 VA: 0x1F92C08
	public static Exception GetException(MonoIOError error) { }

	// RVA: 0x1F92D0C Offset: 0x1F92D0C VA: 0x1F92D0C
	public static Exception GetException(string path, MonoIOError error) { }

	// RVA: 0x1F93468 Offset: 0x1F93468 VA: 0x1F93468
	private static bool CreateDirectory(char* path, out MonoIOError error) { }

	// RVA: 0x1F9346C Offset: 0x1F9346C VA: 0x1F9346C
	public static bool CreateDirectory(string path, out MonoIOError error) { }

	// RVA: 0x1F934F0 Offset: 0x1F934F0 VA: 0x1F934F0
	private static bool RemoveDirectory(char* path, out MonoIOError error) { }

	// RVA: 0x1F934F4 Offset: 0x1F934F4 VA: 0x1F934F4
	public static bool RemoveDirectory(string path, out MonoIOError error) { }

	// RVA: 0x1F93578 Offset: 0x1F93578 VA: 0x1F93578
	public static string GetCurrentDirectory(out MonoIOError error) { }

	// RVA: 0x1F9357C Offset: 0x1F9357C VA: 0x1F9357C
	private static bool MoveFile(char* path, char* dest, out MonoIOError error) { }

	// RVA: 0x1F93580 Offset: 0x1F93580 VA: 0x1F93580
	public static bool MoveFile(string path, string dest, out MonoIOError error) { }

	// RVA: 0x1F9361C Offset: 0x1F9361C VA: 0x1F9361C
	private static bool CopyFile(char* path, char* dest, bool overwrite, out MonoIOError error) { }

	// RVA: 0x1F93624 Offset: 0x1F93624 VA: 0x1F93624
	public static bool CopyFile(string path, string dest, bool overwrite, out MonoIOError error) { }

	// RVA: 0x1F936D0 Offset: 0x1F936D0 VA: 0x1F936D0
	private static bool DeleteFile(char* path, out MonoIOError error) { }

	// RVA: 0x1F936D4 Offset: 0x1F936D4 VA: 0x1F936D4
	public static bool DeleteFile(string path, out MonoIOError error) { }

	// RVA: 0x1F93758 Offset: 0x1F93758 VA: 0x1F93758
	private static FileAttributes GetFileAttributes(char* path, out MonoIOError error) { }

	// RVA: 0x1F9375C Offset: 0x1F9375C VA: 0x1F9375C
	public static FileAttributes GetFileAttributes(string path, out MonoIOError error) { }

	// RVA: 0x1F937E0 Offset: 0x1F937E0 VA: 0x1F937E0
	private static MonoFileType GetFileType(IntPtr handle, out MonoIOError error) { }

	// RVA: 0x1F937E4 Offset: 0x1F937E4 VA: 0x1F937E4
	public static MonoFileType GetFileType(SafeHandle safeHandle, out MonoIOError error) { }

	// RVA: 0x1F938DC Offset: 0x1F938DC VA: 0x1F938DC
	private static IntPtr FindFirstFile(char* pathWithPattern, out string fileName, out int fileAttr, out int error) { }

	// RVA: 0x1F938E0 Offset: 0x1F938E0 VA: 0x1F938E0
	public static IntPtr FindFirstFile(string pathWithPattern, out string fileName, out int fileAttr, out int error) { }

	// RVA: 0x1F9397C Offset: 0x1F9397C VA: 0x1F9397C
	public static bool FindNextFile(IntPtr hnd, out string fileName, out int fileAttr, out int error) { }

	// RVA: 0x1F93980 Offset: 0x1F93980 VA: 0x1F93980
	public static bool FindCloseFile(IntPtr hnd) { }

	// RVA: 0x1F93984 Offset: 0x1F93984 VA: 0x1F93984
	public static bool Exists(string path, out MonoIOError error) { }

	// RVA: 0x1F93A04 Offset: 0x1F93A04 VA: 0x1F93A04
	public static bool ExistsFile(string path, out MonoIOError error) { }

	// RVA: 0x1F93A94 Offset: 0x1F93A94 VA: 0x1F93A94
	public static bool ExistsDirectory(string path, out MonoIOError error) { }

	// RVA: 0x1F93B34 Offset: 0x1F93B34 VA: 0x1F93B34
	public static bool ExistsSymlink(string path, out MonoIOError error) { }

	// RVA: 0x1F93BC0 Offset: 0x1F93BC0 VA: 0x1F93BC0
	private static bool GetFileStat(char* path, out MonoIOStat stat, out MonoIOError error) { }

	// RVA: 0x1F93BC4 Offset: 0x1F93BC4 VA: 0x1F93BC4
	public static bool GetFileStat(string path, out MonoIOStat stat, out MonoIOError error) { }

	// RVA: 0x1F93C50 Offset: 0x1F93C50 VA: 0x1F93C50
	private static IntPtr Open(char* filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	// RVA: 0x1F93C54 Offset: 0x1F93C54 VA: 0x1F93C54
	public static IntPtr Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	// RVA: 0x1F93D08 Offset: 0x1F93D08 VA: 0x1F93D08
	public static bool Close(IntPtr handle, out MonoIOError error) { }

	// RVA: 0x1F93D0C Offset: 0x1F93D0C VA: 0x1F93D0C
	private static int Read(IntPtr handle, byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	// RVA: 0x1F93D10 Offset: 0x1F93D10 VA: 0x1F93D10
	public static int Read(SafeHandle safeHandle, byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	// RVA: 0x1F93E30 Offset: 0x1F93E30 VA: 0x1F93E30
	private static int Write(IntPtr handle, [In] byte[] src, int src_offset, int count, out MonoIOError error) { }

	// RVA: 0x1F93E34 Offset: 0x1F93E34 VA: 0x1F93E34
	public static int Write(SafeHandle safeHandle, byte[] src, int src_offset, int count, out MonoIOError error) { }

	// RVA: 0x1F93F54 Offset: 0x1F93F54 VA: 0x1F93F54
	private static long Seek(IntPtr handle, long offset, SeekOrigin origin, out MonoIOError error) { }

	// RVA: 0x1F93F58 Offset: 0x1F93F58 VA: 0x1F93F58
	public static long Seek(SafeHandle safeHandle, long offset, SeekOrigin origin, out MonoIOError error) { }

	// RVA: 0x1F94068 Offset: 0x1F94068 VA: 0x1F94068
	private static long GetLength(IntPtr handle, out MonoIOError error) { }

	// RVA: 0x1F9406C Offset: 0x1F9406C VA: 0x1F9406C
	public static long GetLength(SafeHandle safeHandle, out MonoIOError error) { }

	// RVA: 0x1F94164 Offset: 0x1F94164 VA: 0x1F94164
	private static bool SetLength(IntPtr handle, long length, out MonoIOError error) { }

	// RVA: 0x1F94168 Offset: 0x1F94168 VA: 0x1F94168
	public static bool SetLength(SafeHandle safeHandle, long length, out MonoIOError error) { }

	// RVA: 0x1F94270 Offset: 0x1F94270 VA: 0x1F94270
	public static IntPtr get_ConsoleOutput() { }

	// RVA: 0x1F94274 Offset: 0x1F94274 VA: 0x1F94274
	public static IntPtr get_ConsoleInput() { }

	// RVA: 0x1F94278 Offset: 0x1F94278 VA: 0x1F94278
	public static IntPtr get_ConsoleError() { }

	// RVA: 0x1F9427C Offset: 0x1F9427C VA: 0x1F9427C
	public static char get_VolumeSeparatorChar() { }

	// RVA: 0x1F94280 Offset: 0x1F94280 VA: 0x1F94280
	public static char get_DirectorySeparatorChar() { }

	// RVA: 0x1F94284 Offset: 0x1F94284 VA: 0x1F94284
	public static char get_AltDirectorySeparatorChar() { }

	// RVA: 0x1F94288 Offset: 0x1F94288 VA: 0x1F94288
	public static char get_PathSeparator() { }

	// RVA: 0x1F9341C Offset: 0x1F9341C VA: 0x1F9341C
	private static void DumpHandles() { }

	// RVA: 0x1F9428C Offset: 0x1F9428C VA: 0x1F9428C
	public static bool RemapPath(string path, out string newPath) { }

	// RVA: 0x1F94290 Offset: 0x1F94290 VA: 0x1F94290
	private static void .cctor() { }
}

// Namespace: System.IO
