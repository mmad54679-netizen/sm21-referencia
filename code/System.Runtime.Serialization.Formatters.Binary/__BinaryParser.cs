// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 90034-90213

internal sealed class __BinaryParser // TypeDefIndex: 1157
{
	// Fields
	internal ObjectReader objectReader; // 0x10
	internal Stream input; // 0x18
	internal long topId; // 0x20
	internal long headerId; // 0x28
	internal SizedArray objectMapIdTable; // 0x30
	internal SizedArray assemIdToAssemblyTable; // 0x38
	internal SerStack stack; // 0x40
	internal BinaryTypeEnum expectedType; // 0x48
	internal object expectedTypeInformation; // 0x50
	internal ParseRecord PRS; // 0x58
	private BinaryAssemblyInfo systemAssemblyInfo; // 0x60
	private BinaryReader dataReader; // 0x68
	private static Encoding encoding; // 0x0
	private SerStack opPool; // 0x70
	private BinaryObject binaryObject; // 0x78
	private BinaryObjectWithMap bowm; // 0x80
	private BinaryObjectWithMapTyped bowmt; // 0x88
	internal BinaryObjectString objectString; // 0x90
	internal BinaryCrossAppDomainString crossAppDomainString; // 0x98
	internal MemberPrimitiveTyped memberPrimitiveTyped; // 0xA0
	private byte[] byteBuffer; // 0xA8
	internal MemberPrimitiveUnTyped memberPrimitiveUnTyped; // 0xB0
	internal MemberReference memberReference; // 0xB8
	internal ObjectNull objectNull; // 0xC0
	internal static MessageEnd messageEnd; // 0x8

	// Properties
	internal BinaryAssemblyInfo SystemAssemblyInfo { get; }
	internal SizedArray ObjectMapIdTable { get; }
	internal SizedArray AssemIdToAssemblyTable { get; }
	internal ParseRecord prs { get; }

	// Methods

	// RVA: 0x1D7E168 Offset: 0x1D7E168 VA: 0x1D7E168
	internal void .ctor(Stream stream, ObjectReader objectReader) { }

	// RVA: 0x1D7E24C Offset: 0x1D7E24C VA: 0x1D7E24C
	internal BinaryAssemblyInfo get_SystemAssemblyInfo() { }

	// RVA: 0x1D7E2F4 Offset: 0x1D7E2F4 VA: 0x1D7E2F4
	internal SizedArray get_ObjectMapIdTable() { }

	// RVA: 0x1D7E35C Offset: 0x1D7E35C VA: 0x1D7E35C
	internal SizedArray get_AssemIdToAssemblyTable() { }

	// RVA: 0x1D7E3C8 Offset: 0x1D7E3C8 VA: 0x1D7E3C8
	internal ParseRecord get_prs() { }

	// RVA: 0x1D73BBC Offset: 0x1D73BBC VA: 0x1D73BBC
	internal void Run() { }

	// RVA: 0x1D7E434 Offset: 0x1D7E434 VA: 0x1D7E434
	internal void ReadBegin() { }

	// RVA: 0x1D80144 Offset: 0x1D80144 VA: 0x1D80144
	internal void ReadEnd() { }

	// RVA: 0x1D8045C Offset: 0x1D8045C VA: 0x1D8045C
	internal bool ReadBoolean() { }

	// RVA: 0x1D6EC60 Offset: 0x1D6EC60 VA: 0x1D6EC60
	internal byte ReadByte() { }

	// RVA: 0x1D7C924 Offset: 0x1D7C924 VA: 0x1D7C924
	internal byte[] ReadBytes(int length) { }

	// RVA: 0x1D8047C Offset: 0x1D8047C VA: 0x1D8047C
	internal void ReadBytes(byte[] byteA, int offset, int size) { }

	// RVA: 0x1D80504 Offset: 0x1D80504 VA: 0x1D80504
	internal char ReadChar() { }

	// RVA: 0x1D80524 Offset: 0x1D80524 VA: 0x1D80524
	internal char[] ReadChars(int length) { }

	// RVA: 0x1D80548 Offset: 0x1D80548 VA: 0x1D80548
	internal Decimal ReadDecimal() { }

	// RVA: 0x1D80608 Offset: 0x1D80608 VA: 0x1D80608
	internal float ReadSingle() { }

