// namespace: System.Security.Principal
// kind: class
// source: dump.cs lines 82423-82455

public class WindowsImpersonationContext : IDisposable // TypeDefIndex: 949
{
	// Fields
	private IntPtr _token; // 0x10
	private bool undo; // 0x18

	// Methods

	// RVA: 0x20768BC Offset: 0x20768BC VA: 0x20768BC
	internal void .ctor(IntPtr token) { }

	[ComVisibleAttribute] // RVA: 0xD9A6AC Offset: 0xD9A6AC VA: 0xD9A6AC
	// RVA: 0x2076E28 Offset: 0x2076E28 VA: 0x2076E28 Slot: 4
	public void Dispose() { }

	// RVA: 0x2076E38 Offset: 0x2076E38 VA: 0x2076E38
	public void Undo() { }

	// RVA: 0x2076EFC Offset: 0x2076EFC VA: 0x2076EFC
	private static bool CloseToken(IntPtr token) { }

	// RVA: 0x2076DF4 Offset: 0x2076DF4 VA: 0x2076DF4
	private static IntPtr DuplicateToken(IntPtr token) { }

	// RVA: 0x2076DF8 Offset: 0x2076DF8 VA: 0x2076DF8
	private static bool SetCurrentToken(IntPtr token) { }

	// RVA: 0x2076EF8 Offset: 0x2076EF8 VA: 0x2076EF8
	private static bool RevertToSelf() { }
}

// Namespace: System.Security.Claims
[Serializable]
