// namespace: System.IO
// kind: class
// source: dump.cs lines 66105-66170

public static class Directory // TypeDefIndex: 615
{
	// Methods

	// RVA: 0x1E1FFE0 Offset: 0x1E1FFE0 VA: 0x1E1FFE0
	public static string[] GetFiles(string path) { }

	// RVA: 0x1E200A0 Offset: 0x1E200A0 VA: 0x1E200A0
	public static string[] GetFiles(string path, string searchPattern) { }

	// RVA: 0x1E20084 Offset: 0x1E20084 VA: 0x1E20084
	private static string[] InternalGetFiles(string path, string searchPattern, SearchOption searchOption) { }

	// RVA: 0x1E20244 Offset: 0x1E20244 VA: 0x1E20244
	public static string[] GetDirectories(string path) { }

	// RVA: 0x1E20304 Offset: 0x1E20304 VA: 0x1E20304
	public static string[] GetDirectories(string path, string searchPattern) { }

	// RVA: 0x1E202E8 Offset: 0x1E202E8 VA: 0x1E202E8
	private static string[] InternalGetDirectories(string path, string searchPattern, SearchOption searchOption) { }

	// RVA: 0x1E20168 Offset: 0x1E20168 VA: 0x1E20168
	internal static string[] InternalGetFileDirectoryNames(string path, string userPathOriginal, string searchPattern, bool includeFiles, bool includeDirs, SearchOption searchOption, bool checkHost) { }

	// RVA: 0x1E203CC Offset: 0x1E203CC VA: 0x1E203CC
	public static IEnumerable<string> EnumerateFileSystemEntries(string path) { }

	// RVA: 0x1E20474 Offset: 0x1E20474 VA: 0x1E20474
	private static IEnumerable<string> InternalEnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption) { }

	// RVA: 0x1E20494 Offset: 0x1E20494 VA: 0x1E20494
	private static IEnumerable<string> EnumerateFileSystemNames(string path, string searchPattern, SearchOption searchOption, bool includeFiles, bool includeDirs) { }

	// RVA: 0x1E204B4 Offset: 0x1E204B4 VA: 0x1E204B4
	public static DirectoryInfo CreateDirectory(string path) { }

	// RVA: 0x1E207A8 Offset: 0x1E207A8 VA: 0x1E207A8
	private static DirectoryInfo CreateDirectoriesInternal(string path) { }

	// RVA: 0x1E20A60 Offset: 0x1E20A60 VA: 0x1E20A60
	public static void Delete(string path) { }

	// RVA: 0x1E20CAC Offset: 0x1E20CAC VA: 0x1E20CAC
	private static void RecursiveDelete(string path) { }

	// RVA: 0x1E21074 Offset: 0x1E21074 VA: 0x1E21074
	public static void Delete(string path, bool recursive) { }

	// RVA: 0x1E2110C Offset: 0x1E2110C VA: 0x1E2110C
	public static bool Exists(string path) { }

	// RVA: 0x1E21244 Offset: 0x1E21244 VA: 0x1E21244
	public static string GetCurrentDirectory() { }

	// RVA: 0x1E2125C Offset: 0x1E2125C VA: 0x1E2125C
	internal static string InsecureGetCurrentDirectory() { }

	// RVA: 0x1E21308 Offset: 0x1E21308 VA: 0x1E21308
	public static void Move(string sourceDirName, string destDirName) { }

	// RVA: 0x1E21660 Offset: 0x1E21660 VA: 0x1E21660
	internal static string GetDemandDir(string fullPath, bool thisDirOnly) { }
}

// Namespace: 
