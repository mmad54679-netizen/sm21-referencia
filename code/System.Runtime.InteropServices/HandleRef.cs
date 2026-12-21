// namespace: System.Runtime.InteropServices
// kind: struct
// source: dump.cs lines 97245-97270

public struct HandleRef // TypeDefIndex: 1387
{
	// Fields
	internal object m_wrapper; // 0x0
	internal IntPtr m_handle; // 0x8

	// Properties
	public IntPtr Handle { get; }

	// Methods

	// RVA: 0xF3C164 Offset: 0xF3C164 VA: 0xF3C164
	public void .ctor(object wrapper, IntPtr handle) { }

	// RVA: 0xF3C16C Offset: 0xF3C16C VA: 0xF3C16C
	public IntPtr get_Handle() { }

	// RVA: 0x19F51D0 Offset: 0x19F51D0 VA: 0x19F51D0
	public static IntPtr op_Explicit(HandleRef value) { }

	// RVA: 0x19F51D8 Offset: 0x19F51D8 VA: 0x19F51D8
	public static IntPtr ToIntPtr(HandleRef value) { }
}

// Namespace: System.Runtime.InteropServices
[ComVisibleAttribute] // RVA: 0xD92E90 Offset: 0xD92E90 VA: 0xD92E90
