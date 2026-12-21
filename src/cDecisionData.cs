using System.Collections.Generic;

public class cDecisionData
{
	public cPlayerSpecificDecisionData self;

	public v3d passRecieverPosition;

	public List<cPlayerSpecificDecisionData> players;

	public cCrossDecisionData crossData;

	public List<cDecisionLine> decisionLines;

	public List<SeFixtureInfo.AttributeType> attributesInvolved;

	public List<SeFixtureInfo.TacticsInstType> tacticsInvolved;

	public cSpaceBallData spaceBallData;

	public cShootDecisionData shootData;

	public cDecisionData(cPlayer selfReference)
	{
		throw null;
	}

	public static bool AddPitchPosCheck(float pos, cDecisionOperator operation, float limit, cDecisionAxis axis, bool absoluteValue, string description, cDecisionData decisionData)
	{
		throw null;
	}
}
