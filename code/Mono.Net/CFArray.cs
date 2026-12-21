// namespace: Mono.Net
// kind: class
// source: dump.cs lines 208810-208840

internal class CFArray : CFObject // TypeDefIndex: 2506
{
	// Fields
	private static readonly IntPtr kCFTypeArrayCallbacks; // 0x0

	// Properties
	public int Count { get; }
	public IntPtr Item { get; }

	// Methods

	// RVA: 0x1CF1118 Offset: 0x1CF1118 VA: 0x1CF1118
	public void .ctor(IntPtr handle, bool own) { }

	// RVA: 0x1CF11B8 Offset: 0x1CF11B8 VA: 0x1CF11B8
	private static void .cctor() { }

	// RVA: 0x1CF13B0 Offset: 0x1CF13B0 VA: 0x1CF13B0
	private static extern IntPtr CFArrayGetCount(IntPtr handle) { }

	// RVA: 0x1CF1430 Offset: 0x1CF1430 VA: 0x1CF1430
	public int get_Count() { }

	// RVA: 0x1CF14A0 Offset: 0x1CF14A0 VA: 0x1CF14A0
	private static extern IntPtr CFArrayGetValueAtIndex(IntPtr handle, IntPtr index) { }

	// RVA: 0x1CF1530 Offset: 0x1CF1530 VA: 0x1CF1530
	public IntPtr get_Item(int index) { }
}

// Namespace: Mono.Net
