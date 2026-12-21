// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 211852-211889

public class CaptureCollection : ICollection, IEnumerable // TypeDefIndex: 2595
{
	// Fields
	internal Group _group; // 0x10
	internal int _capcount; // 0x18
	internal Capture[] _captures; // 0x20

	// Properties
	public object SyncRoot { get; }
	public int Count { get; }
	public Capture Item { get; }

	// Methods

	// RVA: 0x1FBF378 Offset: 0x1FBF378 VA: 0x1FBF378 Slot: 6
	public object get_SyncRoot() { }

	// RVA: 0x1FBF380 Offset: 0x1FBF380 VA: 0x1FBF380 Slot: 5
	public int get_Count() { }

	// RVA: 0x1FBF388 Offset: 0x1FBF388 VA: 0x1FBF388
	public Capture get_Item(int i) { }

	// RVA: 0x1FBF56C Offset: 0x1FBF56C VA: 0x1FBF56C Slot: 4
	public void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x1FBF648 Offset: 0x1FBF648 VA: 0x1FBF648 Slot: 7
	public IEnumerator GetEnumerator() { }

	// RVA: 0x1FBF38C Offset: 0x1FBF38C VA: 0x1FBF38C
	internal Capture GetCapture(int i) { }

	// RVA: 0x1FBF6E8 Offset: 0x1FBF6E8 VA: 0x1FBF6E8
	internal void .ctor() { }
}

// Namespace: System.Text.RegularExpressions
[Serializable]
