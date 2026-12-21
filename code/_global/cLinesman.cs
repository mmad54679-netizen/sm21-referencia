// namespace: (global)
// kind: class
// source: dump.cs lines 452819-452923

public class cLinesman : cPerson // TypeDefIndex: 8687
{
	// Fields
	private List<cStoppage>[] stoppages; // 0xD8
	public SeController.PlayerVisuals currentVisual; // 0xE0
	public float acceleration; // 0xE8
	public bool isOnLeftOfPitch; // 0xEC
	public int lineState; // 0xF0
	public float lastRot; // 0xF4
	public Vector3 velocityThisFrame; // 0xF8
	public Vector3 velocityLastFrame; // 0x104
	public v3d currentPitchPos; // 0x110
	private Vector3 posLastFrame; // 0x118
	private Vector3 posThisFrame; // 0x124
	private Vector3 playerVelocityVector; // 0x130
	public float speed; // 0x13C
	public float velocity; // 0x140
	public float rotationThisFrame; // 0x144
	public float rotation; // 0x148
	public float rotationChange; // 0x14C
	private Vector3 localRot; // 0x150
	private float rotationFromVelThisFrame; // 0x15C
	private float rotationToBallThisFrame; // 0x160
	private cLinesman.PatrolArea currentPatrol; // 0x164
	private cTeam patrolTeam; // 0x168
	private int endSpeed; // 0x170
	public int statsCount; // 0x174
	public bool dumped; // 0x178

	// Methods

	// RVA: 0x14B988C Offset: 0x14B988C VA: 0x14B988C
	public void .ctor(cSoccerEngine soccerEngine) { }

	// RVA: 0x14B9B5C Offset: 0x14B9B5C VA: 0x14B9B5C
	public void initState() { }

	// RVA: 0x14B9D14 Offset: 0x14B9D14 VA: 0x14B9D14
	public v3d getKickoffPosition() { }

	// RVA: 0x14B9DBC Offset: 0x14B9DBC VA: 0x14B9DBC
	public cLinesmanState saveState(cLinesmanState oldState) { }

	// RVA: 0x14B9E44 Offset: 0x14B9E44 VA: 0x14B9E44
	public void loadState(cLinesmanState state) { }

	// RVA: 0x14B9E58 Offset: 0x14B9E58 VA: 0x14B9E58 Slot: 4
	public override void update(float liveTime, cPersonEvent ev) { }

	// RVA: 0x14BA3D4 Offset: 0x14BA3D4 VA: 0x14BA3D4
	public float testMovex() { }

	// RVA: 0x14BA4B0 Offset: 0x14BA4B0 VA: 0x14BA4B0 Slot: 10
	public override void alert(alerts type, float liveTime) { }

	// RVA: 0x14B9F1C Offset: 0x14B9F1C VA: 0x14B9F1C
	public float linesmanRunState() { }

	// RVA: 0x14BA958 Offset: 0x14BA958 VA: 0x14BA958
	public void debugDumpStats(string idx = "") { }

	// RVA: 0x14BA578 Offset: 0x14BA578 VA: 0x14BA578
	private bool CheckIfNeededForThrow() { }

	// RVA: 0x14BAAA0 Offset: 0x14BAAA0 VA: 0x14BAAA0
	public v3d getLastManPos(cTeam followingTeam, float interval) { }

	// RVA: 0x14BA7CC Offset: 0x14BA7CC VA: 0x14BA7CC
	public float followPlay() { }

	// RVA: 0x14BA70C Offset: 0x14BA70C VA: 0x14BA70C
	public float MoveToThrowInLocation() { }

	// RVA: 0x14BACA8 Offset: 0x14BACA8 VA: 0x14BACA8
	public float runToLinePos(v3d foulPos, float dist = 0) { }

	// RVA: 0x14BADE8 Offset: 0x14BADE8 VA: 0x14BADE8
	public void setRefState(int state) { }

	// RVA: 0x14B9DA0 Offset: 0x14B9DA0 VA: 0x14B9DA0
	public float GetLinesmanYPosition() { }

	// RVA: 0x14B9C20 Offset: 0x14B9C20 VA: 0x14B9C20
	public cTeam GetTeamToFollow() { }

	// RVA: 0x14BAA8C Offset: 0x14BAA8C VA: 0x14BAA8C
	public bool isLeftPatrol() { }

	// RVA: 0x14BAA7C Offset: 0x14BAA7C VA: 0x14BAA7C
	public bool isTopPatrol() { }

	// RVA: 0x14BADF0 Offset: 0x14BADF0 VA: 0x14BADF0
	public v3d getPlayerApproachPos(v3d vPlayerPos) { }

	// RVA: 0x14BAEC0 Offset: 0x14BAEC0 VA: 0x14BAEC0
	public float oldGetRotation(float time) { }

	// RVA: 0x14BAF38 Offset: 0x14BAF38 VA: 0x14BAF38
	public float getRotationToFacePitch(float time) { }

	// RVA: 0x14BAF54 Offset: 0x14BAF54 VA: 0x14BAF54
	public void UpdateSpeedAndRotation(float liveTime, float interval) { }
}

// Namespace: 
