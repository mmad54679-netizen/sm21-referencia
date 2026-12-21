// namespace: (global)
// kind: class
// source: dump.cs lines 506631-506670

public class RespawnPlayerManager // TypeDefIndex: 9819
{
	// Fields
	public const short ClubId = 0;
	[CompilerGeneratedAttribute] // RVA: 0xE46368 Offset: 0xE46368 VA: 0xE46368
	private readonly List<int> <allRespawnedPlayersList>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE46378 Offset: 0xE46378 VA: 0xE46378
	private readonly List<int> <AvailablePlayersList>k__BackingField; // 0x18

	// Properties
	internal List<int> allRespawnedPlayersList { get; }
	internal List<int> AvailablePlayersList { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5B114 Offset: 0xE5B114 VA: 0xE5B114
	// RVA: 0x2BE23D8 Offset: 0x2BE23D8 VA: 0x2BE23D8
	internal List<int> get_allRespawnedPlayersList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B124 Offset: 0xE5B124 VA: 0xE5B124
	// RVA: 0x2BE23E0 Offset: 0x2BE23E0 VA: 0x2BE23E0
	internal List<int> get_AvailablePlayersList() { }

	// RVA: 0x2BE23E8 Offset: 0x2BE23E8 VA: 0x2BE23E8
	internal void giveRespawnsToSmallClubs(short clubid) { }

	// RVA: 0x2BE2690 Offset: 0x2BE2690 VA: 0x2BE2690
	internal void Remove(int playerId) { }

	// RVA: 0x2BE2728 Offset: 0x2BE2728 VA: 0x2BE2728
	public List<int> PlayersForClub(short clubId) { }

	// RVA: 0x2BE2910 Offset: 0x2BE2910 VA: 0x2BE2910
	private bool PlayerIsSuitable(PlayerData playerData, TransferTier transferTier) { }

	// RVA: 0x2BE29DC Offset: 0x2BE29DC VA: 0x2BE29DC
	public void .ctor() { }
}

// Namespace: 
