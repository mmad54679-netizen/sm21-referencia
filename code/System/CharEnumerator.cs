// namespace: System
// kind: class
// source: dump.cs lines 45025-45066

public sealed class CharEnumerator : IEnumerator, ICloneable, IEnumerator<char>, IDisposable // TypeDefIndex: 184
{
	// Fields
	private string str; // 0x10
	private int index; // 0x18
	private char currentElement; // 0x1C

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public char Current { get; }

	// Methods

	// RVA: 0x2001024 Offset: 0x2001024 VA: 0x2001024
	internal void .ctor(string str) { }

	// RVA: 0x2001058 Offset: 0x2001058 VA: 0x2001058 Slot: 7
	public object Clone() { }

	// RVA: 0x2001060 Offset: 0x2001060 VA: 0x2001060 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x20010C0 Offset: 0x20010C0 VA: 0x20010C0 Slot: 9
	public void Dispose() { }

	// RVA: 0x20010D8 Offset: 0x20010D8 VA: 0x20010D8 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x20011BC Offset: 0x20011BC VA: 0x20011BC Slot: 8
	public char get_Current() { }

	// RVA: 0x2001280 Offset: 0x2001280 VA: 0x2001280 Slot: 6
	public void Reset() { }

	// RVA: 0x2001290 Offset: 0x2001290 VA: 0x2001290
	internal void .ctor() { }
}

// Namespace: System
[AttributeUsageAttribute] // RVA: 0xD8D9A0 Offset: 0xD8D9A0 VA: 0xD8D9A0
[ComVisibleAttribute] // RVA: 0xD8D9A0 Offset: 0xD8D9A0 VA: 0xD8D9A0
[Serializable]
