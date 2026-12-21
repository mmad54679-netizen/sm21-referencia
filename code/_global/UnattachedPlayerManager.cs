// namespace: (global)
// kind: class
// source: dump.cs lines 506671-506721

public class UnattachedPlayerManager // TypeDefIndex: 9820
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE46388 Offset: 0xE46388 VA: 0xE46388
	private readonly RespawnPlayerManager <respawnPlayerManager>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE46398 Offset: 0xE46398 VA: 0xE46398
	private readonly FreeAgentManager <freeAgentManager>k__BackingField; // 0x18

	// Properties
	internal RespawnPlayerManager respawnPlayerManager { get; }
	internal FreeAgentManager freeAgentManager { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5B134 Offset: 0xE5B134 VA: 0xE5B134
	// RVA: 0x16229F0 Offset: 0x16229F0 VA: 0x16229F0
	internal RespawnPlayerManager get_respawnPlayerManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B144 Offset: 0xE5B144 VA: 0xE5B144
	// RVA: 0x16229F8 Offset: 0x16229F8 VA: 0x16229F8
	internal FreeAgentManager get_freeAgentManager() { }

	// RVA: 0x1622A00 Offset: 0x1622A00 VA: 0x1622A00
	internal void AddToRespawnList(int playerId) { }

	// RVA: 0x1622A70 Offset: 0x1622A70 VA: 0x1622A70
	internal void RemovePlayer(int playerId) { }

	// RVA: 0x1622AB4 Offset: 0x1622AB4 VA: 0x1622AB4
	internal void RebuildLists() { }

	// RVA: 0x1622CEC Offset: 0x1622CEC VA: 0x1622CEC
	internal void givePlayersToSmallSquads(short clubId) { }

	// RVA: 0x1623238 Offset: 0x1623238 VA: 0x1623238
	internal void TrySignRespawn(short clubId) { }

	// RVA: 0x162308C Offset: 0x162308C VA: 0x162308C
	internal void TrySignFromList(List<int> list, Club club, PlayerSquad squad, short clubId, int bidAmount) { }

	// RVA: 0x1622E78 Offset: 0x1622E78 VA: 0x1622E78
	public List<int> UnattachedPlayersForClub(short clubId) { }

	// RVA: 0x1623354 Offset: 0x1623354 VA: 0x1623354
	internal void RebuildAssociationList(List<short> partnerClubs, short assocId) { }

	// RVA: 0x16234C8 Offset: 0x16234C8 VA: 0x16234C8
	public void .ctor() { }
}

// Namespace: 
