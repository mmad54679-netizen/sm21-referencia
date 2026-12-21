// namespace: System
// kind: class
// source: dump.cs lines 54409-54548

public static class Environment // TypeDefIndex: 340
{
	// Fields
	private const int mono_corlib_version = 1051100001;
	private static string nl; // 0x0
	private static OperatingSystem os; // 0x8

	// Properties
	public static int CurrentManagedThreadId { get; }
	public static bool HasShutdownStarted { get; }
	public static string MachineName { get; }
	public static string NewLine { get; }
	internal static PlatformID Platform { get; }
	public static OperatingSystem OSVersion { get; }
	public static string StackTrace { get; }
	public static int TickCount { get; }
	public static string UserDomainName { get; }
	public static string UserName { get; }
	public static bool Is64BitProcess { get; }
	public static int ProcessorCount { get; }
	internal static bool IsRunningOnWindows { get; }
	internal static bool IsUnix { get; }

	// Methods

	// RVA: 0x211848C Offset: 0x211848C VA: 0x211848C
	internal static string GetResourceString(string key) { }

	// RVA: 0x211FDE0 Offset: 0x211FDE0 VA: 0x211FDE0
	internal static string GetResourceString(string key, object[] values) { }

	// RVA: 0x21251E8 Offset: 0x21251E8 VA: 0x21251E8
	internal static string GetResourceStringEncodingName(int codePage) { }

	// RVA: 0x2125328 Offset: 0x2125328 VA: 0x2125328
	public static int get_CurrentManagedThreadId() { }

	// RVA: 0x212534C Offset: 0x212534C VA: 0x212534C
	public static bool get_HasShutdownStarted() { }

	// RVA: 0x2125350 Offset: 0x2125350 VA: 0x2125350
	public static string get_MachineName() { }

	// RVA: 0x2125354 Offset: 0x2125354 VA: 0x2125354
	private static string GetNewLine() { }

	// RVA: 0x211EA9C Offset: 0x211EA9C VA: 0x211EA9C
	public static string get_NewLine() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9876C Offset: 0xD9876C VA: 0xD9876C
	// RVA: 0x2125358 Offset: 0x2125358 VA: 0x2125358
	internal static PlatformID get_Platform() { }

	// RVA: 0x212535C Offset: 0x212535C VA: 0x212535C
	internal static string GetOSVersionString() { }

	// RVA: 0x2125360 Offset: 0x2125360 VA: 0x2125360
	public static OperatingSystem get_OSVersion() { }

	// RVA: 0x2125414 Offset: 0x2125414 VA: 0x2125414
	internal static Version CreateVersionFromString(string info) { }

	// RVA: 0x2125628 Offset: 0x2125628 VA: 0x2125628
	public static string get_StackTrace() { }

	// RVA: 0x2125698 Offset: 0x2125698 VA: 0x2125698
	public static int get_TickCount() { }

	// RVA: 0x212569C Offset: 0x212569C VA: 0x212569C
	public static string get_UserDomainName() { }

	// RVA: 0x21256A0 Offset: 0x21256A0 VA: 0x21256A0
	public static string get_UserName() { }

	// RVA: 0x21256A4 Offset: 0x21256A4 VA: 0x21256A4
	public static void Exit(int exitCode) { }

	// RVA: 0x21256A8 Offset: 0x21256A8 VA: 0x21256A8
	public static string ExpandEnvironmentVariables(string name) { }

	// RVA: 0x2125A84 Offset: 0x2125A84 VA: 0x2125A84
	internal static string internalGetEnvironmentVariable_native(IntPtr variable) { }

	// RVA: 0x2125A88 Offset: 0x2125A88 VA: 0x2125A88
	internal static string internalGetEnvironmentVariable(string variable) { }

	// RVA: 0x212595C Offset: 0x212595C VA: 0x212595C
	public static string GetEnvironmentVariable(string variable) { }

	// RVA: 0x212597C Offset: 0x212597C VA: 0x212597C
	private static Hashtable GetEnvironmentVariablesNoCase() { }

	// RVA: 0x2125B28 Offset: 0x2125B28 VA: 0x2125B28
	public static string GetFolderPath(Environment.SpecialFolder folder) { }

	// RVA: 0x2125B74 Offset: 0x2125B74 VA: 0x2125B74
	private static string GetWindowsFolderPath(int folder) { }

	// RVA: 0x2125B30 Offset: 0x2125B30 VA: 0x2125B30
	public static string GetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option) { }

	// RVA: 0x2125F84 Offset: 0x2125F84 VA: 0x2125F84
	private static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback) { }

	// RVA: 0x2125B78 Offset: 0x2125B78 VA: 0x2125B78
	internal static string UnixGetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option) { }

	// RVA: 0x21263CC Offset: 0x21263CC VA: 0x21263CC
	public static void FailFast(string message, Exception exception) { }

	// RVA: 0x212646C Offset: 0x212646C VA: 0x212646C
	public static bool get_Is64BitProcess() { }

	// RVA: 0x212648C Offset: 0x212648C VA: 0x212648C
	public static int get_ProcessorCount() { }

	// RVA: 0x2125960 Offset: 0x2125960 VA: 0x2125960
	internal static bool get_IsRunningOnWindows() { }

	// RVA: 0x2125B24 Offset: 0x2125B24 VA: 0x2125B24
	private static string[] GetEnvironmentVariableNames() { }

	// RVA: 0x2126490 Offset: 0x2126490 VA: 0x2126490
	internal static string GetMachineConfigPath() { }

	// RVA: 0x21263C8 Offset: 0x21263C8 VA: 0x21263C8
	internal static string internalGetHome() { }

	// RVA: 0x2126494 Offset: 0x2126494 VA: 0x2126494
	internal static int GetPageSize() { }

	// RVA: 0x2126498 Offset: 0x2126498 VA: 0x2126498
	internal static bool get_IsUnix() { }

	// RVA: 0x21264D4 Offset: 0x21264D4 VA: 0x21264D4
	internal static string GetStackTrace(Exception e, bool needFileInfo) { }
}

// Namespace: 
[ComVisibleAttribute] // RVA: 0xD8E6E0 Offset: 0xD8E6E0 VA: 0xD8E6E0
