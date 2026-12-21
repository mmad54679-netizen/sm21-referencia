// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212689-212716

internal class MatchEnumerator : IEnumerator // TypeDefIndex: 2612
{
	// Fields
	internal MatchCollection _matchcoll; // 0x10
	internal Match _match; // 0x18
	internal int _curindex; // 0x20
	internal bool _done; // 0x24

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x1FC1940 Offset: 0x1FC1940 VA: 0x1FC1940
	internal void .ctor(MatchCollection matchcoll) { }

	// RVA: 0x1FC1A00 Offset: 0x1FC1A00 VA: 0x1FC1A00 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x1FC1A64 Offset: 0x1FC1A64 VA: 0x1FC1A64 Slot: 5
	public object get_Current() { }

	// RVA: 0x1FC1AFC Offset: 0x1FC1AFC VA: 0x1FC1AFC Slot: 6
	public void Reset() { }
}

// Namespace: System.Text.RegularExpressions
[Serializable]
