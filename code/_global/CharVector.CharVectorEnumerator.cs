// namespace: (global)
// kind: class
// source: dump.cs lines 339950-339984

public sealed class CharVector.CharVectorEnumerator : IEnumerator, IEnumerator<byte>, IDisposable // TypeDefIndex: 5690
{
	// Fields
	private CharVector collectionRef; // 0x10
	private int currentIndex; // 0x18
	private object currentObject; // 0x20
	private int currentSize; // 0x28

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public byte Current { get; }

	// Methods

	// RVA: 0x28218CC Offset: 0x28218CC VA: 0x28218CC
	public void .ctor(CharVector collection) { }

	// RVA: 0x2821DCC Offset: 0x2821DCC VA: 0x2821DCC Slot: 7
	public byte get_Current() { }

	// RVA: 0x2821ED0 Offset: 0x2821ED0 VA: 0x2821ED0 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x2821F3C Offset: 0x2821F3C VA: 0x2821F3C Slot: 4
	public bool MoveNext() { }

	// RVA: 0x2821FF0 Offset: 0x2821FF0 VA: 0x2821FF0 Slot: 6
	public void Reset() { }

	// RVA: 0x2822094 Offset: 0x2822094 VA: 0x2822094 Slot: 8
	public void Dispose() { }
}

// Namespace: Firebase
[DefaultMemberAttribute] // RVA: 0xDFC714 Offset: 0xDFC714 VA: 0xDFC714
