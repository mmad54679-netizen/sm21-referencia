// namespace: (global)
// kind: class
// source: dump.cs lines 505818-505872

public class TransferTransactionsManager // TypeDefIndex: 9808
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE46088 Offset: 0xE46088 VA: 0xE46088
	private TransferTransactionsPeriod <TotalTransactions>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE46098 Offset: 0xE46098 VA: 0xE46098
	private TransferTransactionsPeriod <CurrentTransactions>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE460A8 Offset: 0xE460A8 VA: 0xE460A8
	private TransferTransactionsPeriod <PreviousTransactions>k__BackingField; // 0x20

	// Properties
	private TransferTransactionsPeriod TotalTransactions { get; set; }
	private TransferTransactionsPeriod CurrentTransactions { get; set; }
	private TransferTransactionsPeriod PreviousTransactions { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5AC84 Offset: 0xE5AC84 VA: 0xE5AC84
	// RVA: 0x13BA768 Offset: 0x13BA768 VA: 0x13BA768
	private TransferTransactionsPeriod get_TotalTransactions() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AC94 Offset: 0xE5AC94 VA: 0xE5AC94
	// RVA: 0x13BA770 Offset: 0x13BA770 VA: 0x13BA770
	private void set_TotalTransactions(TransferTransactionsPeriod value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ACA4 Offset: 0xE5ACA4 VA: 0xE5ACA4
	// RVA: 0x13BA778 Offset: 0x13BA778 VA: 0x13BA778
	private TransferTransactionsPeriod get_CurrentTransactions() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ACB4 Offset: 0xE5ACB4 VA: 0xE5ACB4
	// RVA: 0x13BA780 Offset: 0x13BA780 VA: 0x13BA780
	private void set_CurrentTransactions(TransferTransactionsPeriod value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ACC4 Offset: 0xE5ACC4 VA: 0xE5ACC4
	// RVA: 0x13BA788 Offset: 0x13BA788 VA: 0x13BA788
	private TransferTransactionsPeriod get_PreviousTransactions() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ACD4 Offset: 0xE5ACD4 VA: 0xE5ACD4
	// RVA: 0x13BA790 Offset: 0x13BA790 VA: 0x13BA790
	private void set_PreviousTransactions(TransferTransactionsPeriod value) { }

	// RVA: 0x13BA798 Offset: 0x13BA798 VA: 0x13BA798
	public void IncomingPlayerAction(int PlayerId, int Amount) { }

	// RVA: 0x13BA80C Offset: 0x13BA80C VA: 0x13BA80C
	public void OutgoingPlayerAction(int PlayerId, int Amount) { }

	// RVA: 0x13BA880 Offset: 0x13BA880 VA: 0x13BA880
	public void PeriodEnded() { }

	// RVA: 0x13BA964 Offset: 0x13BA964 VA: 0x13BA964
	public void .ctor() { }
}

// Namespace: 
