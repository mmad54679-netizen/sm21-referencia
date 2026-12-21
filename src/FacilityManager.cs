using System.Collections.Generic;

public class FacilityManager
{
	public bool FacilityUnlockInProgress;

	public List<FacilityUnlock> FacilityUnlocksInProgress;

	public Dictionary<int, int> FacilityBlobs;

	public Dictionary<int, int> FacilityLevels;

	public FacilityUnlock RewardAdUnlock;

	public bool FacilityRedraw;

	public FacilityManager()
	{
		throw null;
	}
}
