// namespace: (global)
// kind: class
// source: dump.cs lines 454361-454541

public class cPerson // TypeDefIndex: 8741
{
	// Fields
	private cMatchList indyList; // 0x10
	public runStates runState; // 0x18
	public personTypes personType; // 0x1C
	public static int collisionCount; // 0x0
	public cPersonCollisionInfo collisionInfo; // 0x20
	public int debugRotFlags; // 0x28
	public cNewRun newRun; // 0x30
	public cNewRot newRot; // 0x38
	public cRun run; // 0x40
	public cRot rot; // 0x48
	public cMatch match; // 0x50
	public v3d startPosition; // 0x58
	public v3d startVelocity; // 0x60
	public v3d livePosition; // 0x68
	private bool moved; // 0x70
	public cRun oldRun; // 0x78
	public bool runFromFormation; // 0x80
	public float maxiAccel; // 0x84
	public float maxiSpeed; // 0x88
	public float tempInterceptDist; // 0x8C
	public float effort; // 0x90
	public float walkSpeed; // 0x94
	public float jogSpeed; // 0x98
	public float sprintSpeed; // 0x9C
	public float walkRange; // 0xA0
	public float jogRange; // 0xA4
	public cPerson.RotationData currRotationData; // 0xA8
	public cPerson.RotationData prevRotationData; // 0xB0
	public bool debugPositionHack; // 0xB8
	public v3d debugPositionHackPos; // 0xC0
	public v3d debugPrevPositionHackPos; // 0xC8
	private v3d interceptDiff; // 0xD0

	// Methods

	// RVA: 0x1110314 Offset: 0x1110314 VA: 0x1110314
	public void .ctor() { }

	// RVA: 0x11183F0 Offset: 0x11183F0 VA: 0x11183F0 Slot: 4
	public virtual void update(float time, cPersonEvent ev) { }

	// RVA: 0x11183F4 Offset: 0x11183F4 VA: 0x11183F4
	public cPersonState saveState() { }

	// RVA: 0x11184BC Offset: 0x11184BC VA: 0x11184BC
	public void loadState(cPersonState state) { }

	// RVA: 0x11185B8 Offset: 0x11185B8 VA: 0x11185B8 Slot: 5
	public virtual v3d getVelocity(float interval = 0) { }

	// RVA: 0x11185D4 Offset: 0x11185D4 VA: 0x11185D4 Slot: 6
	public virtual v3d getPosition(float interval = 0) { }

	// RVA: 0x11185F0 Offset: 0x11185F0 VA: 0x11185F0 Slot: 7
	public virtual float getRotation(float interval = 0) { }

	// RVA: 0x111860C Offset: 0x111860C VA: 0x111860C
	public void setRun(cRun run) { }

	// RVA: 0x1118634 Offset: 0x1118634 VA: 0x1118634
	public void removeRun() { }

	// RVA: 0x111864C Offset: 0x111864C VA: 0x111864C
	public bool hasRun() { }

	// RVA: 0x1118654 Offset: 0x1118654 VA: 0x1118654
	public float appendRun(v3d v, int transition = 0, float exactSpeed = 9, float time = 0, float stopAtEnd = 0, float accelMul = 1) { }

	// RVA: 0x1119024 Offset: 0x1119024 VA: 0x1119024
	public cRun avoidGoal(cGoal goal, v3d start, v3d end, float speed) { }

	// RVA: 0x11188C0 Offset: 0x11188C0 VA: 0x11188C0
	public float move(v3d v, int transition = 0, float exactSpeed = 9, float time = 0, float stopAtEnd = 0, float accelMul = 1) { }

	// RVA: 0x11197F0 Offset: 0x11197F0 VA: 0x11197F0
	public bool interceptPoint(v3d ballPos, float t, float tolerance, float interval = 0, v3d pos, v3d vel) { }

	// RVA: 0x1119B00 Offset: 0x1119B00 VA: 0x1119B00
	public bool interceptPointNew(v3d ballPos, float t, float tolerance, float interval = 0, v3d pos, v3d vel) { }

	// RVA: 0x1119D94 Offset: 0x1119D94 VA: 0x1119D94
	public float moveTo(v3d pos, float topSpeed = 9) { }

	// RVA: 0x1119E78 Offset: 0x1119E78 VA: 0x1119E78
	public float moveToX(v3d pos, float endSpeed = 0, float topSpeed = 9) { }

