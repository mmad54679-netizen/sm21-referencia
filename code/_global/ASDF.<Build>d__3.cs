// namespace: (global)
// kind: class
// source: dump.cs lines 408422-408470

private sealed class ASDF.<Build>d__3 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 7563
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int maxDepth; // 0x20
	public List<DFNode> nodes; // 0x28
	public Vector3[] vertexPositions; // 0x30
	public int[] triangleIndices; // 0x38
	public float maxError; // 0x40
	private List<BIHNode> <bih>5__2; // 0x48
	private Triangle[] <tris>5__3; // 0x50
	private Vector3[] <angleNormals>5__4; // 0x58
	private int <depth>5__5; // 0x60
	private int <nodesToNextLevel>5__6; // 0x64
	private Queue<int> <queue>5__7; // 0x68

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xE293F8 Offset: 0xE293F8 VA: 0xE293F8
	// RVA: 0x1DF718C Offset: 0x1DF718C VA: 0x1DF718C
	public void .ctor(int <>1__state) { }

	[DebuggerHiddenAttribute] // RVA: 0xE29408 Offset: 0xE29408 VA: 0xE29408
	// RVA: 0x1DF7D58 Offset: 0x1DF7D58 VA: 0x1DF7D58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DF7D5C Offset: 0x1DF7D5C VA: 0x1DF7D5C Slot: 6
	private bool MoveNext() { }

	[DebuggerHiddenAttribute] // RVA: 0xE29418 Offset: 0xE29418 VA: 0xE29418
	// RVA: 0x1DF9344 Offset: 0x1DF9344 VA: 0x1DF9344 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHiddenAttribute] // RVA: 0xE29428 Offset: 0xE29428 VA: 0xE29428
	// RVA: 0x1DF934C Offset: 0x1DF934C VA: 0x1DF934C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHiddenAttribute] // RVA: 0xE29438 Offset: 0xE29438 VA: 0xE29438
	// RVA: 0x1DF93AC Offset: 0x1DF93AC VA: 0x1DF93AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: Obi
[Serializable]
