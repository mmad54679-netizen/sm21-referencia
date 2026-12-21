// namespace: Mono.Net
// kind: class
// source: dump.cs lines 208877-208910

internal class CFString : CFObject // TypeDefIndex: 2510
{
	// Fields
	private string str; // 0x18

	// Methods

	// RVA: 0x1CF4FA4 Offset: 0x1CF4FA4 VA: 0x1CF4FA4
	public void .ctor(IntPtr handle, bool own) { }

	// RVA: 0x1CF4FF4 Offset: 0x1CF4FF4 VA: 0x1CF4FF4
	private static extern IntPtr CFStringCreateWithCharacters(IntPtr alloc, IntPtr chars, IntPtr length) { }

	// RVA: 0x1CF2794 Offset: 0x1CF2794 VA: 0x1CF2794
	public static CFString Create(string value) { }

	// RVA: 0x1CF508C Offset: 0x1CF508C VA: 0x1CF508C
	private static extern IntPtr CFStringGetLength(IntPtr handle) { }

	// RVA: 0x1CF510C Offset: 0x1CF510C VA: 0x1CF510C
	private static extern IntPtr CFStringGetCharactersPtr(IntPtr handle) { }

	// RVA: 0x1CF518C Offset: 0x1CF518C VA: 0x1CF518C
	private static extern IntPtr CFStringGetCharacters(IntPtr handle, CFRange range, IntPtr buffer) { }

	// RVA: 0x1CF4998 Offset: 0x1CF4998 VA: 0x1CF4998
	public static string AsString(IntPtr handle) { }

	// RVA: 0x1CF5234 Offset: 0x1CF5234 VA: 0x1CF5234 Slot: 3
	public override string ToString() { }
}

// Namespace: Mono.Net
[DefaultMemberAttribute] // RVA: 0xDA2C94 Offset: 0xDA2C94 VA: 0xDA2C94
