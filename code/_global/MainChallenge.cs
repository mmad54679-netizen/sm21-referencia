// namespace: (global)
// kind: class
// source: dump.cs lines 461646-461762

public abstract class MainChallenge : MonoBehaviour // TypeDefIndex: 8915
{
	// Fields
	public int ID; // 0x18
	public ChallengeType Type; // 0x1C
	public ChallengeSubType SubType; // 0x20
	public List<OptionalChallenge> OptionalChallenge; // 0x28
	public ChallengeLimitation Limitation; // 0x30
	public Dictionary<int, int> History; // 0x38
	public short ClubID; // 0x40
	public int LeagueID; // 0x44
	public int AssociationID; // 0x48
	public int SeasonLength; // 0x4C
	public int Difficulty; // 0x50
	public string BronzeRewardID; // 0x58
	public string SilverRewardID; // 0x60
	public string GoldRewardID; // 0x68
	public bool Enabled; // 0x70
	public string Description; // 0x78
	public string Title; // 0x80
	public int EndSeasonID; // 0x88
	public bool Completed; // 0x8C

	// Methods

	// RVA: 0x136ECF0 Offset: 0x136ECF0 VA: 0x136ECF0
	public void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract int GetRequirement();

	// RVA: 0x136EDD8 Offset: 0x136EDD8 VA: 0x136EDD8
	public void SetProperties() { }

	// RVA: 0x136EE5C Offset: 0x136EE5C VA: 0x136EE5C
	public void GiveCompletedReward() { }

	// RVA: 0x136F044 Offset: 0x136F044 VA: 0x136F044
	public void CompleteDomesticCupObjective() { }

	// RVA: 0x136F238 Offset: 0x136F238 VA: 0x136F238
	public void AddExtraSeasons(int seasons) { }

	// RVA: 0x136F254 Offset: 0x136F254 VA: 0x136F254
	public int GetSeasonAmount() { }

	// RVA: 0x136F2E0 Offset: 0x136F2E0 VA: 0x136F2E0
	public int GetEndSeasonsPlayed() { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract string GetProgressString(int historyIndex);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract string GetTitleString();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract string GetDescriptionString();

	// RVA: 0x136F3BC Offset: 0x136F3BC VA: 0x136F3BC
	public void UpdateHistory(int value) { }

	// RVA: 0x136F498 Offset: 0x136F498 VA: 0x136F498
	public void UpdateHistory(ContinentalComp comp, bool notInComp = False) { }

	// RVA: 0x136F664 Offset: 0x136F664 VA: 0x136F664
	public bool HaveSeasonsLeft() { }

	// RVA: 0x136F734 Offset: 0x136F734 VA: 0x136F734
	public void SetCutscene(bool success) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D930 Offset: 0xE4D930 VA: 0xE4D930
	// RVA: 0x136F8B0 Offset: 0x136F8B0 VA: 0x136F8B0
	public IEnumerator LoadChallengeScene() { }

	// RVA: 0x136F93C Offset: 0x136F93C VA: 0x136F93C
	public bool LeagueChallenge() { }

	// RVA: 0x136F95C Offset: 0x136F95C VA: 0x136F95C
	public bool ContiChallenge() { }

	// RVA: 0x136F96C Offset: 0x136F96C VA: 0x136F96C
	public bool TrophyChallenge() { }

	// RVA: 0x136F97C Offset: 0x136F97C VA: 0x136F97C
	public int GetDifficulty() { }

	// RVA: 0x136F984 Offset: 0x136F984 VA: 0x136F984
	public int GetClubID() { }

	// RVA: 0x136F98C Offset: 0x136F98C VA: 0x136F98C
	public int GetSeasonLength() { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void CheckChallengeProgress();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void CompleteChallenge();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void FailedChallenge();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract void SetUniqueProperties();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract T GetField<T>(string name);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-MainChallenge.GetField<int>
	|-MainChallenge.GetField<object>
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39618 Offset: 0xE39618 VA: 0xE39618
[Serializable]
