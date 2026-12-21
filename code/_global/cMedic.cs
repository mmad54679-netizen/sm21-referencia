// namespace: (global)
// kind: class
// source: dump.cs lines 453789-453825

public class cMedic : cPerson // TypeDefIndex: 8723
{
	// Fields
	public int medicState; // 0xD8
	public cSoccerEngine soccerEngine; // 0xE0

	// Methods

	// RVA: 0x1110298 Offset: 0x1110298 VA: 0x1110298
	public void .ctor(cSoccerEngine soccerEngine) { }

	// RVA: 0x11106E4 Offset: 0x11106E4 VA: 0x11106E4
	public void initState() { }

	// RVA: 0x11108D8 Offset: 0x11108D8 VA: 0x11108D8
	public cMedicState saveState(cMedicState oldState) { }

	// RVA: 0x1110960 Offset: 0x1110960 VA: 0x1110960
	public void loadState(cMedicState state) { }

	// RVA: 0x1110974 Offset: 0x1110974 VA: 0x1110974 Slot: 4
	public override void update(float liveTime, cPersonEvent ev) { }

	// RVA: 0x1110ACC Offset: 0x1110ACC VA: 0x1110ACC
	public float runState() { }

	// RVA: 0x1110B28 Offset: 0x1110B28 VA: 0x1110B28
	public void setMedicsState(int medicsState) { }

	// RVA: 0x1110B30 Offset: 0x1110B30 VA: 0x1110B30
	public float runToFoulPos(v3d foulPos, float time) { }

	// RVA: 0x1110D94 Offset: 0x1110D94 VA: 0x1110D94
	public float withdrawFromPos() { }
}

// Namespace: 
