// namespace: (global)
// kind: class
// source: dump.cs lines 504927-504981

public class TransferHistoryManager // TypeDefIndex: 9788
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE45E18 Offset: 0xE45E18 VA: 0xE45E18
	private readonly List<Transfer> <transferHistory>k__BackingField; // 0x10

	// Properties
	public List<Transfer> transferHistory { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A7B4 Offset: 0xE5A7B4 VA: 0xE5A7B4
	// RVA: 0x17B00C4 Offset: 0x17B00C4 VA: 0x17B00C4
	public List<Transfer> get_transferHistory() { }

	// RVA: 0x17B00CC Offset: 0x17B00CC VA: 0x17B00CC
	public void PersistTransferHistory() { }

	// RVA: 0x17B0250 Offset: 0x17B0250 VA: 0x17B0250
	public void RemoveDuplicateClubForPlayerEntries(int playerId, short clubId) { }

	// RVA: 0x17B039C Offset: 0x17B039C VA: 0x17B039C
	public List<Transfer> Top5RecentTransfers() { }

	// RVA: 0x17B08FC Offset: 0x17B08FC VA: 0x17B08FC
	public List<Transfer> History() { }

	// RVA: 0x17B0CF4 Offset: 0x17B0CF4 VA: 0x17B0CF4
	public List<Transfer> HistoryForPlayer(int PlayerId) { }

	// RVA: 0x17B11D0 Offset: 0x17B11D0 VA: 0x17B11D0
	public List<Transfer> SeasonHistory() { }

	// RVA: 0x17B1610 Offset: 0x17B1610 VA: 0x17B1610
	public int FutureClubAssociationId(int _PlayerId, short _ClubId, DateTime _Date) { }

	// RVA: 0x17B1790 Offset: 0x17B1790 VA: 0x17B1790
	public List<Transfer> getClubTransfersCompleted(short clubID, bool currentSeason = False) { }

	// RVA: 0x17B1A18 Offset: 0x17B1A18 VA: 0x17B1A18
	public Transfer AddTransfer(int playerID, short clubIdTo, short clubIdFrom, int amount, DateTime theDate) { }

	// RVA: 0x17B1E40 Offset: 0x17B1E40 VA: 0x17B1E40
	public bool IsOnLoanList(int playerID) { }

	// RVA: 0x17B1FF4 Offset: 0x17B1FF4 VA: 0x17B1FF4
	public List<Transfer> LoanedOutByClub(int clubID) { }

	// RVA: 0x17B224C Offset: 0x17B224C VA: 0x17B224C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A368 Offset: 0xE3A368 VA: 0xE3A368
[Serializable]
