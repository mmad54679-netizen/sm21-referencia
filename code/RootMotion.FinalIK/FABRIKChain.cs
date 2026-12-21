// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427008-427039

public class FABRIKChain // TypeDefIndex: 7952
{
	// Fields
	public FABRIK ik; // 0x10
	[RangeAttribute] // RVA: 0xE2E374 Offset: 0xE2E374 VA: 0xE2E374
	public float pull; // 0x18
	[RangeAttribute] // RVA: 0xE2E38C Offset: 0xE2E38C VA: 0xE2E38C
	public float pin; // 0x1C
	public int[] children; // 0x20

	// Methods

	// RVA: 0x2343AB8 Offset: 0x2343AB8 VA: 0x2343AB8
	public bool IsValid(ref string message) { }

	// RVA: 0x2343B80 Offset: 0x2343B80 VA: 0x2343B80
	public void Initiate() { }

	// RVA: 0x2343BA0 Offset: 0x2343BA0 VA: 0x2343BA0
	public void Stage1(FABRIKChain[] chain) { }

	// RVA: 0x2343F70 Offset: 0x2343F70 VA: 0x2343F70
	public void Stage2(Vector3 rootPosition, FABRIKChain[] chain) { }

	// RVA: 0x2343C74 Offset: 0x2343C74 VA: 0x2343C74
	private Vector3 GetCentroid(FABRIKChain[] chain) { }

	// RVA: 0x2344068 Offset: 0x2344068 VA: 0x2344068
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
