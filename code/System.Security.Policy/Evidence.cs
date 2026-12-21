// namespace: System.Security.Policy
// kind: class
// source: dump.cs lines 81921-81953

public sealed class Evidence : ICollection, IEnumerable // TypeDefIndex: 923
{
	// Fields
	private bool _locked; // 0x10
	private ArrayList hostEvidenceList; // 0x18
	private ArrayList assemblyEvidenceList; // 0x20

	// Properties
	[ObsoleteAttribute] // RVA: 0xD9C948 Offset: 0xD9C948 VA: 0xD9C948
	public int Count { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x2076048 Offset: 0x2076048 VA: 0x2076048
	public void .ctor() { }

	// RVA: 0x2076050 Offset: 0x2076050 VA: 0x2076050 Slot: 5
	public int get_Count() { }

	// RVA: 0x20760B0 Offset: 0x20760B0 VA: 0x20760B0 Slot: 6
	public object get_SyncRoot() { }

	[ObsoleteAttribute] // RVA: 0xD9A678 Offset: 0xD9A678 VA: 0xD9A678
	// RVA: 0x20760B4 Offset: 0x20760B4 VA: 0x20760B4 Slot: 4
	public void CopyTo(Array array, int index) { }

	[ObsoleteAttribute] // RVA: 0xD9A688 Offset: 0xD9A688 VA: 0xD9A688
	// RVA: 0x207617C Offset: 0x207617C VA: 0x207617C Slot: 7
	public IEnumerator GetEnumerator() { }
}

// Namespace: 
