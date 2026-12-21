// namespace: Mono
// kind: struct
// source: dump.cs lines 422-446

internal struct SafeGPtrArrayHandle : IDisposable // TypeDefIndex: 20
{
	// Fields
	private RuntimeGPtrArrayHandle handle; // 0x0

	// Properties
	internal int Length { get; }
	internal IntPtr Item { get; }

	// Methods

	// RVA: 0xF4EE10 Offset: 0xF4EE10 VA: 0xF4EE10
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0xF4EE3C Offset: 0xF4EE3C VA: 0xF4EE3C Slot: 4
	public void Dispose() { }

	// RVA: 0xF4EE64 Offset: 0xF4EE64 VA: 0xF4EE64
	internal int get_Length() { }

	// RVA: 0xF4EE80 Offset: 0xF4EE80 VA: 0xF4EE80
	internal IntPtr get_Item(int i) { }
}

// Namespace: Mono
