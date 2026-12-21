// namespace: System.IO
// kind: class
// source: dump.cs lines 68961-69078

public static class Path // TypeDefIndex: 674
{
	// Fields
	[ObsoleteAttribute] // RVA: 0xD96104 Offset: 0xD96104 VA: 0xD96104
	public static readonly char[] InvalidPathChars; // 0x0
	public static readonly char AltDirectorySeparatorChar; // 0x8
	public static readonly char DirectorySeparatorChar; // 0xA
	public static readonly char PathSeparator; // 0xC
	internal static readonly string DirectorySeparatorStr; // 0x10
	public static readonly char VolumeSeparatorChar; // 0x18
	internal static readonly char[] PathSeparatorChars; // 0x20
	private static readonly bool dirEqualsVolume; // 0x28
	internal static readonly char[] trimEndCharsWindows; // 0x30
	internal static readonly char[] trimEndCharsUnix; // 0x38

	// Properties
	internal static string DirectorySeparatorCharAsString { get; }
	internal static char[] TrimEndChars { get; }

	// Methods

	// RVA: 0x1F94310 Offset: 0x1F94310 VA: 0x1F94310
	public static string ChangeExtension(string path, string extension) { }

	// RVA: 0x1F945B0 Offset: 0x1F945B0 VA: 0x1F945B0
	public static string Combine(string path1, string path2) { }

	// RVA: 0x1F94A18 Offset: 0x1F94A18 VA: 0x1F94A18
	internal static string CleanPath(string s) { }

	// RVA: 0x1F94F04 Offset: 0x1F94F04 VA: 0x1F94F04
	public static string GetDirectoryName(string path) { }

	// RVA: 0x1F95724 Offset: 0x1F95724 VA: 0x1F95724
	public static string GetExtension(string path) { }

	// RVA: 0x1F9584C Offset: 0x1F9584C VA: 0x1F9584C
	public static string GetFileName(string path) { }

	// RVA: 0x1F95964 Offset: 0x1F95964 VA: 0x1F95964
	public static string GetFileNameWithoutExtension(string path) { }

	// RVA: 0x1F959D0 Offset: 0x1F959D0 VA: 0x1F959D0
	public static string GetFullPath(string path) { }

	// RVA: 0x1F90478 Offset: 0x1F90478 VA: 0x1F90478
	internal static string GetFullPathInternal(string path) { }

	// RVA: 0x1F96180 Offset: 0x1F96180 VA: 0x1F96180
	private static extern int GetFullPathName(string path, int numBufferChars, StringBuilder buffer, ref IntPtr lpFilePartOrNull) { }

	// RVA: 0x1F96260 Offset: 0x1F96260 VA: 0x1F96260
	internal static string GetFullPathName(string path) { }

	// RVA: 0x1F96414 Offset: 0x1F96414 VA: 0x1F96414
	internal static string WindowsDriveAdjustment(string path) { }

	// RVA: 0x1F95A48 Offset: 0x1F95A48 VA: 0x1F95A48
	internal static string InsecureGetFullPath(string path) { }

	// RVA: 0x1F966FC Offset: 0x1F966FC VA: 0x1F966FC
	internal static bool IsDirectorySeparator(char c) { }

	// RVA: 0x1F9529C Offset: 0x1F9529C VA: 0x1F9529C
	public static string GetPathRoot(string path) { }

	// RVA: 0x1F94844 Offset: 0x1F94844 VA: 0x1F94844
	public static bool IsPathRooted(string path) { }

	// RVA: 0x1F96F44 Offset: 0x1F96F44 VA: 0x1F96F44
	public static char[] GetInvalidPathChars() { }

	// RVA: 0x1F94504 Offset: 0x1F94504 VA: 0x1F94504
	private static int findExtension(string path) { }

	// RVA: 0x1F96FD4 Offset: 0x1F96FD4 VA: 0x1F96FD4
	private static void .cctor() { }

	// RVA: 0x1F9718C Offset: 0x1F9718C VA: 0x1F9718C
	private static string GetServerAndShare(string path) { }

	// RVA: 0x1F97308 Offset: 0x1F97308 VA: 0x1F97308
	private static bool SameRoot(string root, string path) { }

	// RVA: 0x1F967A0 Offset: 0x1F967A0 VA: 0x1F967A0
	private static string CanonicalizePath(string path) { }

	// RVA: 0x1F97624 Offset: 0x1F97624 VA: 0x1F97624
	public static string Combine(string[] paths) { }

	// RVA: 0x1F97930 Offset: 0x1F97930 VA: 0x1F97930
	public static string Combine(string path1, string path2, string path3) { }

	// RVA: 0x1F97AC4 Offset: 0x1F97AC4 VA: 0x1F97AC4
	internal static void Validate(string path) { }

	// RVA: 0x1F97B34 Offset: 0x1F97B34 VA: 0x1F97B34
	internal static void Validate(string path, string parameterName) { }

	// RVA: 0x1F97C8C Offset: 0x1F97C8C VA: 0x1F97C8C
	internal static string get_DirectorySeparatorCharAsString() { }

	// RVA: 0x1F97CF4 Offset: 0x1F97CF4 VA: 0x1F97CF4
	internal static char[] get_TrimEndChars() { }

	// RVA: 0x1F97D94 Offset: 0x1F97D94 VA: 0x1F97D94
	internal static void CheckSearchPattern(string searchPattern) { }

	// RVA: 0x1F97F20 Offset: 0x1F97F20 VA: 0x1F97F20
	internal static void CheckInvalidPathChars(string path, bool checkAdditional = False) { }

	// RVA: 0x1F98088 Offset: 0x1F98088 VA: 0x1F98088
	internal static string InternalCombine(string path1, string path2) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD9009C Offset: 0xD9009C VA: 0xD9009C
[Serializable]
