// namespace: UnityEngine.AI
// kind: class
// source: dump.cs lines 292821-292869

public sealed class NavMeshPath // TypeDefIndex: 4619
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	internal Vector3[] m_Corners; // 0x18

	// Properties
	public Vector3[] corners { get; }
	public NavMeshPathStatus status { get; }

	// Methods

	// RVA: 0x2BCF9E8 Offset: 0x2BCF9E8 VA: 0x2BCF9E8
	public void .ctor() { }

	// RVA: 0x2BCFA68 Offset: 0x2BCFA68 VA: 0x2BCFA68 Slot: 1
	protected override void Finalize() { }

	[FreeFunctionAttribute] // RVA: 0xDD9CE8 Offset: 0xDD9CE8 VA: 0xDD9CE8
	// RVA: 0x2BCFA34 Offset: 0x2BCFA34 VA: 0x2BCFA34
	private static IntPtr InitializeNavMeshPath() { }

	[FreeFunctionAttribute] // RVA: 0xDD9D20 Offset: 0xDD9D20 VA: 0xDD9D20
	// RVA: 0x2BCFB2C Offset: 0x2BCFB2C VA: 0x2BCFB2C
	private static void DestroyNavMeshPath(IntPtr ptr) { }

	[FreeFunctionAttribute] // RVA: 0xDD9D64 Offset: 0xDD9D64 VA: 0xDD9D64
	// RVA: 0x2BCFB6C Offset: 0x2BCFB6C VA: 0x2BCFB6C
	private Vector3[] CalculateCornersInternal() { }

	[FreeFunctionAttribute] // RVA: 0xDD9DA8 Offset: 0xDD9DA8 VA: 0xDD9DA8
	// RVA: 0x2BCFBAC Offset: 0x2BCFBAC VA: 0x2BCFBAC
	private void ClearCornersInternal() { }

	// RVA: 0x2BCF788 Offset: 0x2BCF788 VA: 0x2BCF788
	public void ClearCorners() { }

	// RVA: 0x2BCFBEC Offset: 0x2BCFBEC VA: 0x2BCFBEC
	private void CalculateCorners() { }

	// RVA: 0x2BCFC40 Offset: 0x2BCFC40 VA: 0x2BCFC40
	public Vector3[] get_corners() { }

	// RVA: 0x2BCFC90 Offset: 0x2BCFC90 VA: 0x2BCFC90
	public NavMeshPathStatus get_status() { }
}

// Namespace: UnityEngine.AI
[MovedFromAttribute] // RVA: 0xDD9C04 Offset: 0xDD9C04 VA: 0xDD9C04
