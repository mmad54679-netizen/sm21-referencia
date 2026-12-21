// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 88438-88470

internal sealed class SerializationHeaderRecord // TypeDefIndex: 1112
{
	// Fields
	internal int binaryFormatterMajorVersion; // 0x10
	internal int binaryFormatterMinorVersion; // 0x14
	internal BinaryHeaderEnum binaryHeaderEnum; // 0x18
	internal int topId; // 0x1C
	internal int headerId; // 0x20
	internal int majorVersion; // 0x24
	internal int minorVersion; // 0x28

	// Methods

	// RVA: 0x1D7C5CC Offset: 0x1D7C5CC VA: 0x1D7C5CC
	internal void .ctor() { }

	// RVA: 0x1D7C5DC Offset: 0x1D7C5DC VA: 0x1D7C5DC
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum, int topId, int headerId, int majorVersion, int minorVersion) { }

	// RVA: 0x1D7C638 Offset: 0x1D7C638 VA: 0x1D7C638 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x1D7C6EC Offset: 0x1D7C6EC VA: 0x1D7C6EC
	private static int GetInt32(byte[] buffer, int index) { }

	// RVA: 0x1D7C76C Offset: 0x1D7C76C VA: 0x1D7C76C Slot: 5
	public void Read(__BinaryParser input) { }

	// RVA: 0x1D7C948 Offset: 0x1D7C948 VA: 0x1D7C948
	public void Dump() { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
