// namespace: System
// kind: class
// source: dump.cs lines 54760-54818

public static class Console // TypeDefIndex: 350
{
	// Fields
	internal static TextWriter stdout; // 0x0
	private static TextWriter stderr; // 0x8
	private static TextReader stdin; // 0x10
	private static Encoding inputEncoding; // 0x18
	private static Encoding outputEncoding; // 0x20
	private static ConsoleCancelEventHandler cancel_event; // 0x28
	private static readonly Console.InternalCancelHandler cancel_handler; // 0x30

	// Properties
	public static TextWriter Error { get; }
	public static Encoding InputEncoding { get; }
	public static Encoding OutputEncoding { get; }

	// Methods

	// RVA: 0x20D89F0 Offset: 0x20D89F0 VA: 0x20D89F0
	private static void .cctor() { }

	// RVA: 0x20D8CC8 Offset: 0x20D8CC8 VA: 0x20D8CC8
	private static void SetupStreams(Encoding inputEncoding, Encoding outputEncoding) { }

	// RVA: 0x20D93BC Offset: 0x20D93BC VA: 0x20D93BC
	public static TextWriter get_Error() { }

	// RVA: 0x20D9424 Offset: 0x20D9424 VA: 0x20D9424
	private static Stream Open(IntPtr handle, FileAccess access, int bufferSize) { }

	// RVA: 0x20D9320 Offset: 0x20D9320 VA: 0x20D9320
	public static Stream OpenStandardError(int bufferSize) { }

	// RVA: 0x20D91E8 Offset: 0x20D91E8 VA: 0x20D91E8
	public static Stream OpenStandardInput(int bufferSize) { }

	// RVA: 0x20D9284 Offset: 0x20D9284 VA: 0x20D9284
	public static Stream OpenStandardOutput(int bufferSize) { }

	// RVA: 0x20D9548 Offset: 0x20D9548 VA: 0x20D9548
	public static void SetOut(TextWriter newOut) { }

	// RVA: 0x20D95F4 Offset: 0x20D95F4 VA: 0x20D95F4
	public static Encoding get_InputEncoding() { }

	// RVA: 0x20D965C Offset: 0x20D965C VA: 0x20D965C
	public static Encoding get_OutputEncoding() { }

	// RVA: 0x20D96C4 Offset: 0x20D96C4 VA: 0x20D96C4
	public static ConsoleKeyInfo ReadKey() { }

	// RVA: 0x20D972C Offset: 0x20D972C VA: 0x20D972C
	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x20D987C Offset: 0x20D987C VA: 0x20D987C
	internal static void DoConsoleCancelEvent() { }
}

// Namespace: 
