// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 571402-571434

public abstract class ChartParser // TypeDefIndex: 11545
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool SetPathRelativeTo(string pathObject);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract object GetObject(string name);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract object GetChildObject(object obj, string name);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract string GetChildObjectValue(object obj, string name);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract string GetItem(object arr, int item);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract object GetItemObject(object arr, int item);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract int GetArraySize(object arr);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract string ObjectValue(object obj);

	// RVA: 0x1D63EC0 Offset: 0x1D63EC0 VA: 0x1D63EC0
	protected void .ctor() { }
}

// Namespace: ChartAndGraph
