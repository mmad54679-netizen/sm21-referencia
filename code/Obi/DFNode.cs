// namespace: Obi
// kind: struct
// source: dump.cs lines 408471-408497

public struct DFNode // TypeDefIndex: 7564
{
	// Fields
	public Vector4 distancesA; // 0x0
	public Vector4 distancesB; // 0x10
	public Vector4 center; // 0x20
	public int firstChild; // 0x30
	private int pad0; // 0x34
	private int pad1; // 0x38
	private int pad2; // 0x3C

	// Methods

	// RVA: 0xF466E4 Offset: 0xF466E4 VA: 0xF466E4
	public void .ctor(Vector4 center) { }

	// RVA: 0xF466EC Offset: 0xF466EC VA: 0xF466EC
	public float Sample(Vector3 position) { }

	// RVA: 0xF466F4 Offset: 0xF466F4 VA: 0xF466F4
	public Vector3 GetNormalizedPos(Vector3 position) { }

	// RVA: 0xF466FC Offset: 0xF466FC VA: 0xF466FC
	public int GetOctant(Vector3 position) { }
}

// Namespace: Obi
