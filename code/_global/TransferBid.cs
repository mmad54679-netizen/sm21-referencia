// namespace: (global)
// kind: class
// source: dump.cs lines 504595-504771

public class TransferBid // TypeDefIndex: 9786
{
	// Fields
	private const float NEGOTIATION_PERCENTAGE = 0.3;
	public const short LOAN_AMOUNT = -1;
	public const short LOAN_RETURN_AMOUNT = -2;
	public const short RESPAWN_AMOUNT = -3;
	public const short RETIRED_AMOUNT = -4;
	public const short NEW_CONTRACT_AMOUNT = -5;
	public const short FREE_AGENT_AMOUNT = -6;
	[CompilerGeneratedAttribute] // RVA: 0xE45D28 Offset: 0xE45D28 VA: 0xE45D28
	private short <clubIdFrom>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE45D38 Offset: 0xE45D38 VA: 0xE45D38
	private short <clubIdTo>k__BackingField; // 0x12
	[CompilerGeneratedAttribute] // RVA: 0xE45D48 Offset: 0xE45D48 VA: 0xE45D48
	private int <playerId>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xE45D58 Offset: 0xE45D58 VA: 0xE45D58
	private DateTime <date>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE45D68 Offset: 0xE45D68 VA: 0xE45D68
	private int <amount>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE45D78 Offset: 0xE45D78 VA: 0xE45D78
	private short <sellonPercentage>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE45D88 Offset: 0xE45D88 VA: 0xE45D88
	private eBidStatus <processed>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE45D98 Offset: 0xE45D98 VA: 0xE45D98
	private short <negotiationCount>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE45DA8 Offset: 0xE45DA8 VA: 0xE45DA8
	private ContractInfo <contract>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE45DB8 Offset: 0xE45DB8 VA: 0xE45DB8
	private int <suggestedAmount>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE45DC8 Offset: 0xE45DC8 VA: 0xE45DC8
	private int <previousOffer>k__BackingField; // 0x3C

