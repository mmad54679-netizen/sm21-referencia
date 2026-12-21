// namespace: (global)
// kind: class
// source: dump.cs lines 503947-503988

public class PendingTransferList // TypeDefIndex: 9775
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE45B78 Offset: 0xE45B78 VA: 0xE45B78
	private List<PendingTransfer> <list>k__BackingField; // 0x10

	// Properties
	public List<PendingTransfer> list { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A334 Offset: 0xE5A334 VA: 0xE5A334
	// RVA: 0x12DDFB8 Offset: 0x12DDFB8 VA: 0x12DDFB8
	public List<PendingTransfer> get_list() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A344 Offset: 0xE5A344 VA: 0xE5A344
	// RVA: 0x12DDFC0 Offset: 0x12DDFC0 VA: 0x12DDFC0
	public void set_list(List<PendingTransfer> value) { }

	// RVA: 0x12DDFC8 Offset: 0x12DDFC8 VA: 0x12DDFC8
	public void Add(PendingTransfer pendingTransfer) { }

	// RVA: 0x12DE030 Offset: 0x12DE030 VA: 0x12DE030
	internal void AddPendingTransfer(short clubFromID, short clubToID, int playerId, int amount, DateTime date, ContractInfo contract) { }

	// RVA: 0x12DE104 Offset: 0x12DE104 VA: 0x12DE104
	internal void Process(DateTime timestamp) { }

	// RVA: 0x12DE284 Offset: 0x12DE284 VA: 0x12DE284
	public PendingTransfer getPendingTransfer(int playerId) { }

	// RVA: 0x12DE21C Offset: 0x12DE21C VA: 0x12DE21C
	public void deletePendingTransfer(int listIdx) { }

	// RVA: 0x12DE408 Offset: 0x12DE408 VA: 0x12DE408
	public void removePendingTransfer(int playerId) { }

	// RVA: 0x12DE4F8 Offset: 0x12DE4F8 VA: 0x12DE4F8
	public void .ctor() { }
}

// Namespace: 
