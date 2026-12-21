// namespace: System
// kind: class
// source: dump.cs lines 54883-54926

internal static class ConsoleDriver // TypeDefIndex: 354
{
	// Fields
	internal static IConsoleDriver driver; // 0x0
	private static bool is_console; // 0x8
	private static bool called_isatty; // 0x9

	// Properties
	public static bool IsConsole { get; }

	// Methods

	// RVA: 0x20DA6D0 Offset: 0x20DA6D0 VA: 0x20DA6D0
	private static void .cctor() { }

	// RVA: 0x20DA790 Offset: 0x20DA790 VA: 0x20DA790
	private static IConsoleDriver CreateNullConsoleDriver() { }

	// RVA: 0x20DA7EC Offset: 0x20DA7EC VA: 0x20DA7EC
	private static IConsoleDriver CreateWindowsConsoleDriver() { }

	// RVA: 0x20DA848 Offset: 0x20DA848 VA: 0x20DA848
	private static IConsoleDriver CreateTermInfoDriver(string term) { }

	// RVA: 0x20D9798 Offset: 0x20D9798 VA: 0x20D9798
	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x20D9068 Offset: 0x20D9068 VA: 0x20D9068
	public static bool get_IsConsole() { }

	// RVA: 0x20DA8AC Offset: 0x20DA8AC VA: 0x20DA8AC
	private static bool Isatty(IntPtr handle) { }

	// RVA: 0x20DA8B0 Offset: 0x20DA8B0 VA: 0x20DA8B0
	internal static int InternalKeyAvailable(int ms_timeout) { }

	// RVA: 0x20DA8B4 Offset: 0x20DA8B4 VA: 0x20DA8B4
	internal static bool TtySetup(string keypadXmit, string teardown, out byte[] control_characters, out int* address) { }

	// RVA: 0x20DA8B8 Offset: 0x20DA8B8 VA: 0x20DA8B8
	internal static bool SetEcho(bool wantEcho) { }
}

// Namespace: System
