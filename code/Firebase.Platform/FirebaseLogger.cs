// namespace: Firebase.Platform
// kind: class
// source: dump.cs lines 318455-318484

internal class FirebaseLogger // TypeDefIndex: 5256
{
	// Fields
	private static MainThreadProperty<bool> incompatibleStackUnwindingEnabled; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF7D18 Offset: 0xDF7D18 VA: 0xDF7D18
	private static Func<bool> <>f__mg$cache0; // 0x8

	// Properties
	internal static bool CanRedirectNativeLogs { get; }

	// Methods

	// RVA: 0x2B7F080 Offset: 0x2B7F080 VA: 0x2B7F080
	private static bool IsStackTraceLogTypeIncompatibleWithNativeLogs(StackTraceLogType logType) { }

	// RVA: 0x2B7F08C Offset: 0x2B7F08C VA: 0x2B7F08C
	private static bool CurrentStackTraceLogTypeIsIncompatibleWithNativeLogs() { }

	// RVA: 0x2B7F2A8 Offset: 0x2B7F2A8 VA: 0x2B7F2A8
	internal static bool get_CanRedirectNativeLogs() { }

	// RVA: 0x2B7CA0C Offset: 0x2B7CA0C VA: 0x2B7CA0C
	internal static void LogMessage(PlatformLogLevel logLevel, string message) { }

	// RVA: 0x2B7F3FC Offset: 0x2B7F3FC VA: 0x2B7F3FC
	private static void .cctor() { }
}

// Namespace: Firebase.Platform
[PreserveAttribute] // RVA: 0xDF7B38 Offset: 0xDF7B38 VA: 0xDF7B38
