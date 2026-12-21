// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 88743-88774

internal sealed class BinaryArray // TypeDefIndex: 1124
{
	// Fields
	internal int objectId; // 0x10
	internal int rank; // 0x14
	internal int[] lengthA; // 0x18
	internal int[] lowerBoundA; // 0x20
	internal BinaryTypeEnum binaryTypeEnum; // 0x28
	internal object typeInformation; // 0x30
	internal int assemId; // 0x38
	private BinaryHeaderEnum binaryHeaderEnum; // 0x3C
	internal BinaryArrayTypeEnum binaryArrayTypeEnum; // 0x40

	// Methods

	// RVA: 0x1EEE5BC Offset: 0x1EEE5BC VA: 0x1EEE5BC
	internal void .ctor() { }

	// RVA: 0x1EEE5C4 Offset: 0x1EEE5C4 VA: 0x1EEE5C4
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1EEE5F0 Offset: 0x1EEE5F0 VA: 0x1EEE5F0
	internal void Set(int objectId, int rank, int[] lengthA, int[] lowerBoundA, BinaryTypeEnum binaryTypeEnum, object typeInformation, BinaryArrayTypeEnum binaryArrayTypeEnum, int assemId) { }

	// RVA: 0x1EEE644 Offset: 0x1EEE644 VA: 0x1EEE644 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x1EEEABC Offset: 0x1EEEABC VA: 0x1EEEABC Slot: 5
	public void Read(__BinaryParser input) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
