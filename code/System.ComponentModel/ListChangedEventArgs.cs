// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214775-214812

public class ListChangedEventArgs : EventArgs // TypeDefIndex: 2690
{
	// Fields
	private ListChangedType listChangedType; // 0x10
	private int newIndex; // 0x14
	private int oldIndex; // 0x18
	private PropertyDescriptor propDesc; // 0x20

	// Properties
	public ListChangedType ListChangedType { get; }
	public int NewIndex { get; }
	public int OldIndex { get; }

	// Methods

	// RVA: 0x2273348 Offset: 0x2273348 VA: 0x2273348
	public void .ctor(ListChangedType listChangedType, int newIndex) { }

	// RVA: 0x22733E0 Offset: 0x22733E0 VA: 0x22733E0
	public void .ctor(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc) { }

	// RVA: 0x227341C Offset: 0x227341C VA: 0x227341C
	public void .ctor(ListChangedType listChangedType, PropertyDescriptor propDesc) { }

	// RVA: 0x2273350 Offset: 0x2273350 VA: 0x2273350
	public void .ctor(ListChangedType listChangedType, int newIndex, int oldIndex) { }

	// RVA: 0x22734A0 Offset: 0x22734A0 VA: 0x22734A0
	public ListChangedType get_ListChangedType() { }

	// RVA: 0x22734A8 Offset: 0x22734A8 VA: 0x22734A8
	public int get_NewIndex() { }

	// RVA: 0x22734B0 Offset: 0x22734B0 VA: 0x22734B0
	public int get_OldIndex() { }
}

// Namespace: System.ComponentModel
