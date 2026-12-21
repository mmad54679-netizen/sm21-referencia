// namespace: Mono.Net
// kind: class
// source: dump.cs lines 208911-208938

internal class CFDictionary : CFObject // TypeDefIndex: 2511
{
	// Fields
	private static readonly IntPtr KeyCallbacks; // 0x0
	private static readonly IntPtr ValueCallbacks; // 0x8

	// Properties
	public IntPtr Item { get; }

	// Methods

	// RVA: 0x1CF15BC Offset: 0x1CF15BC VA: 0x1CF15BC
	private static void .cctor() { }

	// RVA: 0x1CF16AC Offset: 0x1CF16AC VA: 0x1CF16AC
	public void .ctor(IntPtr handle, bool own) { }

	// RVA: 0x1CF16FC Offset: 0x1CF16FC VA: 0x1CF16FC
	private static extern IntPtr CFDictionaryGetValue(IntPtr handle, IntPtr key) { }

	// RVA: 0x1CF178C Offset: 0x1CF178C VA: 0x1CF178C
	public IntPtr GetValue(IntPtr key) { }

	// RVA: 0x1CF1804 Offset: 0x1CF1804 VA: 0x1CF1804
	public IntPtr get_Item(IntPtr key) { }
}

// Namespace: Mono.Net
