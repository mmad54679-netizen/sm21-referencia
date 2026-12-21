// namespace: (global)
// kind: class
// source: dump.cs lines 505001-505079

public class TransferListManager // TypeDefIndex: 9790
{
	// Fields
	internal const int MANAGED_CLUB_MAX_BIDS_PER_RUN = 6;
	internal const int MANAGED_CLUB_CHANCE_BIDS_PER_RUN = 6;
	[CompilerGeneratedAttribute] // RVA: 0xE45E28 Offset: 0xE45E28 VA: 0xE45E28
	private List<int> <transferList>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE45E38 Offset: 0xE45E38 VA: 0xE45E38
	private List<int> <loanList>k__BackingField; // 0x18

	// Properties
	public List<int> transferList { get; set; }
	public List<int> loanList { get; set; }
	public int Count { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A7C4 Offset: 0xE5A7C4 VA: 0xE5A7C4
	// RVA: 0x17B4078 Offset: 0x17B4078 VA: 0x17B4078
	public List<int> get_transferList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A7D4 Offset: 0xE5A7D4 VA: 0xE5A7D4
	// RVA: 0x17B4080 Offset: 0x17B4080 VA: 0x17B4080
	public void set_transferList(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A7E4 Offset: 0xE5A7E4 VA: 0xE5A7E4
	// RVA: 0x17B4088 Offset: 0x17B4088 VA: 0x17B4088
	public List<int> get_loanList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A7F4 Offset: 0xE5A7F4 VA: 0xE5A7F4
	// RVA: 0x17B4090 Offset: 0x17B4090 VA: 0x17B4090
	public void set_loanList(List<int> value) { }

	// RVA: 0x17B4098 Offset: 0x17B4098 VA: 0x17B4098
	public int get_Count() { }

	// RVA: 0x17B40E8 Offset: 0x17B40E8 VA: 0x17B40E8
	public void RemoveFromLists(int playerID) { }

	// RVA: 0x17B417C Offset: 0x17B417C VA: 0x17B417C
	public bool AddToTransferList(int playerID) { }

	// RVA: 0x17B4114 Offset: 0x17B4114 VA: 0x17B4114
	public void RemovePlayerFromTransferList(int playerId) { }

	// RVA: 0x17B4214 Offset: 0x17B4214 VA: 0x17B4214
	public bool IsOnTransferList(int playerID) { }

	// RVA: 0x17B4384 Offset: 0x17B4384 VA: 0x17B4384
	public bool IsOnLoanList(int playerID) { }

	// RVA: 0x17B4544 Offset: 0x17B4544 VA: 0x17B4544
	public List<int> loanListByValue(bool includeUserClub = False) { }

	// RVA: 0x17B4810 Offset: 0x17B4810 VA: 0x17B4810
	public void processManagedClubTransferListedPlayers() { }

	// RVA: 0x17B4E40 Offset: 0x17B4E40 VA: 0x17B4E40
	internal void MakeBidForUnmanagedClubNonListedPlayer() { }

	// RVA: 0x17B504C Offset: 0x17B504C VA: 0x17B504C
	public bool isPlayerOnLoanList(int playerId) { }

	// RVA: 0x17B5234 Offset: 0x17B5234 VA: 0x17B5234
	public bool AddToLoanList(int playerID) { }

	// RVA: 0x17B52A4 Offset: 0x17B52A4 VA: 0x17B52A4
	public bool RemoveFromLoanList(int playerID) { }

	// RVA: 0x17AF8C4 Offset: 0x17AF8C4 VA: 0x17AF8C4
	public void RemovePlayerFromLoanList(int playerId) { }

	// RVA: 0x17B5314 Offset: 0x17B5314 VA: 0x17B5314
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A378 Offset: 0xE3A378 VA: 0xE3A378
[Serializable]
