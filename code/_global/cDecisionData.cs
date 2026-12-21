// namespace: (global)
// kind: class
// source: dump.cs lines 452296-452318

public class cDecisionData // TypeDefIndex: 8662
{
	// Fields
	public cPlayerSpecificDecisionData self; // 0x10
	public v3d passRecieverPosition; // 0x18
	public List<cPlayerSpecificDecisionData> players; // 0x20
	public cCrossDecisionData crossData; // 0x28
	public List<cDecisionLine> decisionLines; // 0x30
	public List<SeFixtureInfo.AttributeType> attributesInvolved; // 0x38
	public List<SeFixtureInfo.TacticsInstType> tacticsInvolved; // 0x40
	public cSpaceBallData spaceBallData; // 0x48
	public cShootDecisionData shootData; // 0x50

	// Methods

	// RVA: 0x14AFCA0 Offset: 0x14AFCA0 VA: 0x14AFCA0
	public void .ctor(cPlayer selfReference) { }

	// RVA: 0x14AFDFC Offset: 0x14AFDFC VA: 0x14AFDFC
	public static bool AddPitchPosCheck(float pos, cDecisionOperator operation, float limit, cDecisionAxis axis, bool absoluteValue, string description, cDecisionData decisionData) { }
}

// Namespace: 
