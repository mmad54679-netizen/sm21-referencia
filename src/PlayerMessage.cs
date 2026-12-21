using System;
using System.Collections.Generic;

public class PlayerMessage
{
	public int PlayerId;

	public DateTime MessageDate;

	public Injury PlayerInjury;

	public int StringToUse;

	public TransferBid MessageTransfer;

	public List<Transfer> MessageTransfers;

	public Transfer MessageTransferProper;

	public LoanBid MessageLoan;

	public List<LoanBid> MessageLoans;

	public eBidStatus Status;

	public BanMessage MessageBan;

	public ContractMessage Contract;

	public short ClubID;

	public short ClubID2;

	public short ClubFromID;

	public short ClubToID;

	public PendingTransfer MessagePendingTransfer;

	public int NumGoals;

	public int NumGames;

	public float Value;

	public bool IsConcernType;

	public List<PlayerPromise> PlayerPromise;

	public PlayerMessage()
	{
		throw null;
	}
}
