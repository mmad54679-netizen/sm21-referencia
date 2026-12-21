// namespace: (global)
// kind: struct
// source: dump.cs lines 550750-550779

public struct JSONNode.ValueEnumerator // TypeDefIndex: 10900
{
	// Fields
	private JSONNode.Enumerator m_Enumerator; // 0x0

	// Properties
	public JSONNode Current { get; }

	// Methods

	// RVA: 0xF30458 Offset: 0xF30458 VA: 0xF30458
	public void .ctor(List.Enumerator<JSONNode> aArrayEnum) { }

	// RVA: 0xF304A0 Offset: 0xF304A0 VA: 0xF304A0
	public void .ctor(Dictionary.Enumerator<string, JSONNode> aDictEnum) { }

	// RVA: 0xF304D4 Offset: 0xF304D4 VA: 0xF304D4
	public void .ctor(JSONNode.Enumerator aEnumerator) { }

	// RVA: 0xF304F0 Offset: 0xF304F0 VA: 0xF304F0
	public JSONNode get_Current() { }

	// RVA: 0xF304F8 Offset: 0xF304F8 VA: 0xF304F8
	public bool MoveNext() { }

	// RVA: 0xF30500 Offset: 0xF30500 VA: 0xF30500
	public JSONNode.ValueEnumerator GetEnumerator() { }
}

// Namespace: 
