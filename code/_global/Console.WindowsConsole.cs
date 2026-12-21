// namespace: (global)
// kind: class
// source: dump.cs lines 54819-54846

private class Console.WindowsConsole // TypeDefIndex: 351
{
	// Fields
	public static bool ctrlHandlerAdded; // 0x0
	private static Console.WindowsConsole.WindowsCancelHandler cancelHandler; // 0x8

	// Methods

	// RVA: 0x20DA128 Offset: 0x20DA128 VA: 0x20DA128
	private static extern int GetConsoleCP() { }

	// RVA: 0x20DA19C Offset: 0x20DA19C VA: 0x20DA19C
	private static extern int GetConsoleOutputCP() { }

	// RVA: 0x20DA214 Offset: 0x20DA214 VA: 0x20DA214
	private static bool DoWindowsConsoleCancelEvent(int keyCode) { }

	// RVA: 0x20D8C10 Offset: 0x20D8C10 VA: 0x20D8C10
	public static int GetInputCodePage() { }

	// RVA: 0x20D8C6C Offset: 0x20D8C6C VA: 0x20D8C6C
	public static int GetOutputCodePage() { }

	// RVA: 0x20DA284 Offset: 0x20DA284 VA: 0x20DA284
	private static void .cctor() { }
}

// Namespace: 
