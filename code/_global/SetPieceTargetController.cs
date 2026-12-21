// namespace: (global)
// kind: class
// source: dump.cs lines 447847-447895

public class SetPieceTargetController : MonoBehaviour // TypeDefIndex: 8564
{
	// Fields
	public static SetPieceTargetController instance; // 0x0
	private v3d currentPosition; // 0x18
	private v3d targetPosition; // 0x20
	public Vector2 sensitivity; // 0x28
	public Vector2 verticalSensitivity; // 0x30
	[HideInInspector] // RVA: 0xE3E300 Offset: 0xE3E300 VA: 0xE3E300
	public Vector2 currentJoystickDirection; // 0x38
	private SeController seController; // 0x40
	private float pitchEdge; // 0x48
	private bool usingPitchTarget; // 0x4C
	private GameObject pitchTarget; // 0x50
	private GameObject goalTarget; // 0x58
	private bool vertical; // 0x60
	public SetPieceTargetController.TargetMode currentTargetMode; // 0x64

	// Properties
	public v3d SetPieceTargetPoint { get; }

	// Methods

	// RVA: 0x12202A4 Offset: 0x12202A4 VA: 0x12202A4
	public v3d get_SetPieceTargetPoint() { }

	// RVA: 0x12202AC Offset: 0x12202AC VA: 0x12202AC
	private void Awake() { }

	// RVA: 0x12204E4 Offset: 0x12204E4 VA: 0x12204E4
	private void Update() { }

	// RVA: 0x12205FC Offset: 0x12205FC VA: 0x12205FC
	public void SetTargetPosition(v3d pos) { }

	// RVA: 0x122082C Offset: 0x122082C VA: 0x122082C
	public void MoveTarget(v3d pos) { }

	// RVA: 0x12208CC Offset: 0x12208CC VA: 0x12208CC
	public void ShowTarget(v3d pos, SetPieceTargetController.TargetMode mode = 0) { }

	// RVA: 0x12204BC Offset: 0x12204BC VA: 0x12204BC
	public void HideTarget() { }

	// RVA: 0x12209C0 Offset: 0x12209C0 VA: 0x12209C0
	public void .ctor() { }
}

// Namespace: 
