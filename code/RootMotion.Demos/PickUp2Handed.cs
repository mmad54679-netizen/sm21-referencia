// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423995-424046

public abstract class PickUp2Handed : MonoBehaviour // TypeDefIndex: 7874
{
	// Fields
	[SerializeField] // RVA: 0xE2CAF0 Offset: 0xE2CAF0 VA: 0xE2CAF0
	private int GUIspace; // 0x18
	public InteractionSystem interactionSystem; // 0x20
	public InteractionObject obj; // 0x28
	public Transform pivot; // 0x30
	public Transform holdPoint; // 0x38
	public float pickUpTime; // 0x40
	private float holdWeight; // 0x44
	private float holdWeightVel; // 0x48
	private Vector3 pickUpPosition; // 0x4C
	private Quaternion pickUpRotation; // 0x58

	// Properties
	private bool holding { get; }

	// Methods

	// RVA: 0x1D31AF0 Offset: 0x1D31AF0 VA: 0x1D31AF0
	private void OnGUI() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void RotatePivot();

	// RVA: 0x1D31DD0 Offset: 0x1D31DD0 VA: 0x1D31DD0
	private void Start() { }

	// RVA: 0x1D31F38 Offset: 0x1D31F38 VA: 0x1D31F38
	private void OnPause(FullBodyBipedEffector effectorType, InteractionObject interactionObject) { }

	// RVA: 0x1D320B4 Offset: 0x1D320B4 VA: 0x1D320B4
	private void OnStart(FullBodyBipedEffector effectorType, InteractionObject interactionObject) { }

	// RVA: 0x1D32194 Offset: 0x1D32194 VA: 0x1D32194
	private void OnDrop(FullBodyBipedEffector effectorType, InteractionObject interactionObject) { }

	// RVA: 0x1D322C0 Offset: 0x1D322C0 VA: 0x1D322C0
	private void LateUpdate() { }

	// RVA: 0x1D31DB0 Offset: 0x1D31DB0 VA: 0x1D31DB0
	private bool get_holding() { }

	// RVA: 0x1D324D0 Offset: 0x1D324D0 VA: 0x1D324D0
	private void OnDestroy() { }

	// RVA: 0x1D32670 Offset: 0x1D32670 VA: 0x1D32670
	protected void .ctor() { }
}

// Namespace: RootMotion.Demos
