// namespace: (global)
// kind: class
// source: dump.cs lines 340211-340245

public sealed class StringStringMap.StringStringMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, string>>, IDisposable // TypeDefIndex: 5694
{
	// Fields
	private StringStringMap collectionRef; // 0x10
	private IList<string> keyCollection; // 0x18
	private int currentIndex; // 0x20
	private object currentObject; // 0x28
	private int currentSize; // 0x30

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public KeyValuePair<string, string> Current { get; }

	// Methods

	// RVA: 0x282B6CC Offset: 0x282B6CC VA: 0x282B6CC
	public void .ctor(StringStringMap collection) { }

	// RVA: 0x282AE7C Offset: 0x282AE7C VA: 0x282AE7C Slot: 7
	public KeyValuePair<string, string> get_Current() { }

	// RVA: 0x282B874 Offset: 0x282B874 VA: 0x282B874 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x282AF84 Offset: 0x282AF84 VA: 0x282AF84 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x282B8E0 Offset: 0x282B8E0 VA: 0x282B8E0 Slot: 6
	public void Reset() { }

	// RVA: 0x282B984 Offset: 0x282B984 VA: 0x282B984 Slot: 8
	public void Dispose() { }
}

// Namespace: Firebase
