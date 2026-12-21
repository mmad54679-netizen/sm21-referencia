// namespace: (global)
// kind: class
// source: dump.cs lines 477408-477489

public class CoachReport // TypeDefIndex: 9312
{
	// Fields
	public DateTime datestart; // 0x10
	public DateTime dateend; // 0x18
	public float CoachingFacilityRating; // 0x20
	public string currentAbility; // 0x28
	public int currentRating; // 0x30
	public string potentialAbility; // 0x38
	public int[] potentialRatingRange; // 0x40
	public int potentialRating; // 0x48
	public string keyPosition; // 0x50
	public string secondPosition; // 0x58
	public int[] similarPlayerIDs; // 0x60
	public bool reportBooastActivated; // 0x68
	public bool inProgress; // 0x69
	private double duration; // 0x70
	public List<ScoutSearchPlayer> results; // 0x78

	// Methods

	// RVA: 0x18434B8 Offset: 0x18434B8 VA: 0x18434B8
	public CoachReport GenerateReport(int playerID) { }

	// RVA: 0x1843F20 Offset: 0x1843F20 VA: 0x1843F20
	public void SetPotentialRating(int playerID, int prediction) { }

	// RVA: 0x1843FF8 Offset: 0x1843FF8 VA: 0x1843FF8
	public void ActivateReportBoost(int playerID) { }

	// RVA: 0x18440D8 Offset: 0x18440D8 VA: 0x18440D8
	public bool IsReportInProgress(int playerID) { }

	// RVA: 0x184387C Offset: 0x184387C VA: 0x184387C
	private string GetSecondaryPosition(int playerID) { }

	// RVA: 0x18438F0 Offset: 0x18438F0 VA: 0x18438F0
	private int[] GetSimilarPlayerIDs(int playerID) { }

	// RVA: 0x1843808 Offset: 0x1843808 VA: 0x1843808
	private string GetKeyPosition(int playerID) { }

	// RVA: 0x1843728 Offset: 0x1843728 VA: 0x1843728
	private int[] GetPotentialRatings(int playerID) { }

	// RVA: 0x184371C Offset: 0x184371C VA: 0x184371C
	private string GetPotentialAbilityString(int playerID) { }

	// RVA: 0x1843710 Offset: 0x1843710 VA: 0x1843710
	private string GetCurrentAbilityString(int playerID) { }

	// RVA: 0x18436DC Offset: 0x18436DC VA: 0x18436DC
	public float GetCoachingFacilityRating() { }

	// RVA: 0x1844208 Offset: 0x1844208 VA: 0x1844208
	private string SetPlayerScoutResultString(bool currentRating, int playerID) { }

	// RVA: 0x184460C Offset: 0x184460C VA: 0x184460C
	private string GetWorldClassOrLeagueClassLevelString(int playerID) { }

	// RVA: 0x18448EC Offset: 0x18448EC VA: 0x18448EC
	private int GetPotentialAbilityRanking(int playerID) { }

	// RVA: 0x1844D78 Offset: 0x1844D78 VA: 0x1844D78
	private int ConvertPercentileToRanking(int playerRanking) { }

	// RVA: 0x1844DC8 Offset: 0x1844DC8 VA: 0x1844DC8
	private int GetCurrentAbilityRanking(int playerID) { }

	// RVA: 0x18443F4 Offset: 0x18443F4 VA: 0x18443F4
	public static string GetPlayerRatingEstimateDescription(int ratingDesc) { }

	// RVA: 0x18446D4 Offset: 0x18446D4 VA: 0x18446D4
	public static string GetPlayerPotentialEstimateDescription(int potentialDesc) { }

	// RVA: 0x1843628 Offset: 0x1843628 VA: 0x1843628
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39D18 Offset: 0xE39D18 VA: 0xE39D18
[Serializable]
