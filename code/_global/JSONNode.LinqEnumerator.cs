// namespace: (global)
// kind: class
// source: dump.cs lines 550810-550848

public class JSONNode.LinqEnumerator : IEnumerator<KeyValuePair<string, JSONNode>>, IEnumerator, IDisposable, IEnumerable<KeyValuePair<string, JSONNode>>, IEnumerable // TypeDefIndex: 10902
{
	// Fields
	private JSONNode m_Node; // 0x10
	private JSONNode.Enumerator m_Enumerator; // 0x18

	// Properties
	public KeyValuePair<string, JSONNode> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x1387DC8 Offset: 0x1387DC8 VA: 0x1387DC8
	internal void .ctor(JSONNode aNode) { }

	// RVA: 0x138CBFC Offset: 0x138CBFC VA: 0x138CBFC Slot: 4
	public KeyValuePair<string, JSONNode> get_Current() { }

	// RVA: 0x138CC04 Offset: 0x138CC04 VA: 0x138CC04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x138CC70 Offset: 0x138CC70 VA: 0x138CC70 Slot: 6
	public bool MoveNext() { }

	// RVA: 0x138CC78 Offset: 0x138CC78 VA: 0x138CC78 Slot: 5
	public void Dispose() { }

	// RVA: 0x138CC98 Offset: 0x138CC98 VA: 0x138CC98 Slot: 9
	public IEnumerator<KeyValuePair<string, JSONNode>> GetEnumerator() { }

	// RVA: 0x138CCFC Offset: 0x138CCFC VA: 0x138CCFC Slot: 8
	public void Reset() { }

	// RVA: 0x138CDA8 Offset: 0x138CDA8 VA: 0x138CDA8 Slot: 10
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C998 Offset: 0xE3C998 VA: 0xE3C998
