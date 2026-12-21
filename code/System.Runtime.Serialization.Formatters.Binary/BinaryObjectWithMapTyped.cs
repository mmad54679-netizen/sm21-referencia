// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 88711-88742

internal sealed class BinaryObjectWithMapTyped // TypeDefIndex: 1123
{
	// Fields
	internal BinaryHeaderEnum binaryHeaderEnum; // 0x10
	internal int objectId; // 0x14
	internal string name; // 0x18
	internal int numMembers; // 0x20
	internal string[] memberNames; // 0x28
	internal BinaryTypeEnum[] binaryTypeEnumA; // 0x30
	internal object[] typeInformationA; // 0x38
	internal int[] memberAssemIds; // 0x40
	internal int assemId; // 0x48

	// Methods

	// RVA: 0x1D6E730 Offset: 0x1D6E730 VA: 0x1D6E730
	internal void .ctor() { }

	// RVA: 0x1D6E738 Offset: 0x1D6E738 VA: 0x1D6E738
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D6E764 Offset: 0x1D6E764 VA: 0x1D6E764
	internal void Set(int objectId, string name, int numMembers, string[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, object[] typeInformationA, int[] memberAssemIds, int assemId) { }

	// RVA: 0x1D6E790 Offset: 0x1D6E790 VA: 0x1D6E790 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x1D6E984 Offset: 0x1D6E984 VA: 0x1D6E984 Slot: 5
	public void Read(__BinaryParser input) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
