// namespace: (global)
// kind: class
// source: dump.cs lines 258300-258350

private class ExpandoObject.KeyCollection : ICollection<string>, IEnumerable<string>, IEnumerable // TypeDefIndex: 3705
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

	// RVA: 0x22B51D0 Offset: 0x22B51D0 VA: 0x22B51D0
	internal void .ctor(ExpandoObject expando) { }

	// RVA: 0x22B64A4 Offset: 0x22B64A4 VA: 0x22B64A4
	private void CheckVersion() { }

	// RVA: 0x22B6528 Offset: 0x22B6528 VA: 0x22B6528 Slot: 6
	public void Add(string item) { }

	// RVA: 0x22B65DC Offset: 0x22B65DC VA: 0x22B65DC Slot: 7
	public void Clear() { }

	// RVA: 0x22B6620 Offset: 0x22B6620 VA: 0x22B6620 Slot: 8
	public bool Contains(string item) { }

	// RVA: 0x22B66E4 Offset: 0x22B66E4 VA: 0x22B66E4 Slot: 9
	public void CopyTo(string[] array, int arrayIndex) { }

	// RVA: 0x22B693C Offset: 0x22B693C VA: 0x22B693C Slot: 4
	public int get_Count() { }

	// RVA: 0x22B6960 Offset: 0x22B6960 VA: 0x22B6960 Slot: 5
	public bool get_IsReadOnly() { }

	// RVA: 0x22B6968 Offset: 0x22B6968 VA: 0x22B6968 Slot: 10
	public bool Remove(string item) { }

	[IteratorStateMachineAttribute] // RVA: 0xDA9E44 Offset: 0xDA9E44 VA: 0xDA9E44
	// RVA: 0x22B69AC Offset: 0x22B69AC VA: 0x22B69AC Slot: 11
	public IEnumerator<string> GetEnumerator() { }

	// RVA: 0x22B6A48 Offset: 0x22B6A48 VA: 0x22B6A48 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA635C Offset: 0xDA635C VA: 0xDA635C
