// namespace: (global)
// kind: struct
// source: dump.cs lines 550710-550739

public struct JSONNode.Enumerator // TypeDefIndex: 10898
{
	// Fields
	private JSONNode.Enumerator.Type type; // 0x0
	private Dictionary.Enumerator<string, JSONNode> m_Object; // 0x8
	private List.Enumerator<JSONNode> m_Array; // 0x30

	// Properties
	public bool IsValid { get; }
	public KeyValuePair<string, JSONNode> Current { get; }

	// Methods

	// RVA: 0xF30290 Offset: 0xF30290 VA: 0xF30290
	public bool get_IsValid() { }

	// RVA: 0xF302A0 Offset: 0xF302A0 VA: 0xF302A0
	public void .ctor(List.Enumerator<JSONNode> aArrayEnum) { }

	// RVA: 0xF302DC Offset: 0xF302DC VA: 0xF302DC
	public void .ctor(Dictionary.Enumerator<string, JSONNode> aDictEnum) { }

	// RVA: 0xF30318 Offset: 0xF30318 VA: 0xF30318
	public KeyValuePair<string, JSONNode> get_Current() { }

	// RVA: 0xF30320 Offset: 0xF30320 VA: 0xF30320
	public bool MoveNext() { }
}

// Namespace: 
