// namespace: Mono
// kind: struct
// source: dump.cs lines 447-474

internal struct SafeStringMarshal : IDisposable // TypeDefIndex: 21
{
	// Fields
	private readonly string str; // 0x0
	private IntPtr marshaled_string; // 0x8

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0x20FC754 Offset: 0x20FC754 VA: 0x20FC754
	public static IntPtr StringToUtf8(string str) { }

	// RVA: 0x20FC758 Offset: 0x20FC758 VA: 0x20FC758
	public static void GFree(IntPtr ptr) { }

	// RVA: 0xF4EF18 Offset: 0xF4EF18 VA: 0xF4EF18
	public void .ctor(string str) { }

	// RVA: 0xF4EF68 Offset: 0xF4EF68 VA: 0xF4EF68
	public IntPtr get_Value() { }

	// RVA: 0xF4EF70 Offset: 0xF4EF70 VA: 0xF4EF70 Slot: 4
	public void Dispose() { }
}

// Namespace: Mono.Xml
