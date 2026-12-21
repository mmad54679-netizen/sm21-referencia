// namespace: Firebase.Crashlytics
// kind: class
// source: dump.cs lines 364795-364816

internal class StackTraceParser // TypeDefIndex: 6412
{
	// Fields
	private static readonly string FrameArgsRegex; // 0x0
	private static readonly string FrameRegexWithoutFileInfo; // 0x8
	private static readonly string FrameRegexWithFileInfo; // 0x10
	private static readonly string MonoFilenameUnknownString; // 0x18
	private static readonly string[] StringDelimiters; // 0x20

	// Methods

	// RVA: 0x2B7A3CC Offset: 0x2B7A3CC VA: 0x2B7A3CC
	public static Dictionary<string, string>[] ParseStackTraceString(string stackTrace) { }

	// RVA: 0x2B7AD80 Offset: 0x2B7AD80 VA: 0x2B7AD80
	private static Dictionary<string, string> ParseFrameString(string regex, string frameString) { }

	// RVA: 0x2B7B100 Offset: 0x2B7B100 VA: 0x2B7B100
	private static void .cctor() { }
}

// Namespace: Firebase.Crashlytics
