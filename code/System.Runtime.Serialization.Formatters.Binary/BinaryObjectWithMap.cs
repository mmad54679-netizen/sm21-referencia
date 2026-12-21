// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 88679-88710

internal sealed class BinaryObjectWithMap // TypeDefIndex: 1122
{
	// Fields
	internal BinaryHeaderEnum binaryHeaderEnum; // 0x10
	internal int objectId; // 0x14
	internal string name; // 0x18
	internal int numMembers; // 0x20
	internal string[] memberNames; // 0x28
	internal int assemId; // 0x30

	// Methods

	// RVA: 0x1D6E424 Offset: 0x1D6E424 VA: 0x1D6E424
	internal void .ctor() { }

	// RVA: 0x1D6E42C Offset: 0x1D6E42C VA: 0x1D6E42C
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D6E458 Offset: 0x1D6E458 VA: 0x1D6E458
	internal void Set(int objectId, string name, int numMembers, string[] memberNames, int assemId) { }

	// RVA: 0x1D6E47C Offset: 0x1D6E47C VA: 0x1D6E47C Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x1D6E5A8 Offset: 0x1D6E5A8 VA: 0x1D6E5A8 Slot: 5
	public void Read(__BinaryParser input) { }

	// RVA: 0x1D6E72C Offset: 0x1D6E72C VA: 0x1D6E72C
	public void Dump() { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
