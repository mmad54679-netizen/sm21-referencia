// namespace: (global)
// kind: class
// source: dump.cs lines 485906-485964

public abstract class PlayerConcernChangeDebug // TypeDefIndex: 9453
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE41368 Offset: 0xE41368 VA: 0xE41368
	private readonly DateTime <Date>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE41378 Offset: 0xE41378 VA: 0xE41378
	private readonly int <PlayerID>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE41388 Offset: 0xE41388 VA: 0xE41388
	private readonly sbyte <ConcernChange>k__BackingField; // 0x1C
	[CompilerGeneratedAttribute] // RVA: 0xE41398 Offset: 0xE41398 VA: 0xE41398
	private readonly sbyte <ConcernValue>k__BackingField; // 0x1D

	// Properties
	public DateTime Date { get; }
	public int PlayerID { get; }
	public sbyte ConcernChange { get; }
	public sbyte ConcernValue { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE52C5C Offset: 0xE52C5C VA: 0xE52C5C
	// RVA: 0x16EDB70 Offset: 0x16EDB70 VA: 0x16EDB70
	public DateTime get_Date() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C6C Offset: 0xE52C6C VA: 0xE52C6C
	// RVA: 0x16EDB78 Offset: 0x16EDB78 VA: 0x16EDB78
	public int get_PlayerID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C7C Offset: 0xE52C7C VA: 0xE52C7C
	// RVA: 0x16EDB80 Offset: 0x16EDB80 VA: 0x16EDB80
	public sbyte get_ConcernChange() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C8C Offset: 0xE52C8C VA: 0xE52C8C
	// RVA: 0x16EDB88 Offset: 0x16EDB88 VA: 0x16EDB88
	public sbyte get_ConcernValue() { }

	// RVA: 0x16EB628 Offset: 0x16EB628 VA: 0x16EB628
	public void .ctor(int playerID, sbyte concernChange, sbyte concernValue) { }

	// RVA: 0x16EBABC Offset: 0x16EBABC VA: 0x16EBABC Slot: 3
	public override string ToString() { }

	// RVA: 0x16EDB90 Offset: 0x16EDB90 VA: 0x16EDB90
	public string GetPlayerDebugString(int playerID) { }

	// RVA: 0x16EDE04 Offset: 0x16EDE04 VA: 0x16EDE04
	protected string GetHiddenAttributeDebugColour(AttributeDiscreteValue value) { }

	// RVA: 0x16EC3A4 Offset: 0x16EC3A4 VA: 0x16EC3A4
	protected string GetPlayerConcernHappinessDebugColour(PlayerConcernSummary concern) { }

	// RVA: 0x16EDE68 Offset: 0x16EDE68 VA: 0x16EDE68
	protected string GetGreenOrangeRedValue(double okay, double good, double val) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void WriteToSql();
}

// Namespace: 
