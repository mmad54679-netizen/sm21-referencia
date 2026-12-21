// namespace: Obi
// kind: struct
// source: dump.cs lines 408533-408549

public struct AffineTransform // TypeDefIndex: 7566
{
	// Fields
	public Vector4 translation; // 0x0
	public Vector4 scale; // 0x10
	public Quaternion rotation; // 0x20

	// Methods

	// RVA: 0xF46680 Offset: 0xF46680 VA: 0xF46680
	public void .ctor(Vector4 translation, Quaternion rotation, Vector4 scale) { }

	// RVA: 0xF46690 Offset: 0xF46690 VA: 0xF46690
	public void FromTransform(Transform source, bool is2D = False) { }
}

// Namespace: Obi
