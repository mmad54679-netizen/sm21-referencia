// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425473-425503

public class Constraints // TypeDefIndex: 7921
{
	// Fields
	public Transform transform; // 0x10
	public Transform target; // 0x18
	public Vector3 positionOffset; // 0x20
	public Vector3 position; // 0x2C
	[RangeAttribute] // RVA: 0xE2D488 Offset: 0xE2D488 VA: 0xE2D488
	public float positionWeight; // 0x38
	public Vector3 rotationOffset; // 0x3C
	public Vector3 rotation; // 0x48
	[RangeAttribute] // RVA: 0xE2D4A0 Offset: 0xE2D4A0 VA: 0xE2D4A0
	public float rotationWeight; // 0x54

	// Methods

	// RVA: 0x23434EC Offset: 0x23434EC VA: 0x23434EC
	public bool IsValid() { }

	// RVA: 0x234355C Offset: 0x234355C VA: 0x234355C
	public void Initiate(Transform transform) { }

	// RVA: 0x23435B0 Offset: 0x23435B0 VA: 0x23435B0
	public void Update() { }

	// RVA: 0x2343910 Offset: 0x2343910 VA: 0x2343910
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