	// RVA: 0x1119F44 Offset: 0x1119F44 VA: 0x1119F44
	public float moveToTime(v3d pos, float time) { }

	// RVA: 0x111A058 Offset: 0x111A058 VA: 0x111A058
	public float runToPos(v3d endPos, float speed = 0, float dist = 0) { }

	// RVA: 0x1119E58 Offset: 0x1119E58 VA: 0x1119E58
	public void updateEffort(float speed) { }

	// RVA: 0x111A270 Offset: 0x111A270 VA: 0x111A270
	public float headFor(v3d pos, float interval, float speed = 0) { }

	// RVA: 0x111A2E0 Offset: 0x111A2E0 VA: 0x111A2E0
	public float standAt() { }

	// RVA: 0x111A2E8 Offset: 0x111A2E8 VA: 0x111A2E8
	public float moveAndRotate(v3d v, int transition = 0, float exactSpeed = 9, float time = 0, float stopAtEnd = 0, float accelMul = 1) { }

	// RVA: 0x111A3D4 Offset: 0x111A3D4 VA: 0x111A3D4
	public float getRunEndTime() { }

	// RVA: 0x111A3EC Offset: 0x111A3EC VA: 0x111A3EC
	public float standStill() { }

	// RVA: 0x111A494 Offset: 0x111A494 VA: 0x111A494
	public float leavePitch(string type, int dirIndex = 0) { }

	// RVA: 0x111A64C Offset: 0x111A64C VA: 0x111A64C Slot: 8
	public virtual bool isPOB() { }

	// RVA: 0x111A654 Offset: 0x111A654 VA: 0x111A654 Slot: 9
	public virtual bool isNextPOB() { }

	// RVA: 0x111A65C Offset: 0x111A65C VA: 0x111A65C
	public float getRotationToFaceBall(float time, bool updateRotType = True) { }

	// RVA: 0x111A7B0 Offset: 0x111A7B0 VA: 0x111A7B0
	public float getRotationFromVel(float time) { }

	// RVA: 0x111A8E4 Offset: 0x111A8E4 VA: 0x111A8E4
	public float getRotationToFacePlayer(cPerson player, float time) { }

	// RVA: 0x1110A34 Offset: 0x1110A34 VA: 0x1110A34
	public void syncToLiveTime(float liveTime) { }

	// RVA: 0x111A9FC Offset: 0x111A9FC VA: 0x111A9FC
	public v3d getBallPos(float time) { }

	// RVA: 0x111AA28 Offset: 0x111AA28 VA: 0x111AA28
	public v3d getBallVel(float time) { }

	// RVA: 0x111AA34 Offset: 0x111AA34 VA: 0x111AA34 Slot: 10
	public virtual void alert(alerts type, float liveTime) { }

	// RVA: 0x111AA38 Offset: 0x111AA38 VA: 0x111AA38
	public static void sendAlert(alerts type, float liveTime) { }

	// RVA: 0x111AB18 Offset: 0x111AB18 VA: 0x111AB18
	public static void syncPersonsToTime(float liveTime) { }

	// RVA: 0x111ACA0 Offset: 0x111ACA0 VA: 0x111ACA0
	public void playerMoved(bool val) { }

	// RVA: 0x1118788 Offset: 0x1118788 VA: 0x1118788
	public bool isIndependent(float time = 0) { }

	// RVA: 0x11187A4 Offset: 0x11187A4 VA: 0x11187A4
	public indyTypes getIndyType(float time = 0) { }

	// RVA: 0x111ACAC Offset: 0x111ACAC VA: 0x111ACAC
	public void setIndependent(indyTypes type, float start = 0, float end = 0) { }

	// RVA: 0x111AE70 Offset: 0x111AE70 VA: 0x111AE70
	public void purifyIndependent(float time) { }

	// RVA: 0x111AF30 Offset: 0x111AF30 VA: 0x111AF30
	public void syncToState() { }

	// RVA: 0x1118844 Offset: 0x1118844 VA: 0x1118844
	public void debugTag() { }

	// RVA: 0x111B014 Offset: 0x111B014 VA: 0x111B014 Slot: 11
	public virtual int getPlayerNum() { }

	// RVA: 0x111B01C Offset: 0x111B01C VA: 0x111B01C Slot: 12
	public virtual cTeam getTeam() { }

	// RVA: 0x111B088 Offset: 0x111B088 VA: 0x111B088
	private static void .cctor() { }
}

// Namespace: 
