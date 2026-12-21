// namespace: (global)
// kind: class
// source: dump.cs lines 454681-454743

public class cPhysio : cPerson // TypeDefIndex: 8749
{
	// Fields
	public int physioState; // 0xD8
	public SeController.PlayerVisuals currentVisual; // 0xE0
	public Vector3 velocityThisFrame; // 0xE8
	public Vector3 velocityLastFrame; // 0xF4
	public float lastRot; // 0x100
	public float speedThisFrame; // 0x104
	public v3d currentPitchPos; // 0x108
	private Vector3 posLastFrame; // 0x110
	private Vector3 posThisFrame; // 0x11C
	private Vector3 playerVelocityVector; // 0x128
	public float speed; // 0x134
	public float velocity; // 0x138
	public float rotationThisFrame; // 0x13C
	public float rotation; // 0x140
	public float rotationChange; // 0x144
	public float strafeValue; // 0x148
	public float turnVelocity; // 0x14C
	private Vector3 localRot; // 0x150
	private float rotationFromVelThisFrame; // 0x15C
	private float rotationToBallThisFrame; // 0x160
	private float turnAmountNormalised; // 0x164
	private bool turnRight; // 0x168

	// Methods

	// RVA: 0x111B20C Offset: 0x111B20C VA: 0x111B20C
	public void .ctor(cSoccerEngine soccerEngine) { }

	// RVA: 0x111B380 Offset: 0x111B380 VA: 0x111B380
	public void initState() { }

	// RVA: 0x111B410 Offset: 0x111B410 VA: 0x111B410
	public cPhysioState saveState(cPhysioState oldState) { }

	// RVA: 0x111B498 Offset: 0x111B498 VA: 0x111B498
	public void loadState(cPhysioState state) { }

	// RVA: 0x111B4AC Offset: 0x111B4AC VA: 0x111B4AC Slot: 4
	public override void update(float liveTime, cPersonEvent ev) { }

	// RVA: 0x111B5A8 Offset: 0x111B5A8 VA: 0x111B5A8
	public bool physioInPlay() { }

	// RVA: 0x111B63C Offset: 0x111B63C VA: 0x111B63C
	public void setPhysioState(int physioState) { }

	// RVA: 0x111B56C Offset: 0x111B56C VA: 0x111B56C
	public float physioRunState() { }

	// RVA: 0x111B644 Offset: 0x111B644 VA: 0x111B644
	public float runToFoulPos(v3d foulPos) { }

	// RVA: 0x111B7F8 Offset: 0x111B7F8 VA: 0x111B7F8
	public float oldGetRotation(float time) { }

	// RVA: 0x111B9CC Offset: 0x111B9CC VA: 0x111B9CC
	public void UpdateSpeedAndRotation(float liveTime, float interval) { }
}

// Namespace: 
