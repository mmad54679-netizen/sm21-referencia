// namespace: System.Runtime.InteropServices
// kind: struct
// source: dump.cs lines 97389-97469

public struct GCHandle // TypeDefIndex: 1391
{
	// Fields
	private int handle; // 0x0

	// Properties
	public bool IsAllocated { get; }
	public object Target { get; set; }

	// Methods

	// RVA: 0xF3C060 Offset: 0xF3C060 VA: 0xF3C060
	private void .ctor(IntPtr h) { }

	// RVA: 0xF3C08C Offset: 0xF3C08C VA: 0xF3C08C
	private void .ctor(object obj) { }

	// RVA: 0xF3C0BC Offset: 0xF3C0BC VA: 0xF3C0BC
	internal void .ctor(object value, GCHandleType type) { }

	// RVA: 0xF3C0F4 Offset: 0xF3C0F4 VA: 0xF3C0F4
	public bool get_IsAllocated() { }

	// RVA: 0xF3C104 Offset: 0xF3C104 VA: 0xF3C104
	public object get_Target() { }

	// RVA: 0xF3C10C Offset: 0xF3C10C VA: 0xF3C10C
	public void set_Target(object value) { }

	// RVA: 0xF3C140 Offset: 0xF3C140 VA: 0xF3C140
	public IntPtr AddrOfPinnedObject() { }

	// RVA: 0x19F4EFC Offset: 0x19F4EFC VA: 0x19F4EFC
	public static GCHandle Alloc(object value) { }

	// RVA: 0x19F4F1C Offset: 0x19F4F1C VA: 0x19F4F1C
	public static GCHandle Alloc(object value, GCHandleType type) { }

	// RVA: 0xF3C148 Offset: 0xF3C148 VA: 0xF3C148
	public void Free() { }

	// RVA: 0x19F4FEC Offset: 0x19F4FEC VA: 0x19F4FEC
	public static IntPtr op_Explicit(GCHandle value) { }

	// RVA: 0x19F4FF4 Offset: 0x19F4FF4 VA: 0x19F4FF4
	public static GCHandle op_Explicit(IntPtr value) { }

	// RVA: 0x19F50D4 Offset: 0x19F50D4 VA: 0x19F50D4
	private static bool CheckCurrentDomain(int handle) { }

	// RVA: 0x19F4DC0 Offset: 0x19F4DC0 VA: 0x19F4DC0
	private static object GetTarget(int handle) { }

	// RVA: 0x19F4D14 Offset: 0x19F4D14 VA: 0x19F4D14
	private static int GetTargetHandle(object obj, int handle, GCHandleType type) { }

	// RVA: 0x19F4FE8 Offset: 0x19F4FE8 VA: 0x19F4FE8
	private static void FreeHandle(int handle) { }

	// RVA: 0x19F4EF8 Offset: 0x19F4EF8 VA: 0x19F4EF8
	private static IntPtr GetAddrOfPinnedObject(int handle) { }

	// RVA: 0x19F50D8 Offset: 0x19F50D8 VA: 0x19F50D8
	public static bool op_Equality(GCHandle a, GCHandle b) { }

	// RVA: 0xF3C150 Offset: 0xF3C150 VA: 0xF3C150 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0xF3C158 Offset: 0xF3C158 VA: 0xF3C158 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x19F5174 Offset: 0x19F5174 VA: 0x19F5174
	public static GCHandle FromIntPtr(IntPtr value) { }

	// RVA: 0x19F518C Offset: 0x19F518C VA: 0x19F518C
	public static IntPtr ToIntPtr(GCHandle value) { }
}

// Namespace: System.Runtime.InteropServices
[ComVisibleAttribute] // RVA: 0xD92F08 Offset: 0xD92F08 VA: 0xD92F08
[Serializable]
