// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 89328-89497

internal sealed class __BinaryWriter // TypeDefIndex: 1146
{
	// Fields
	internal Stream sout; // 0x10
	internal FormatterTypeStyle formatterTypeStyle; // 0x18
	internal Hashtable objectMapTable; // 0x20
	internal ObjectWriter objectWriter; // 0x28
	internal BinaryWriter dataWriter; // 0x30
	internal int m_nestedObjectCount; // 0x38
	private int nullCount; // 0x3C
	internal BinaryMethodCall binaryMethodCall; // 0x40
	internal BinaryMethodReturn binaryMethodReturn; // 0x48
	internal BinaryObject binaryObject; // 0x50
	internal BinaryObjectWithMap binaryObjectWithMap; // 0x58
	internal BinaryObjectWithMapTyped binaryObjectWithMapTyped; // 0x60
	internal BinaryObjectString binaryObjectString; // 0x68
	internal BinaryArray binaryArray; // 0x70
	private byte[] byteBuffer; // 0x78
	private int chunkSize; // 0x80
	internal MemberPrimitiveUnTyped memberPrimitiveUnTyped; // 0x88
	internal MemberPrimitiveTyped memberPrimitiveTyped; // 0x90
	internal ObjectNull objectNull; // 0x98
	internal MemberReference memberReference; // 0xA0
	internal BinaryAssembly binaryAssembly; // 0xA8

	// Methods

	// RVA: 0x1D81490 Offset: 0x1D81490 VA: 0x1D81490
	internal void .ctor(Stream sout, ObjectWriter objectWriter, FormatterTypeStyle formatterTypeStyle) { }

	// RVA: 0x1D78170 Offset: 0x1D78170 VA: 0x1D78170
	internal void WriteBegin() { }

	// RVA: 0x1D782FC Offset: 0x1D782FC VA: 0x1D782FC
	internal void WriteEnd() { }

	// RVA: 0x1D81548 Offset: 0x1D81548 VA: 0x1D81548
	internal void WriteBoolean(bool value) { }

	// RVA: 0x1D6DDB0 Offset: 0x1D6DDB0 VA: 0x1D6DDB0
	internal void WriteByte(byte value) { }

	// RVA: 0x1D8156C Offset: 0x1D8156C VA: 0x1D8156C
	private void WriteBytes(byte[] value) { }

	// RVA: 0x1D8158C Offset: 0x1D8158C VA: 0x1D8158C
	private void WriteBytes(byte[] byteA, int offset, int size) { }

	// RVA: 0x1D815B0 Offset: 0x1D815B0 VA: 0x1D815B0
	internal void WriteChar(char value) { }

	// RVA: 0x1D815D4 Offset: 0x1D815D4 VA: 0x1D815D4
	internal void WriteChars(char[] value) { }

	// RVA: 0x1D815F8 Offset: 0x1D815F8 VA: 0x1D815F8
	internal void WriteDecimal(Decimal value) { }

	// RVA: 0x1D816A0 Offset: 0x1D816A0 VA: 0x1D816A0
	internal void WriteSingle(float value) { }

	// RVA: 0x1D816C4 Offset: 0x1D816C4 VA: 0x1D816C4
	internal void WriteDouble(double value) { }

	// RVA: 0x1D816E8 Offset: 0x1D816E8 VA: 0x1D816E8
	internal void WriteInt16(short value) { }

	// RVA: 0x1D6DDD0 Offset: 0x1D6DDD0 VA: 0x1D6DDD0
	internal void WriteInt32(int value) { }

	// RVA: 0x1D8170C Offset: 0x1D8170C VA: 0x1D8170C
	internal void WriteInt64(long value) { }

	// RVA: 0x1D81730 Offset: 0x1D81730 VA: 0x1D81730
	internal void WriteSByte(sbyte value) { }

	// RVA: 0x1D6E378 Offset: 0x1D6E378 VA: 0x1D6E378
	internal void WriteString(string value) { }

	// RVA: 0x1D81750 Offset: 0x1D81750 VA: 0x1D81750
	internal void WriteTimeSpan(TimeSpan value) { }

	// RVA: 0x1D81774 Offset: 0x1D81774 VA: 0x1D81774
	internal void WriteDateTime(DateTime value) { }

	// RVA: 0x1D81798 Offset: 0x1D81798 VA: 0x1D81798
	internal void WriteUInt16(ushort value) { }

	// RVA: 0x1D817BC Offset: 0x1D817BC VA: 0x1D817BC
	internal void WriteUInt32(uint value) { }

