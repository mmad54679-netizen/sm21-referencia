// namespace: (global)
// kind: class
// source: dump.cs lines 258397-258447

private class ExpandoObject.ValueCollection : ICollection<object>, IEnumerable<object>, IEnumerable // TypeDefIndex: 3708
{
	// Fields
	private readonly ExpandoObject _expando; // 0x10
	private readonly int _expandoVersion; // 0x18
	private readonly int _expandoCount; // 0x1C
	private readonly ExpandoObject.ExpandoData _expandoData; // 0x20

	// Properties
	public int Count { get; }
	public bool IsReadOnly { get; }

	// Methods

	// RVA: 0x22B52FC Offset: 0x22B52FC VA: 0x22B52FC
	internal void .ctor(ExpandoObject expando) { }

	// RVA: 0x22B7FB0 Offset: 0x22B7FB0 VA: 0x22B7FB0
	private void CheckVersion() { }

	// RVA: 0x22B8034 Offset: 0x22B8034 VA: 0x22B8034 Slot: 6
	public void Add(object item) { }

	// RVA: 0x22B8078 Offset: 0x22B8078 VA: 0x22B8078 Slot: 7
	public void Clear() { }

	// RVA: 0x22B80BC Offset: 0x22B80BC VA: 0x22B80BC Slot: 8
	public bool Contains(object item) { }

	// RVA: 0x22B81F4 Offset: 0x22B81F4 VA: 0x22B81F4 Slot: 9
	public void CopyTo(object[] array, int arrayIndex) { }

	// RVA: 0x22B841C Offset: 0x22B841C VA: 0x22B841C Slot: 4
	public int get_Count() { }

	// RVA: 0x22B8440 Offset: 0x22B8440 VA: 0x22B8440 Slot: 5
	public bool get_IsReadOnly() { }

	// RVA: 0x22B8448 Offset: 0x22B8448 VA: 0x22B8448 Slot: 10
	public bool Remove(object item) { }

	[IteratorStateMachineAttribute] // RVA: 0xDA9EF8 Offset: 0xDA9EF8 VA: 0xDA9EF8
	// RVA: 0x22B848C Offset: 0x22B848C VA: 0x22B848C Slot: 11
	public IEnumerator<object> GetEnumerator() { }

	// RVA: 0x22B8528 Offset: 0x22B8528 VA: 0x22B8528 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA63F4 Offset: 0xDA63F4 VA: 0xDA63F4
