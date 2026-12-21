// namespace: System
// kind: class
// source: dump.cs lines 58690-58718

internal class WindowsConsoleDriver : IConsoleDriver // TypeDefIndex: 427
{
	// Fields
	private IntPtr inputHandle; // 0x10
	private IntPtr outputHandle; // 0x18
	private short defaultAttribute; // 0x20

	// Methods

	// RVA: 0x28586F4 Offset: 0x28586F4 VA: 0x28586F4
	public void .ctor() { }

	// RVA: 0x285887C Offset: 0x285887C VA: 0x285887C Slot: 4
	public ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x2858AE4 Offset: 0x2858AE4 VA: 0x2858AE4
	private static bool IsModifierKey(short virtualKeyCode) { }

	// RVA: 0x2858754 Offset: 0x2858754 VA: 0x2858754
	private static extern IntPtr GetStdHandle(Handles handle) { }

	// RVA: 0x28587DC Offset: 0x28587DC VA: 0x28587DC
	private static extern bool GetConsoleScreenBufferInfo(IntPtr handle, out ConsoleScreenBufferInfo info) { }

	// RVA: 0x28589F4 Offset: 0x28589F4 VA: 0x28589F4
	private static extern bool ReadConsoleInput(IntPtr handle, out InputRecord record, int length, out int nread) { }
}

// Namespace: System
