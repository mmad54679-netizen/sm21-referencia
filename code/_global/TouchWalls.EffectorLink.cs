// namespace: (global)
// kind: class
// source: dump.cs lines 424264-424318

public class TouchWalls.EffectorLink // TypeDefIndex: 7884
{
	// Fields
	public bool enabled; // 0x10
	public FullBodyBipedEffector effectorType; // 0x14
	public InteractionObject interactionObject; // 0x18
	public Transform spherecastFrom; // 0x20
	public float spherecastRadius; // 0x28
	public float minDistance; // 0x2C
	public LayerMask touchLayers; // 0x30
	public float lerpSpeed; // 0x34
	public float minSwitchTime; // 0x38
	public float releaseDistance; // 0x3C
	public bool sliding; // 0x40
	private Vector3 raycastDirectionLocal; // 0x44
	private float raycastDistance; // 0x50
	private bool inTouch; // 0x54
	private RaycastHit hit; // 0x58
	private Vector3 targetPosition; // 0x84
	private Quaternion targetRotation; // 0x90
	private bool initiated; // 0xA0
	private float nextSwitchTime; // 0xA4
	private float speedF; // 0xA8

	// Methods

	// RVA: 0x1D35480 Offset: 0x1D35480 VA: 0x1D35480
	public void Initiate(InteractionSystem interactionSystem) { }

	// RVA: 0x1D36108 Offset: 0x1D36108 VA: 0x1D36108
	private bool FindWalls(Vector3 direction) { }

	// RVA: 0x1D357C0 Offset: 0x1D357C0 VA: 0x1D357C0
	public void Update(InteractionSystem interactionSystem) { }

	// RVA: 0x1D361F0 Offset: 0x1D361F0 VA: 0x1D361F0
	private void StopTouch(InteractionSystem interactionSystem) { }

	// RVA: 0x1D3638C Offset: 0x1D3638C VA: 0x1D3638C
	private void OnInteractionStart(FullBodyBipedEffector effectorType, InteractionObject interactionObject) { }

	// RVA: 0x1D36428 Offset: 0x1D36428 VA: 0x1D36428
	private void OnInteractionResume(FullBodyBipedEffector effectorType, InteractionObject interactionObject) { }

	// RVA: 0x1D364C0 Offset: 0x1D364C0 VA: 0x1D364C0
	private void OnInteractionStop(FullBodyBipedEffector effectorType, InteractionObject interactionObject) { }

	// RVA: 0x1D35FA0 Offset: 0x1D35FA0 VA: 0x1D35FA0
	public void Destroy(InteractionSystem interactionSystem) { }

	// RVA: 0x1D36558 Offset: 0x1D36558 VA: 0x1D36558
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
