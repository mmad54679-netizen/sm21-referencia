// namespace: (global)
// kind: class
// source: dump.cs lines 339102-339136

public sealed class VariantList.VariantListEnumerator : IEnumerator, IEnumerator<Variant>, IDisposable // TypeDefIndex: 5668
{
	// Fields
	private VariantList collectionRef; // 0x10
	private int currentIndex; // 0x18
	private object currentObject; // 0x20
	private int currentSize; // 0x28

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public Variant Current { get; }

	// Methods

	// RVA: 0x282D3CC Offset: 0x282D3CC VA: 0x282D3CC
	public void .ctor(VariantList collection) { }

	// RVA: 0x282C9A0 Offset: 0x282C9A0 VA: 0x282C9A0 Slot: 7
	public Variant get_Current() { }

	// RVA: 0x282D478 Offset: 0x282D478 VA: 0x282D478 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x282CAB0 Offset: 0x282CAB0 VA: 0x282CAB0 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x282D47C Offset: 0x282D47C VA: 0x282D47C Slot: 6
	public void Reset() { }

	// RVA: 0x282D520 Offset: 0x282D520 VA: 0x282D520 Slot: 8
	public void Dispose() { }
}

// Namespace: Firebase
[DefaultMemberAttribute] // RVA: 0xDFC654 Offset: 0xDFC654 VA: 0xDFC654
