// namespace: (global)
// kind: class
// source: dump.cs lines 504366-504432

public class TransferProfileData // TypeDefIndex: 9783
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE45C78 Offset: 0xE45C78 VA: 0xE45C78
	private short <averageAge>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE45C88 Offset: 0xE45C88 VA: 0xE45C88
	private short <numPlayers>k__BackingField; // 0x12
	[CompilerGeneratedAttribute] // RVA: 0xE45C98 Offset: 0xE45C98 VA: 0xE45C98
	private readonly RatingBandingGroup <ratingBandings>k__BackingField; // 0x18

	// Properties
	public short averageAge { get; set; }
	public short numPlayers { get; set; }
	public RatingBandingGroup ratingBandings { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A4A4 Offset: 0xE5A4A4 VA: 0xE5A4A4
	// RVA: 0x17B6D48 Offset: 0x17B6D48 VA: 0x17B6D48
	public short get_averageAge() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A4B4 Offset: 0xE5A4B4 VA: 0xE5A4B4
	// RVA: 0x17B6D50 Offset: 0x17B6D50 VA: 0x17B6D50
	public void set_averageAge(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A4C4 Offset: 0xE5A4C4 VA: 0xE5A4C4
	// RVA: 0x17B6D58 Offset: 0x17B6D58 VA: 0x17B6D58
	public short get_numPlayers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A4D4 Offset: 0xE5A4D4 VA: 0xE5A4D4
	// RVA: 0x17B6D60 Offset: 0x17B6D60 VA: 0x17B6D60
	public void set_numPlayers(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A4E4 Offset: 0xE5A4E4 VA: 0xE5A4E4
	// RVA: 0x17B6D68 Offset: 0x17B6D68 VA: 0x17B6D68
	public RatingBandingGroup get_ratingBandings() { }

	// RVA: 0x17B66BC Offset: 0x17B66BC VA: 0x17B66BC
	public void Persist(short clubId, bool isOriginal) { }

	// RVA: 0x17B6D70 Offset: 0x17B6D70 VA: 0x17B6D70
	public void RestoreRatingBand(RatingBandRec ratingBandRec) { }

	// RVA: 0x17B6DFC Offset: 0x17B6DFC VA: 0x17B6DFC
	public void Restore(TransferProfileRec transferProfileRec) { }

	// RVA: 0x17B60BC Offset: 0x17B60BC VA: 0x17B60BC
	public void Reset() { }

	// RVA: 0x17B6698 Offset: 0x17B6698 VA: 0x17B6698
	public void CalculateAverageAge() { }

	// RVA: 0x17B6AA0 Offset: 0x17B6AA0 VA: 0x17B6AA0
	public void addPlayer(int playerid) { }

	// RVA: 0x17B6B60 Offset: 0x17B6B60 VA: 0x17B6B60
	public void removePlayer(int playerid) { }

	// RVA: 0x17B6530 Offset: 0x17B6530 VA: 0x17B6530
	public void checkGoalkeepers() { }

	// RVA: 0x17B6CE0 Offset: 0x17B6CE0 VA: 0x17B6CE0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
