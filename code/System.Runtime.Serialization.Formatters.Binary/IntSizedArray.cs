// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 90342-90372

internal sealed class IntSizedArray : ICloneable // TypeDefIndex: 1161
{
	// Fields
	internal int[] objects; // 0x10
	internal int[] negObjects; // 0x18

	// Properties
	internal int Item { get; set; }

	// Methods

	// RVA: 0x1D713C0 Offset: 0x1D713C0 VA: 0x1D713C0
	public void .ctor() { }

	// RVA: 0x1D71430 Offset: 0x1D71430 VA: 0x1D71430
	private void .ctor(IntSizedArray sizedArray) { }

	// RVA: 0x1D71514 Offset: 0x1D71514 VA: 0x1D71514 Slot: 4
	public object Clone() { }

	// RVA: 0x1D71574 Offset: 0x1D71574 VA: 0x1D71574
	internal int get_Item(int index) { }

	// RVA: 0x1D715F8 Offset: 0x1D715F8 VA: 0x1D715F8
	internal void set_Item(int index, int value) { }

	// RVA: 0x1D716B8 Offset: 0x1D716B8 VA: 0x1D716B8
	internal void IncreaseCapacity(int index) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
