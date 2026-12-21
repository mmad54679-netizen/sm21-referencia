// namespace: (global)
// kind: class
// source: dump.cs lines 61656-61700

internal sealed class ResourceReader.ResourceEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 493
{
	// Fields
	private ResourceReader _reader; // 0x10
	private bool _currentIsValid; // 0x18
	private int _currentName; // 0x1C
	private int _dataPosition; // 0x20

	// Properties
	public object Key { get; }
	public object Current { get; }
	internal int DataPosition { get; }
	public DictionaryEntry Entry { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x23E7DD4 Offset: 0x23E7DD4 VA: 0x23E7DD4
	internal void .ctor(ResourceReader reader) { }

	// RVA: 0x23EAF88 Offset: 0x23EAF88 VA: 0x23EAF88 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x23EAFE4 Offset: 0x23EAFE4 VA: 0x23EAFE4 Slot: 4
	public object get_Key() { }

	// RVA: 0x23EB0BC Offset: 0x23EB0BC VA: 0x23EB0BC Slot: 8
	public object get_Current() { }

	// RVA: 0x23EB3CC Offset: 0x23EB3CC VA: 0x23EB3CC
	internal int get_DataPosition() { }

	// RVA: 0x23EB128 Offset: 0x23EB128 VA: 0x23EB128 Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x23EB3D4 Offset: 0x23EB3D4 VA: 0x23EB3D4 Slot: 5
	public object get_Value() { }

	// RVA: 0x23EB4A8 Offset: 0x23EB4A8 VA: 0x23EB4A8 Slot: 9
	public void Reset() { }
}

// Namespace: System.Resources
[ComVisibleAttribute] // RVA: 0xD8EB7C Offset: 0xD8EB7C VA: 0xD8EB7C
[Serializable]