	// RVA: 0x1D817E0 Offset: 0x1D817E0 VA: 0x1D817E0
	internal void WriteUInt64(ulong value) { }

	// RVA: 0x1D79F44 Offset: 0x1D79F44 VA: 0x1D79F44
	internal void WriteObjectEnd(NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x1D78294 Offset: 0x1D78294 VA: 0x1D78294
	internal void WriteSerializationHeaderEnd() { }

	// RVA: 0x1D7B598 Offset: 0x1D7B598 VA: 0x1D7B598
	internal void WriteSerializationHeader(int topId, int headerId, int minorVersion, int majorVersion) { }

	// RVA: 0x1D78194 Offset: 0x1D78194 VA: 0x1D78194
	internal void WriteMethodCall() { }

	// RVA: 0x1D78214 Offset: 0x1D78214 VA: 0x1D78214
	internal void WriteMethodReturn() { }

	// RVA: 0x1D79998 Offset: 0x1D79998 VA: 0x1D79998
	internal void WriteObject(NameInfo nameInfo, NameInfo typeNameInfo, int numMembers, string[] memberNames, Type[] memberTypes, WriteObjectInfo[] memberObjectInfos) { }

	// RVA: 0x1D78D04 Offset: 0x1D78D04 VA: 0x1D78D04
	internal void WriteObjectString(int objectId, string value) { }

	// RVA: 0x1D7A654 Offset: 0x1D7A654 VA: 0x1D7A654
	internal void WriteSingleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, Array array) { }

	// RVA: 0x1D8189C Offset: 0x1D8189C VA: 0x1D8189C
	private void WriteArrayAsBytes(Array array, int typeLength) { }

	// RVA: 0x1D7ABC8 Offset: 0x1D7ABC8 VA: 0x1D7ABC8
	internal void WriteJaggedArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound) { }

	// RVA: 0x1D7AD6C Offset: 0x1D7AD6C VA: 0x1D7AD6C
	internal void WriteRectangleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int rank, int[] lengthA, int[] lowerBoundA) { }

	// RVA: 0x1D7A5E8 Offset: 0x1D7A5E8 VA: 0x1D7A5E8
	internal void WriteObjectByteArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, byte[] byteA) { }

	// RVA: 0x1D7B2D4 Offset: 0x1D7B2D4 VA: 0x1D7B2D4
	internal void WriteMember(NameInfo memberNameInfo, NameInfo typeNameInfo, object value) { }

	// RVA: 0x1D7B4EC Offset: 0x1D7B4EC VA: 0x1D7B4EC
	internal void WriteNullMember(NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x1D7B3E4 Offset: 0x1D7B3E4 VA: 0x1D7B3E4
	internal void WriteMemberObjectRef(NameInfo memberNameInfo, int idRef) { }

	// RVA: 0x1D7A4CC Offset: 0x1D7A4CC VA: 0x1D7A4CC
	internal void WriteMemberNested(NameInfo memberNameInfo) { }

	// RVA: 0x1D7B480 Offset: 0x1D7B480 VA: 0x1D7B480
	internal void WriteMemberString(NameInfo memberNameInfo, NameInfo typeNameInfo, string value) { }

	// RVA: 0x1D7B290 Offset: 0x1D7B290 VA: 0x1D7B290
	internal void WriteItem(NameInfo itemNameInfo, NameInfo typeNameInfo, object value) { }

	// RVA: 0x1D7B4DC Offset: 0x1D7B4DC VA: 0x1D7B4DC
	internal void WriteNullItem(NameInfo itemNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x1D7B4CC Offset: 0x1D7B4CC VA: 0x1D7B4CC
	internal void WriteDelayedNullItem() { }

	// RVA: 0x1D7ABC4 Offset: 0x1D7ABC4 VA: 0x1D7ABC4
	internal void WriteItemEnd() { }

	// RVA: 0x1D81804 Offset: 0x1D81804 VA: 0x1D81804
	private void InternalWriteItemNull() { }

	// RVA: 0x1D7B154 Offset: 0x1D7B154 VA: 0x1D7B154
	internal void WriteItemObjectRef(NameInfo nameInfo, int idRef) { }

	// RVA: 0x1D7B7F0 Offset: 0x1D7B7F0 VA: 0x1D7B7F0
	internal void WriteAssembly(Type type, string assemblyString, int assemId, bool isNew) { }

	// RVA: 0x1D70BC8 Offset: 0x1D70BC8 VA: 0x1D70BC8
	internal void WriteValue(InternalPrimitiveTypeE code, object value) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
