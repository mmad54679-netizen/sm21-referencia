// namespace: (global)
// kind: class
// source: dump.cs lines 508104-508136

public class PlayerMessage // TypeDefIndex: 9860
{
	// Fields
	public int PlayerId; // 0x10
	public DateTime MessageDate; // 0x18
	public Injury PlayerInjury; // 0x20
	public int StringToUse; // 0x28
	public TransferBid MessageTransfer; // 0x30
	public List<Transfer> MessageTransfers; // 0x38
	public Transfer MessageTransferProper; // 0x40
	public LoanBid MessageLoan; // 0x48
	public List<LoanBid> MessageLoans; // 0x50
	public eBidStatus Status; // 0x58
	public BanMessage MessageBan; // 0x60
	public ContractMessage Contract; // 0x68
	public short ClubID; // 0x70
	public short ClubID2; // 0x72
	public short ClubFromID; // 0x74
	public short ClubToID; // 0x76
	public PendingTransfer MessagePendingTransfer; // 0x78
	public int NumGoals; // 0x80
	public int NumGames; // 0x84
	public float Value; // 0x88
	public bool IsConcernType; // 0x8C
	public List<PlayerPromise> PlayerPromise; // 0x90

	// Methods

	// RVA: 0x10D04B0 Offset: 0x10D04B0 VA: 0x10D04B0
	public void .ctor() { }
}

// Namespace: 
