// namespace: Obi
// kind: class
// source: dump.cs lines 407509-407555

public class ObiCollider : ObiColliderBase // TypeDefIndex: 7531
{
	// Fields
	[SerializeProperty] // RVA: 0xE27474 Offset: 0xE27474 VA: 0xE27474
	[SerializeField] // RVA: 0xE27474 Offset: 0xE27474 VA: 0xE27474
	private Collider sourceCollider; // 0x50
	[SerializeProperty] // RVA: 0xE274C0 Offset: 0xE274C0 VA: 0xE274C0
	[SerializeField] // RVA: 0xE274C0 Offset: 0xE274C0 VA: 0xE274C0
	private bool useDistanceFields; // 0x58
	[Indent] // RVA: 0xE2750C Offset: 0xE2750C VA: 0xE2750C
	[VisibleIf] // RVA: 0xE2750C Offset: 0xE2750C VA: 0xE2750C
	public ObiDistanceField distanceField; // 0x60

	// Properties
	public Collider SourceCollider { get; set; }
	public bool UseDistanceFields { get; set; }

	// Methods

	// RVA: 0x1991DB0 Offset: 0x1991DB0 VA: 0x1991DB0
	public void set_SourceCollider(Collider value) { }

	// RVA: 0x1992008 Offset: 0x1992008 VA: 0x1992008
	public Collider get_SourceCollider() { }

	// RVA: 0x1992010 Offset: 0x1992010 VA: 0x1992010
	public void set_UseDistanceFields(bool value) { }

	// RVA: 0x199203C Offset: 0x199203C VA: 0x199203C
	public bool get_UseDistanceFields() { }

	// RVA: 0x1992044 Offset: 0x1992044 VA: 0x1992044 Slot: 4
	protected override void CreateTracker() { }

	// RVA: 0x1992458 Offset: 0x1992458 VA: 0x1992458 Slot: 5
	protected override Component GetUnityCollider(ref bool enabled) { }

	// RVA: 0x19924FC Offset: 0x19924FC VA: 0x19924FC Slot: 6
	protected override void FindSourceCollider() { }

	// RVA: 0x19925A0 Offset: 0x19925A0 VA: 0x19925A0
	public void .ctor() { }
}

// Namespace: Obi
[ExecuteInEditMode] // RVA: 0xE25BFC Offset: 0xE25BFC VA: 0xE25BFC
[RequireComponent] // RVA: 0xE25BFC Offset: 0xE25BFC VA: 0xE25BFC
