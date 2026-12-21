// namespace: (global)
// kind: class
// source: dump.cs lines 461935-461993

public class OptionalChallenge // TypeDefIndex: 8920
{
	// Fields
	public string Title; // 0x10
	public string Description; // 0x18
	public string RewardID; // 0x20
	public ChallengeOptional Type; // 0x28
	public ChallengeOptionalModifier Modifier; // 0x2C
	public float Requirement; // 0x30
	public float CurrentProgress; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE3EA90 Offset: 0xE3EA90 VA: 0xE3EA90
	private float <PercentAmount>k__BackingField; // 0x38
	public bool Completed; // 0x3C

	// Properties
	public float PercentAmount { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4D9C4 Offset: 0xE4D9C4 VA: 0xE4D9C4
	// RVA: 0x12A014C Offset: 0x12A014C VA: 0x12A014C
	public float get_PercentAmount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D9D4 Offset: 0xE4D9D4 VA: 0xE4D9D4
	// RVA: 0x12A0154 Offset: 0x12A0154 VA: 0x12A0154
	public void set_PercentAmount(float value) { }

	// RVA: 0x12A015C Offset: 0x12A015C VA: 0x12A015C
	public void InitRequirements() { }

	// RVA: 0x12A0240 Offset: 0x12A0240 VA: 0x12A0240
	public string GetDescription() { }

	// RVA: 0x12A03A8 Offset: 0x12A03A8 VA: 0x12A03A8
	public void GiveReward() { }

	// RVA: 0x12A0414 Offset: 0x12A0414 VA: 0x12A0414
	public void CheckProgress(bool endOfSeason = False) { }

	// RVA: 0x12A07CC Offset: 0x12A07CC VA: 0x12A07CC
	public void UpdateCurrentProgress() { }

	// RVA: 0x12A0A64 Offset: 0x12A0A64 VA: 0x12A0A64
	public bool IsFacilityOpChallenge() { }

	// RVA: 0x12A0A48 Offset: 0x12A0A48 VA: 0x12A0A48
	private bool CanCompleteDuringSeason(ChallengeOptional type) { }

	// RVA: 0x12A0A54 Offset: 0x12A0A54 VA: 0x12A0A54
	private void Complete() { }

	// RVA: 0x12A0A60 Offset: 0x12A0A60 VA: 0x12A0A60
	private void Fail() { }

	// RVA: 0x12A0A8C Offset: 0x12A0A8C VA: 0x12A0A8C
	public void .ctor() { }
}

// Namespace: 