	// Properties
	public short clubIdFrom { get; set; }
	public short clubIdTo { get; set; }
	public int playerId { get; set; }
	public DateTime date { get; set; }
	public int amount { get; set; }
	public short sellonPercentage { get; set; }
	public eBidStatus processed { get; set; }
	public short negotiationCount { get; set; }
	public ContractInfo contract { get; set; }
	public int suggestedAmount { get; set; }
	public int previousOffer { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A5F4 Offset: 0xE5A5F4 VA: 0xE5A5F4
	// RVA: 0x17A9924 Offset: 0x17A9924 VA: 0x17A9924
	public short get_clubIdFrom() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A604 Offset: 0xE5A604 VA: 0xE5A604
	// RVA: 0x17A992C Offset: 0x17A992C VA: 0x17A992C
	public void set_clubIdFrom(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A614 Offset: 0xE5A614 VA: 0xE5A614
	// RVA: 0x17A9934 Offset: 0x17A9934 VA: 0x17A9934
	public short get_clubIdTo() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A624 Offset: 0xE5A624 VA: 0xE5A624
	// RVA: 0x17A993C Offset: 0x17A993C VA: 0x17A993C
	public void set_clubIdTo(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A634 Offset: 0xE5A634 VA: 0xE5A634
	// RVA: 0x17A9944 Offset: 0x17A9944 VA: 0x17A9944
	public int get_playerId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A644 Offset: 0xE5A644 VA: 0xE5A644
	// RVA: 0x17A994C Offset: 0x17A994C VA: 0x17A994C
	public void set_playerId(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A654 Offset: 0xE5A654 VA: 0xE5A654
	// RVA: 0x17A9954 Offset: 0x17A9954 VA: 0x17A9954
	public DateTime get_date() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A664 Offset: 0xE5A664 VA: 0xE5A664
	// RVA: 0x17A995C Offset: 0x17A995C VA: 0x17A995C
	public void set_date(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A674 Offset: 0xE5A674 VA: 0xE5A674
	// RVA: 0x17A9964 Offset: 0x17A9964 VA: 0x17A9964
	public int get_amount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A684 Offset: 0xE5A684 VA: 0xE5A684
	// RVA: 0x17A996C Offset: 0x17A996C VA: 0x17A996C
	public void set_amount(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A694 Offset: 0xE5A694 VA: 0xE5A694
	// RVA: 0x17A9974 Offset: 0x17A9974 VA: 0x17A9974
	public short get_sellonPercentage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A6A4 Offset: 0xE5A6A4 VA: 0xE5A6A4
	// RVA: 0x17A997C Offset: 0x17A997C VA: 0x17A997C
	public void set_sellonPercentage(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A6B4 Offset: 0xE5A6B4 VA: 0xE5A6B4
	// RVA: 0x17A9984 Offset: 0x17A9984 VA: 0x17A9984
	public eBidStatus get_processed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A6C4 Offset: 0xE5A6C4 VA: 0xE5A6C4
	// RVA: 0x17A998C Offset: 0x17A998C VA: 0x17A998C
	public void set_processed(eBidStatus value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A6D4 Offset: 0xE5A6D4 VA: 0xE5A6D4
	// RVA: 0x17A9994 Offset: 0x17A9994 VA: 0x17A9994
	public short get_negotiationCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A6E4 Offset: 0xE5A6E4 VA: 0xE5A6E4
	// RVA: 0x17A999C Offset: 0x17A999C VA: 0x17A999C
	public void set_negotiationCount(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A6F4 Offset: 0xE5A6F4 VA: 0xE5A6F4
	// RVA: 0x17A99A4 Offset: 0x17A99A4 VA: 0x17A99A4
	public ContractInfo get_contract() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A704 Offset: 0xE5A704 VA: 0xE5A704
	// RVA: 0x17A99AC Offset: 0x17A99AC VA: 0x17A99AC
	public void set_contract(ContractInfo value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A714 Offset: 0xE5A714 VA: 0xE5A714
	// RVA: 0x17A99B4 Offset: 0x17A99B4 VA: 0x17A99B4
	public int get_suggestedAmount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A724 Offset: 0xE5A724 VA: 0xE5A724
	// RVA: 0x17A99BC Offset: 0x17A99BC VA: 0x17A99BC
	public void set_suggestedAmount(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A734 Offset: 0xE5A734 VA: 0xE5A734
	// RVA: 0x17A99C4 Offset: 0x17A99C4 VA: 0x17A99C4
	public int get_previousOffer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A744 Offset: 0xE5A744 VA: 0xE5A744
	// RVA: 0x17A99CC Offset: 0x17A99CC VA: 0x17A99CC
	public void set_previousOffer(int value) { }

	// RVA: 0x17A99D4 Offset: 0x17A99D4 VA: 0x17A99D4
	public bool PlayerRejected() { }

	// RVA: 0x17A9A0C Offset: 0x17A9A0C VA: 0x17A9A0C
	public void TryWithdrawContract() { }

	// RVA: 0x17A9BE8 Offset: 0x17A9BE8 VA: 0x17A9BE8
	public void rejectTransferBid(eBidStatus reason, float requiredBid = 0) { }

	// RVA: 0x17AA1E8 Offset: 0x17AA1E8 VA: 0x17AA1E8
	public void accept(bool chairmanAccepts = False) { }

	// RVA: 0x17AA548 Offset: 0x17AA548 VA: 0x17AA548
	public bool Process(bool isLastDay) { }

	// RVA: 0x17ACE44 Offset: 0x17ACE44 VA: 0x17ACE44
	public void StorePreviousOffer(int Amount) { }

	// RVA: 0x17ACE58 Offset: 0x17ACE58 VA: 0x17ACE58
	public bool isUnprocessedBidForPlayerFromClub(int playerId, short ClubId) { }

	// RVA: 0x17ACE98 Offset: 0x17ACE98 VA: 0x17ACE98
	public bool isUnprocessedBidForPlayer(int playerIdx) { }

	// RVA: 0x17AB7C8 Offset: 0x17AB7C8 VA: 0x17AB7C8
	public static float getRequiredTransferBidAmount(int playerId, short clubFromId, float value, bool fixSeed = True) { }

	// RVA: 0x17ACF14 Offset: 0x17ACF14 VA: 0x17ACF14
	public void acceptContractOffer() { }

	// RVA: 0x17A9B2C Offset: 0x17A9B2C VA: 0x17A9B2C
	public void rejectContractOffer(eContractRejectReason reason, int demandedWages = 0, short preferredClub = 0) { }

	// RVA: 0x17AD5F4 Offset: 0x17AD5F4 VA: 0x17AD5F4
	public bool managedClubBalanceSufficient() { }

	// RVA: 0x17AD730 Offset: 0x17AD730 VA: 0x17AD730
	public void .ctor() { }
}

// Namespace: 
