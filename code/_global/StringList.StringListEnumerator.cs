// namespace: (global)
// kind: class
// source: dump.cs lines 340072-340106

public sealed class StringList.StringListEnumerator : IEnumerator, IEnumerator<string>, IDisposable // TypeDefIndex: 5692
{
	// Fields
	private StringList collectionRef; // 0x10
	private int currentIndex; // 0x18
	private object currentObject; // 0x20
	private int currentSize; // 0x28

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public string Current { get; }

	// Methods

	// RVA: 0x2829BEC Offset: 0x2829BEC VA: 0x2829BEC
	public void .ctor(StringList collection) { }

	// RVA: 0x282A0EC Offset: 0x282A0EC VA: 0x282A0EC Slot: 7
	public string get_Current() { }

	// RVA: 0x282A1E0 Offset: 0x282A1E0 VA: 0x282A1E0 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x282A1E4 Offset: 0x282A1E4 VA: 0x282A1E4 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x282A254 Offset: 0x282A254 VA: 0x282A254 Slot: 6
	public void Reset() { }

	// RVA: 0x282A2F8 Offset: 0x282A2F8 VA: 0x282A2F8 Slot: 8
	public void Dispose() { }
}

// Namespace: Firebase
[DefaultMemberAttribute] // RVA: 0xDFC74C Offset: 0xDFC74C VA: 0xDFC74C