	// RVA: 0x1D8062C Offset: 0x1D8062C VA: 0x1D8062C
	internal double ReadDouble() { }

	// RVA: 0x1D80650 Offset: 0x1D80650 VA: 0x1D80650
	internal short ReadInt16() { }

	// RVA: 0x1D6E2C8 Offset: 0x1D6E2C8 VA: 0x1D6E2C8
	internal int ReadInt32() { }

	// RVA: 0x1D80674 Offset: 0x1D80674 VA: 0x1D80674
	internal long ReadInt64() { }

	// RVA: 0x1D80698 Offset: 0x1D80698 VA: 0x1D80698
	internal sbyte ReadSByte() { }

	// RVA: 0x1D6E3FC Offset: 0x1D6E3FC VA: 0x1D6E3FC
	internal string ReadString() { }

	// RVA: 0x1D806B8 Offset: 0x1D806B8 VA: 0x1D806B8
	internal TimeSpan ReadTimeSpan() { }

	// RVA: 0x1D806DC Offset: 0x1D806DC VA: 0x1D806DC
	internal DateTime ReadDateTime() { }

	// RVA: 0x1D80768 Offset: 0x1D80768 VA: 0x1D80768
	internal ushort ReadUInt16() { }

	// RVA: 0x1D8078C Offset: 0x1D8078C VA: 0x1D8078C
	internal uint ReadUInt32() { }

	// RVA: 0x1D807B0 Offset: 0x1D807B0 VA: 0x1D807B0
	internal ulong ReadUInt64() { }

	// RVA: 0x1D7E438 Offset: 0x1D7E438 VA: 0x1D7E438
	internal void ReadSerializationHeaderRecord() { }

	// RVA: 0x1D7E4F8 Offset: 0x1D7E4F8 VA: 0x1D7E4F8
	internal void ReadAssembly(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D7E73C Offset: 0x1D7E73C VA: 0x1D7E73C
	private void ReadObject() { }

	// RVA: 0x1D7EA94 Offset: 0x1D7EA94 VA: 0x1D7EA94
	internal void ReadCrossAppDomainMap() { }

	// RVA: 0x1D7EC34 Offset: 0x1D7EC34 VA: 0x1D7EC34
	internal void ReadObjectWithMap(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D80880 Offset: 0x1D80880 VA: 0x1D80880
	private void ReadObjectWithMap(BinaryObjectWithMap record) { }

	// RVA: 0x1D7ECDC Offset: 0x1D7ECDC VA: 0x1D7ECDC
	internal void ReadObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D80C90 Offset: 0x1D80C90 VA: 0x1D80C90
	private void ReadObjectWithMapTyped(BinaryObjectWithMapTyped record) { }

	// RVA: 0x1D7ED7C Offset: 0x1D7ED7C VA: 0x1D7ED7C
	private void ReadObjectString(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D7F888 Offset: 0x1D7F888 VA: 0x1D7F888
	private void ReadMemberPrimitiveTyped() { }

	// RVA: 0x1D7F2BC Offset: 0x1D7F2BC VA: 0x1D7F2BC
	private void ReadArray(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D810D8 Offset: 0x1D810D8 VA: 0x1D810D8
	private void ReadArrayAsBytes(ParseRecord pr) { }

	// RVA: 0x1D80148 Offset: 0x1D80148 VA: 0x1D80148
	private void ReadMemberPrimitiveUnTyped() { }

	// RVA: 0x1D7FBF8 Offset: 0x1D7FBF8 VA: 0x1D7FBF8
	private void ReadMemberReference() { }

	// RVA: 0x1D7FDDC Offset: 0x1D7FDDC VA: 0x1D7FDDC
	private void ReadObjectNull(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x1D7FFD8 Offset: 0x1D7FFD8 VA: 0x1D7FFD8
	private void ReadMessageEnd() { }

	// RVA: 0x1D719BC Offset: 0x1D719BC VA: 0x1D719BC
	internal object ReadValue(InternalPrimitiveTypeE code) { }

	// RVA: 0x1D807D4 Offset: 0x1D807D4 VA: 0x1D807D4
	private ObjectProgress GetOp() { }

	// RVA: 0x1D803D0 Offset: 0x1D803D0 VA: 0x1D803D0
	private void PutOp(ObjectProgress op) { }

	// RVA: 0x1D8141C Offset: 0x1D8141C VA: 0x1D8141C
	private static void .cctor() { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
