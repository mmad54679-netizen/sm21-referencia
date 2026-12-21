// namespace: Firebase.Platform
// kind: class
// source: dump.cs lines 318512-318566

internal static class PlatformInformation // TypeDefIndex: 5258
{
	// Fields
	private static string runtimeVersion; // 0x0
	[DebuggerBrowsableAttribute] // RVA: 0xDF7D28 Offset: 0xDF7D28 VA: 0xDF7D28
	[CompilerGeneratedAttribute] // RVA: 0xDF7D28 Offset: 0xDF7D28 VA: 0xDF7D28
	private static float <RealtimeSinceStartupSafe>k__BackingField; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xDF7D64 Offset: 0xDF7D64 VA: 0xDF7D64
	private static Func<string> <>f__am$cache0; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF7D74 Offset: 0xDF7D74 VA: 0xDF7D74
	private static Func<string> <>f__am$cache1; // 0x18

	// Properties
	internal static bool IsAndroid { get; }
	internal static bool IsIOS { get; }
	internal static string DefaultConfigLocation { get; }
	internal static float RealtimeSinceStartup { get; }
	internal static float RealtimeSinceStartupSafe { set; }
	internal static string RuntimeName { get; }
	internal static string RuntimeVersion { get; }

	// Methods

	// RVA: 0x2B7F6FC Offset: 0x2B7F6FC VA: 0x2B7F6FC
	internal static bool get_IsAndroid() { }

	// RVA: 0x2B7F71C Offset: 0x2B7F71C VA: 0x2B7F71C
	internal static bool get_IsIOS() { }

	// RVA: 0x2B7F73C Offset: 0x2B7F73C VA: 0x2B7F73C
	internal static string get_DefaultConfigLocation() { }

	// RVA: 0x2B7F65C Offset: 0x2B7F65C VA: 0x2B7F65C
	internal static float get_RealtimeSinceStartup() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7F90 Offset: 0xDF7F90 VA: 0xDF7F90
	// RVA: 0x2B7F80C Offset: 0x2B7F80C VA: 0x2B7F80C
	internal static void set_RealtimeSinceStartupSafe(float value) { }

	// RVA: 0x2B7F868 Offset: 0x2B7F868 VA: 0x2B7F868
	internal static string get_RuntimeName() { }

	// RVA: 0x2B7F8B0 Offset: 0x2B7F8B0 VA: 0x2B7F8B0
	internal static string get_RuntimeVersion() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7FA0 Offset: 0xDF7FA0 VA: 0xDF7FA0
	// RVA: 0x2B7F9A4 Offset: 0x2B7F9A4 VA: 0x2B7F9A4
	private static string <get_DefaultConfigLocation>m__0() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7FB0 Offset: 0xDF7FB0 VA: 0xDF7FB0
	// RVA: 0x2B7F9AC Offset: 0x2B7F9AC VA: 0x2B7F9AC
	private static string <get_RuntimeVersion>m__1() { }
}

// Namespace: Firebase.Platform.Default
