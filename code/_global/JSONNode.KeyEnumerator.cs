// namespace: (global)
// kind: struct
// source: dump.cs lines 550780-550809

public struct JSONNode.KeyEnumerator // TypeDefIndex: 10901
{
	// Fields
	private JSONNode.Enumerator m_Enumerator; // 0x0

	// Properties
	public string Current { get; }

	// Methods

	// RVA: 0xF30364 Offset: 0xF30364 VA: 0xF30364
	public void .ctor(List.Enumerator<JSONNode> aArrayEnum) { }

	// RVA: 0xF303AC Offset: 0xF303AC VA: 0xF303AC
	public void .ctor(Dictionary.Enumerator<string, JSONNode> aDictEnum) { }

	// RVA: 0xF303E0 Offset: 0xF303E0 VA: 0xF303E0
	public void .ctor(JSONNode.Enumerator aEnumerator) { }

	// RVA: 0xF303FC Offset: 0xF303FC VA: 0xF303FC
	public string get_Current() { }

	// RVA: 0xF30404 Offset: 0xF30404 VA: 0xF30404
	public bool MoveNext() { }

	// RVA: 0xF3040C Offset: 0xF3040C VA: 0xF3040C
	public JSONNode.KeyEnumerator GetEnumerator() { }
}

// Namespace: 
