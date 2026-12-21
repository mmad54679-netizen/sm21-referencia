// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 88383-88403

internal static class BinaryConverter // TypeDefIndex: 1109
{
	// Methods

	// RVA: 0x1EEF1E0 Offset: 0x1EEF1E0 VA: 0x1EEF1E0
	internal static BinaryTypeEnum GetBinaryTypeInfo(Type type, WriteObjectInfo objectInfo, string typeName, ObjectWriter objectWriter, out object typeInformation, out int assemId) { }

	// RVA: 0x1EEF4F0 Offset: 0x1EEF4F0 VA: 0x1EEF4F0
	internal static BinaryTypeEnum GetParserBinaryTypeInfo(Type type, out object typeInformation) { }

	// RVA: 0x1EEE8A4 Offset: 0x1EEE8A4 VA: 0x1EEE8A4
	internal static void WriteTypeInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, int assemId, __BinaryWriter sout) { }

	// RVA: 0x1EEEDE0 Offset: 0x1EEEDE0 VA: 0x1EEEDE0
	internal static object ReadTypeInfo(BinaryTypeEnum binaryTypeEnum, __BinaryParser input, out int assemId) { }

	// RVA: 0x1EEF704 Offset: 0x1EEF704 VA: 0x1EEF704
	internal static void TypeFromInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, ObjectReader objectReader, BinaryAssemblyInfo assemblyInfo, out InternalPrimitiveTypeE primitiveTypeEnum, out string typeString, out Type type, out bool isVariant) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
