// namespace: Obi
// kind: class
// source: dump.cs lines 407588-407682

public abstract class ObiColliderBase : MonoBehaviour // TypeDefIndex: 7533
{
	// Fields
	[SerializeProperty] // RVA: 0xE275A8 Offset: 0xE275A8 VA: 0xE275A8
	[SerializeField] // RVA: 0xE275A8 Offset: 0xE275A8 VA: 0xE275A8
	private ObiCollisionMaterial material; // 0x18
	[SerializeProperty] // RVA: 0xE275F4 Offset: 0xE275F4 VA: 0xE275F4
	[SerializeField] // RVA: 0xE275F4 Offset: 0xE275F4 VA: 0xE275F4
	private int phase; // 0x20
	[SerializeProperty] // RVA: 0xE27640 Offset: 0xE27640 VA: 0xE27640
	[SerializeField] // RVA: 0xE27640 Offset: 0xE27640 VA: 0xE27640
	private float thickness; // 0x24
	protected ObiColliderHandle shapeHandle; // 0x28
	protected IntPtr oniCollider; // 0x30
	protected ObiRigidbodyBase obiRigidbody; // 0x38
	protected bool wasUnityColliderEnabled; // 0x40
	protected bool dirty; // 0x41
	protected ObiShapeTracker tracker; // 0x48

	// Properties
	public ObiCollisionMaterial CollisionMaterial { get; set; }
	public int Phase { get; set; }
	public float Thickness { get; set; }
	public ObiShapeTracker Tracker { get; }
	public ObiColliderHandle Handle { get; }
	public IntPtr OniCollider { get; }
	public ObiRigidbodyBase Rigidbody { get; }

	// Methods

	// RVA: 0x19929B0 Offset: 0x19929B0 VA: 0x19929B0
	public void set_CollisionMaterial(ObiCollisionMaterial value) { }

	// RVA: 0x19929B8 Offset: 0x19929B8 VA: 0x19929B8
	public ObiCollisionMaterial get_CollisionMaterial() { }

	// RVA: 0x19929C0 Offset: 0x19929C0 VA: 0x19929C0
	public void set_Phase(int value) { }

	// RVA: 0x19929DC Offset: 0x19929DC VA: 0x19929DC
	public int get_Phase() { }

	// RVA: 0x19929E4 Offset: 0x19929E4 VA: 0x19929E4
	public void set_Thickness(float value) { }

	// RVA: 0x1992A74 Offset: 0x1992A74 VA: 0x1992A74
	public float get_Thickness() { }

	// RVA: 0x1992A7C Offset: 0x1992A7C VA: 0x1992A7C
	public ObiShapeTracker get_Tracker() { }

	// RVA: 0x1987794 Offset: 0x1987794 VA: 0x1987794
	public ObiColliderHandle get_Handle() { }

	// RVA: 0x1992A84 Offset: 0x1992A84 VA: 0x1992A84
	public IntPtr get_OniCollider() { }

	// RVA: 0x1992AEC Offset: 0x1992AEC VA: 0x1992AEC
	public ObiRigidbodyBase get_Rigidbody() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void CreateTracker();

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract Component GetUnityCollider(ref bool enabled);

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract void FindSourceCollider();

	// RVA: 0x1992AF4 Offset: 0x1992AF4 VA: 0x1992AF4
	protected void CreateRigidbody() { }

	// RVA: 0x1992CB0 Offset: 0x1992CB0 VA: 0x1992CB0
	private void OnTransformParentChanged() { }

	// RVA: 0x1991F20 Offset: 0x1991F20 VA: 0x1991F20
	protected void AddCollider() { }

	// RVA: 0x1991ED8 Offset: 0x1991ED8 VA: 0x1991ED8
	protected void RemoveCollider() { }

	// RVA: 0x1992FFC Offset: 0x1992FFC VA: 0x1992FFC
	public void UpdateIfNeeded() { }

	// RVA: 0x19930D4 Offset: 0x19930D4 VA: 0x19930D4
	private void OnEnable() { }

	// RVA: 0x19930E0 Offset: 0x19930E0 VA: 0x19930E0
	private void OnDisable() { }

	// RVA: 0x19925B0 Offset: 0x19925B0 VA: 0x19925B0
	protected void .ctor() { }
}

// Namespace: Obi
