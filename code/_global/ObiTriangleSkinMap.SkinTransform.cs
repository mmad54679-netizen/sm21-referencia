// namespace: (global)
// kind: struct
// source: dump.cs lines 404075-404101

public struct ObiTriangleSkinMap.SkinTransform // TypeDefIndex: 7442
{
	// Fields
	public Vector3 position; // 0x0
	public Quaternion rotation; // 0xC
	public Vector3 scale; // 0x1C

	// Methods

	// RVA: 0xF566EC Offset: 0xF566EC VA: 0xF566EC
	public void .ctor(Vector3 position, Quaternion rotation, Vector3 scale) { }

	// RVA: 0xF56710 Offset: 0xF56710 VA: 0xF56710
	public void .ctor(Transform transform) { }

	// RVA: 0xF56718 Offset: 0xF56718 VA: 0xF56718
	public void Apply(Transform transform) { }

	// RVA: 0xF56720 Offset: 0xF56720 VA: 0xF56720
	public Matrix4x4 GetMatrix4X4() { }

	// RVA: 0xF56728 Offset: 0xF56728 VA: 0xF56728
	public void Reset() { }
}

// Namespace: 
[Serializable]
