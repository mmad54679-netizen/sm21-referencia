// namespace: System.Data
// kind: class
// source: dump.cs lines 325789-325810

public class MergeFailedEventArgs : EventArgs // TypeDefIndex: 5390
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF924C Offset: 0xDF924C VA: 0xDF924C
	private readonly DataTable <Table>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF925C Offset: 0xDF925C VA: 0xDF925C
	private readonly string <Conflict>k__BackingField; // 0x18

	// Properties
	public string Conflict { get; }

	// Methods

	// RVA: 0x1B6BB80 Offset: 0x1B6BB80 VA: 0x1B6BB80
	public void .ctor(DataTable table, string conflict) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF9388 Offset: 0xDF9388 VA: 0xDF9388
	// RVA: 0x1B6BC00 Offset: 0x1B6BC00 VA: 0x1B6BC00
	public string get_Conflict() { }
}

// Namespace: System.Data
