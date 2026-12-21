// namespace: (global)
// kind: class
// source: dump.cs lines 506594-506630

public class FreeAgentManager // TypeDefIndex: 9818
{
	// Fields
	public const short ClubId = -1;
	[CompilerGeneratedAttribute] // RVA: 0xE46348 Offset: 0xE46348 VA: 0xE46348
	private readonly Dictionary<int, FreeAgent> <allFreeAgentsList>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE46358 Offset: 0xE46358 VA: 0xE46358
	private readonly List<int> <AvailablePlayersList>k__BackingField; // 0x18

	// Properties
	internal Dictionary<int, FreeAgent> allFreeAgentsList { get; }
	internal List<int> AvailablePlayersList { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5B0F4 Offset: 0xE5B0F4 VA: 0xE5B0F4
	// RVA: 0x1801958 Offset: 0x1801958 VA: 0x1801958
	internal Dictionary<int, FreeAgent> get_allFreeAgentsList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B104 Offset: 0xE5B104 VA: 0xE5B104
	// RVA: 0x1801960 Offset: 0x1801960 VA: 0x1801960
	internal List<int> get_AvailablePlayersList() { }

	// RVA: 0x1801968 Offset: 0x1801968 VA: 0x1801968
	internal void Add(int playerId) { }

	// RVA: 0x1801A70 Offset: 0x1801A70 VA: 0x1801A70
	internal void Remove(int playerId) { }

	// RVA: 0x1801B08 Offset: 0x1801B08 VA: 0x1801B08
	internal void Buildlist(short assocId) { }

	// RVA: 0x1801D4C Offset: 0x1801D4C VA: 0x1801D4C
	public void .ctor() { }
}

// Namespace: 
