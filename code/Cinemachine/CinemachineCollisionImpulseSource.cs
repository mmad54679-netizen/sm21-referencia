// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360423-360479

public class CinemachineCollisionImpulseSource : CinemachineImpulseSource // TypeDefIndex: 6267
{
	// Fields
	[HeaderAttribute] // RVA: 0xE0B2B0 Offset: 0xE0B2B0 VA: 0xE0B2B0
	[TooltipAttribute] // RVA: 0xE0B2B0 Offset: 0xE0B2B0 VA: 0xE0B2B0
	public LayerMask m_LayerMask; // 0x20
	[TagFieldAttribute] // RVA: 0xE0B310 Offset: 0xE0B310 VA: 0xE0B310
	[TooltipAttribute] // RVA: 0xE0B310 Offset: 0xE0B310 VA: 0xE0B310
	public string m_IgnoreTag; // 0x28
	[HeaderAttribute] // RVA: 0xE0B35C Offset: 0xE0B35C VA: 0xE0B35C
	[TooltipAttribute] // RVA: 0xE0B35C Offset: 0xE0B35C VA: 0xE0B35C
	public bool m_UseImpactDirection; // 0x30
	[TooltipAttribute] // RVA: 0xE0B3BC Offset: 0xE0B3BC VA: 0xE0B3BC
	public bool m_ScaleImpactWithMass; // 0x31
	[TooltipAttribute] // RVA: 0xE0B3F4 Offset: 0xE0B3F4 VA: 0xE0B3F4
	public bool m_ScaleImpactWithSpeed; // 0x32
	private Rigidbody mRigidBody; // 0x38
	private Rigidbody2D mRigidBody2D; // 0x40

	// Methods

	// RVA: 0x228BBC8 Offset: 0x228BBC8 VA: 0x228BBC8
	private void Start() { }

	// RVA: 0x228BC38 Offset: 0x228BC38 VA: 0x228BC38
	private void OnEnable() { }

	// RVA: 0x228BC3C Offset: 0x228BC3C VA: 0x228BC3C
	private void OnCollisionEnter(Collision c) { }

	// RVA: 0x228BEAC Offset: 0x228BEAC VA: 0x228BEAC
	private void OnTriggerEnter(Collider c) { }

	// RVA: 0x228BF28 Offset: 0x228BF28 VA: 0x228BF28
	private float GetMassAndVelocity(Collider other, ref Vector3 vel) { }

	// RVA: 0x228BC90 Offset: 0x228BC90 VA: 0x228BC90
	private void GenerateImpactEvent(Collider other, Vector3 vel) { }

	// RVA: 0x228C1D4 Offset: 0x228C1D4 VA: 0x228C1D4
	private void OnCollisionEnter2D(Collision2D c) { }

	// RVA: 0x228C4A8 Offset: 0x228C4A8 VA: 0x228C4A8
	private void OnTriggerEnter2D(Collider2D c) { }

	// RVA: 0x228C524 Offset: 0x228C524 VA: 0x228C524
	private float GetMassAndVelocity2D(Collider2D other2d, ref Vector3 vel) { }

	// RVA: 0x228C28C Offset: 0x228C28C VA: 0x228C28C
	private void GenerateImpactEvent2D(Collider2D other2d, Vector3 vel) { }

	// RVA: 0x228C810 Offset: 0x228C810 VA: 0x228C810
	public void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE064C4 Offset: 0xE064C4 VA: 0xE064C4
