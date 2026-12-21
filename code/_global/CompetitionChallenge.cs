// namespace: (global)
// kind: class
// source: dump.cs lines 461825-461907

public class CompetitionChallenge : MainChallenge // TypeDefIndex: 8918
{
	// Fields
	public int Requirement; // 0x90
	public int CompetitionID; // 0x94

	// Methods

	// RVA: 0x11F5194 Offset: 0x11F5194 VA: 0x11F5194
	public void .ctor() { }

	// RVA: 0x11F519C Offset: 0x11F519C VA: 0x11F519C
	public int GetCompID() { }

	// RVA: 0x11F51A4 Offset: 0x11F51A4 VA: 0x11F51A4 Slot: 6
	public override string GetTitleString() { }

	// RVA: 0x11F5210 Offset: 0x11F5210 VA: 0x11F5210 Slot: 7
	public override string GetDescriptionString() { }

	// RVA: 0x11F53F4 Offset: 0x11F53F4 VA: 0x11F53F4 Slot: 5
	public override string GetProgressString(int season) { }

	// RVA: 0x11F54D4 Offset: 0x11F54D4 VA: 0x11F54D4
	private string GetContiHistoryString(int season) { }

	// RVA: 0x11F56C0 Offset: 0x11F56C0 VA: 0x11F56C0 Slot: 11
	public override void SetUniqueProperties() { }

	// RVA: 0x11F58E4 Offset: 0x11F58E4 VA: 0x11F58E4 Slot: 4
	public override int GetRequirement() { }

	// RVA: 0x11F58EC Offset: 0x11F58EC VA: 0x11F58EC Slot: 8
	public override void CheckChallengeProgress() { }

	// RVA: 0x11F60FC Offset: 0x11F60FC VA: 0x11F60FC Slot: 9
	public override void CompleteChallenge() { }

	// RVA: 0x11F632C Offset: 0x11F632C VA: 0x11F632C Slot: 10
	public override void FailedChallenge() { }

	// RVA: 0x11F5924 Offset: 0x11F5924 VA: 0x11F5924
	private void CheckWonLeagueChallenge() { }

	// RVA: 0x11F5E8C Offset: 0x11F5E8C VA: 0x11F5E8C
	private void CheckWonContiChallenge() { }

	// RVA: 0x11F6008 Offset: 0x11F6008 VA: 0x11F6008
	private void CheckTrophyWins() { }

	// RVA: 0x11F5ABC Offset: 0x11F5ABC VA: 0x11F5ABC
	private void CheckPromotionChallenge() { }

	// RVA: 0x11F5D70 Offset: 0x11F5D70 VA: 0x11F5D70
	private void CheckAvoidRelegationChallenge() { }

	// RVA: -1 Offset: -1 Slot: 12
	public override T GetField<T>(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193E1F4 Offset: 0x193E1F4 VA: 0x193E1F4
	|-CompetitionChallenge.GetField<int>
	|
	|-RVA: 0x193E2F0 Offset: 0x193E2F0 VA: 0x193E2F0
	|-CompetitionChallenge.GetField<object>
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE4D994 Offset: 0xE4D994 VA: 0xE4D994
	// RVA: 0x11F63F0 Offset: 0x11F63F0 VA: 0x11F63F0
	private bool <CheckPromotionChallenge>b__16_0(PromotionLog i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D9A4 Offset: 0xE4D9A4 VA: 0xE4D9A4
	// RVA: 0x11F6458 Offset: 0x11F6458 VA: 0x11F6458
	private bool <CheckPromotionChallenge>b__16_2(ChosenLeague i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D9B4 Offset: 0xE4D9B4 VA: 0xE4D9B4
	// RVA: 0x11F647C Offset: 0x11F647C VA: 0x11F647C
	private bool <CheckAvoidRelegationChallenge>b__17_0(PromotionLog i) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39638 Offset: 0xE39638 VA: 0xE39638
[Serializable]
