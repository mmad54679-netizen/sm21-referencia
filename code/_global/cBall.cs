// namespace: (global)
// kind: class
// source: dump.cs lines 450501-450570

public class cBall // TypeDefIndex: 8619
{
	// Fields
	public cMatch match; // 0x10
	private List<p3d> sections; // 0x18
	public p3d currentP3d; // 0x20
	public float kickTime; // 0x28
	public v3d[] posList; // 0x30
	public int posListLength; // 0x38
	public cPlayer player; // 0x40
	public v3d angVel; // 0x48
	public v3d currentPos; // 0x50
	public v3d startPosition; // 0x58
	public v3d stateEndPosition; // 0x60

	// Methods

	// RVA: 0x15DA7E0 Offset: 0x15DA7E0 VA: 0x15DA7E0
	public void .ctor(cMatch match) { }

	// RVA: 0x15DA9E8 Offset: 0x15DA9E8 VA: 0x15DA9E8
	public void initState() { }

	// RVA: 0x15DAB30 Offset: 0x15DAB30 VA: 0x15DAB30
	public float getStartTime() { }

	// RVA: 0x15DAB38 Offset: 0x15DAB38 VA: 0x15DAB38
	private p3d findSection(float t) { }

	// RVA: 0x15DACE8 Offset: 0x15DACE8 VA: 0x15DACE8
	public v3d getPositionAbs(float time) { }

	// RVA: 0x15DAD88 Offset: 0x15DAD88 VA: 0x15DAD88
	public v3d getPosition(float time = 0, v3d dest) { }

	// RVA: 0x15DAE54 Offset: 0x15DAE54 VA: 0x15DAE54
	public v3d getVelocity(float time = 0) { }

	// RVA: 0x15DAF0C Offset: 0x15DAF0C VA: 0x15DAF0C
	public cPlayer getPlayerAbs(float time) { }

	// RVA: 0x15DAF2C Offset: 0x15DAF2C VA: 0x15DAF2C
	public cPlayer getPlayer(float time = 0) { }

	// RVA: 0x15DAFBC Offset: 0x15DAFBC VA: 0x15DAFBC
	public void setPlayer(cPlayer player) { }

	// RVA: 0x15DAFC4 Offset: 0x15DAFC4 VA: 0x15DAFC4
	public void kickP3d(v3d pos, v3d vel, bool checkGoal = False, bool checkSides = False) { }

	// RVA: 0x15DB05C Offset: 0x15DB05C VA: 0x15DB05C
	public void kick(p3d projectile, bool checkGoal = False, bool checkSides = False) { }

	// RVA: 0x15DAA58 Offset: 0x15DAA58 VA: 0x15DAA58
	public void move(v3d pos) { }

	// RVA: 0x15DB1F8 Offset: 0x15DB1F8 VA: 0x15DB1F8
	public void stop() { }

	// RVA: 0x15DB2C0 Offset: 0x15DB2C0 VA: 0x15DB2C0
	public bool chopStart(float time) { }

	// RVA: 0x15DB160 Offset: 0x15DB160 VA: 0x15DB160
	public void chopEnd(float time) { }

	// RVA: 0x15DB378 Offset: 0x15DB378 VA: 0x15DB378
	public float maxHeight(float time) { }
}

// Namespace: 
