// namespace: Mono
// kind: struct
// source: dump.cs lines 266-296

internal struct RuntimeGPtrArrayHandle // TypeDefIndex: 9
{
	// Fields
	private RuntimeStructs.GPtrArray* value; // 0x0

	// Properties
	internal int Length { get; }
	internal IntPtr Item { get; }

	// Methods

	// RVA: 0xF4ED18 Offset: 0xF4ED18 VA: 0xF4ED18
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0xF4ED44 Offset: 0xF4ED44 VA: 0xF4ED44
	internal int get_Length() { }

	// RVA: 0xF4ED60 Offset: 0xF4ED60 VA: 0xF4ED60
	internal IntPtr get_Item(int i) { }

	// RVA: 0xF4ED68 Offset: 0xF4ED68 VA: 0xF4ED68
	internal IntPtr Lookup(int i) { }

	// RVA: 0x20FC0C0 Offset: 0x20FC0C0 VA: 0x20FC0C0
	private static void GPtrArrayFree(RuntimeStructs.GPtrArray* value) { }

	// RVA: 0x20FC0C4 Offset: 0x20FC0C4 VA: 0x20FC0C4
	internal static void DestroyAndFree(ref RuntimeGPtrArrayHandle h) { }
}

// Namespace: Mono
