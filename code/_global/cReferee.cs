// namespace: (global)
// kind: class
// source: dump.cs lines 455255-455342

public class cReferee : cPerson // TypeDefIndex: 8776
{
	// Fields
	private List<cStoppage>[] stoppages; // 0xD8
	public cSoccerEngine soccerEngine; // 0xE0
	public SeController.PlayerVisuals currentVisual; // 0xE8
	public float acceleration; // 0xF0
	public int refState; // 0xF4
	public float lastRot; // 0xF8
	public Vector3 velocityThisFrame; // 0xFC
	public Vector3 velocityLastFrame; // 0x108
	public v3d currentPitchPos; // 0x118
	private Vector3 posLastFrame; // 0x120
	private Vector3 posThisFrame; // 0x12C
	private Vector3 playerVelocityVector; // 0x138
	public float speed; // 0x144
	public float velocity; // 0x148
	public float rotationThisFrame; // 0x14C
	public float rotation; // 0x150
	public float rotationChange; // 0x154
	private Vector3 localRot; // 0x158
	private float rotationToBallThisFrame; // 0x164
	private bool lookingAtPlayer; // 0x168

	// Methods

	// RVA: 0x1090AA4 Offset: 0x1090AA4 VA: 0x1090AA4
	public void .ctor(cSoccerEngine soccerEngine) { }

	// RVA: 0x1090DA8 Offset: 0x1090DA8 VA: 0x1090DA8
	public void initState() { }

	// RVA: 0x109106C Offset: 0x109106C VA: 0x109106C
	public cRefState saveState(cRefState oldState) { }

	// RVA: 0x10910FC Offset: 0x10910FC VA: 0x10910FC
	public void loadState(cRefState state) { }

	// RVA: 0x1091148 Offset: 0x1091148 VA: 0x1091148 Slot: 4
	public override void update(float liveTime, cPersonEvent ev) { }

	// RVA: 0x1091748 Offset: 0x1091748 VA: 0x1091748 Slot: 10
	public override void alert(alerts type, float liveTime) { }

	// RVA: 0x10911A8 Offset: 0x10911A8 VA: 0x10911A8
	public float refRunState() { }

	// RVA: 0x1091C0C Offset: 0x1091C0C VA: 0x1091C0C
	public v3d getDiagPos(cTeam teamInPlay, v3d ballPos) { }

	// RVA: 0x1091AC4 Offset: 0x1091AC4 VA: 0x1091AC4
	public float followPlay() { }

	// RVA: 0x10918CC Offset: 0x10918CC VA: 0x10918CC
	public float runToFreeKickPos() { }

	// RVA: 0x1090EE0 Offset: 0x1090EE0 VA: 0x1090EE0
	public void resetStoppage() { }

	// RVA: 0x1091E3C Offset: 0x1091E3C VA: 0x1091E3C
	public void recordStoppage(float t, float len, int period = 0) { }

	// RVA: 0x1091F34 Offset: 0x1091F34 VA: 0x1091F34
	public float getStoppageTime(float t, int period = 0) { }

	// RVA: 0x1092048 Offset: 0x1092048 VA: 0x1092048
	public float getStoppageMinutes(float t, int period = 0) { }

	// RVA: 0x109216C Offset: 0x109216C VA: 0x109216C
	public void setRefState(int state) { }

	// RVA: 0x1092174 Offset: 0x1092174 VA: 0x1092174
	public v3d getPlayerApproachPos(v3d vPlayerPos) { }

	// RVA: 0x1092244 Offset: 0x1092244 VA: 0x1092244
	public static cFoulResult checkForFoul(cSoccerEngine soccerEngine, tackleTypes tackleType, cPlayer tackledPlayer, cPlayer interceptPlayer, float time, List<float> tacklerYCs) { }

	// RVA: 0x1092B3C Offset: 0x1092B3C VA: 0x1092B3C
	public float setRotation(float time) { }

	// RVA: 0x1092E2C Offset: 0x1092E2C VA: 0x1092E2C
	public float oldGetRotation(float time) { }

	// RVA: 0x1093154 Offset: 0x1093154 VA: 0x1093154
	public void UpdateSpeedAndRotation(float liveTime, float interval) { }
}

// Namespace: 
