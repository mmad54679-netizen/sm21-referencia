// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 89516-89594

internal sealed class WriteObjectInfo // TypeDefIndex: 1148
{
	// Fields
	internal int objectInfoId; // 0x10
	internal object obj; // 0x18
	internal Type objectType; // 0x20
	internal bool isSi; // 0x28
	internal bool isNamed; // 0x29
	internal bool isTyped; // 0x2A
	internal bool isArray; // 0x2B
	internal SerializationInfo si; // 0x30
	internal SerObjectInfoCache cache; // 0x38
	internal object[] memberData; // 0x40
	internal ISerializationSurrogate serializationSurrogate; // 0x48
	internal StreamingContext context; // 0x50
	internal SerObjectInfoInit serObjectInfoInit; // 0x60
	internal long objectId; // 0x68
	internal long assemId; // 0x70
	private string binderTypeName; // 0x78
	private string binderAssemblyString; // 0x80

	// Methods

	// RVA: 0x1D7CF08 Offset: 0x1D7CF08 VA: 0x1D7CF08
	internal void .ctor() { }

	// RVA: 0x1D78B70 Offset: 0x1D78B70 VA: 0x1D78B70
	internal void ObjectEnd() { }

	// RVA: 0x1D7CF30 Offset: 0x1D7CF30 VA: 0x1D7CF30
	private void InternalInit() { }

	// RVA: 0x1D784B0 Offset: 0x1D784B0 VA: 0x1D784B0
	internal static WriteObjectInfo Serialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder) { }

	// RVA: 0x1D7D024 Offset: 0x1D7D024 VA: 0x1D7D024
	internal void InitSerialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder) { }

	// RVA: 0x1D796A4 Offset: 0x1D796A4 VA: 0x1D796A4
	internal static WriteObjectInfo Serialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder) { }

	// RVA: 0x1D7DD30 Offset: 0x1D7DD30 VA: 0x1D7DD30
	internal void InitSerialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder) { }

	// RVA: 0x1D7D60C Offset: 0x1D7D60C VA: 0x1D7D60C
	private void InitSiWrite() { }

	// RVA: 0x1D7D8FC Offset: 0x1D7D8FC VA: 0x1D7D8FC
	private static void CheckTypeForwardedFrom(SerObjectInfoCache cache, Type objectType, string binderAssemblyString) { }

	// RVA: 0x1D7D4FC Offset: 0x1D7D4FC VA: 0x1D7D4FC
	private void InitNoMembers() { }

	// RVA: 0x1D7DA64 Offset: 0x1D7DA64 VA: 0x1D7DA64
	private void InitMemberInfo() { }

	// RVA: 0x1D7B798 Offset: 0x1D7B798 VA: 0x1D7B798
	internal string GetTypeFullName() { }

	// RVA: 0x1D7B7C4 Offset: 0x1D7B7C4 VA: 0x1D7B7C4
	internal string GetAssemblyString() { }

	// RVA: 0x1D7D5E4 Offset: 0x1D7D5E4 VA: 0x1D7D5E4
	private void InvokeSerializationBinder(SerializationBinder binder) { }

	// RVA: 0x1D7E004 Offset: 0x1D7E004 VA: 0x1D7E004
	internal Type GetMemberType(MemberInfo objMember) { }

	// RVA: 0x1D79500 Offset: 0x1D79500 VA: 0x1D79500
	internal void GetMemberInfo(out string[] outMemberNames, out Type[] outMemberTypes, out object[] outMemberData) { }

	// RVA: 0x1D7CF4C Offset: 0x1D7CF4C VA: 0x1D7CF4C
	private static WriteObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit) { }

	// RVA: 0x1D7CF10 Offset: 0x1D7CF10 VA: 0x1D7CF10
	private static void PutObjectInfo(SerObjectInfoInit serObjectInfoInit, WriteObjectInfo objectInfo) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
