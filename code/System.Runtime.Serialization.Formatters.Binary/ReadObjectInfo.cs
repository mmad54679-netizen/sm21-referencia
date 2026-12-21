// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 89595-89683

internal sealed class ReadObjectInfo // TypeDefIndex: 1149
{
	// Fields
	internal int objectInfoId; // 0x10
	internal static int readObjectInfoCounter; // 0x0
	internal Type objectType; // 0x18
	internal ObjectManager objectManager; // 0x20
	internal int count; // 0x28
	internal bool isSi; // 0x2C
	internal bool isNamed; // 0x2D
	internal bool isTyped; // 0x2E
	internal bool bSimpleAssembly; // 0x2F
	internal SerObjectInfoCache cache; // 0x30
	internal string[] wireMemberNames; // 0x38
	internal Type[] wireMemberTypes; // 0x40
	private int lastPosition; // 0x48
	internal ISerializationSurrogate serializationSurrogate; // 0x50
	internal StreamingContext context; // 0x58
	internal List<Type> memberTypesList; // 0x68
	internal SerObjectInfoInit serObjectInfoInit; // 0x70
	internal IFormatterConverter formatterConverter; // 0x78

	// Methods

	// RVA: 0x1D7BBD8 Offset: 0x1D7BBD8 VA: 0x1D7BBD8
	internal void .ctor() { }

	// RVA: 0x1D76088 Offset: 0x1D76088 VA: 0x1D76088
	internal void ObjectEnd() { }

	// RVA: 0x1D72E74 Offset: 0x1D72E74 VA: 0x1D72E74
	internal void PrepareForReuse() { }

	// RVA: 0x1D744EC Offset: 0x1D744EC VA: 0x1D744EC
	internal static ReadObjectInfo Create(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x1D7BC58 Offset: 0x1D7BC58 VA: 0x1D7BC58
	internal void Init(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x1D74580 Offset: 0x1D74580 VA: 0x1D74580
	internal static ReadObjectInfo Create(Type objectType, string[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x1D7BE2C Offset: 0x1D7BE2C VA: 0x1D7BE2C
	internal void Init(Type objectType, string[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	// RVA: 0x1D7BC74 Offset: 0x1D7BC74 VA: 0x1D7BC74
	private void InitReadConstructor(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context) { }

	// RVA: 0x1D7BEE8 Offset: 0x1D7BEE8 VA: 0x1D7BEE8
	private void InitSiRead() { }

	// RVA: 0x1D7BE7C Offset: 0x1D7BE7C VA: 0x1D7BE7C
	private void InitNoMembers() { }

	// RVA: 0x1D7BF5C Offset: 0x1D7BF5C VA: 0x1D7BF5C
	private void InitMemberInfo() { }

	// RVA: 0x1D772AC Offset: 0x1D772AC VA: 0x1D772AC
	internal MemberInfo GetMemberInfo(string name) { }

	// RVA: 0x1D76E4C Offset: 0x1D76E4C VA: 0x1D76E4C
	internal Type GetType(string name) { }

	// RVA: 0x1D76FD0 Offset: 0x1D76FD0 VA: 0x1D76FD0
	internal void AddValue(string name, object value, ref SerializationInfo si, ref object[] memberData) { }

	// RVA: 0x1D72DAC Offset: 0x1D72DAC VA: 0x1D72DAC
	internal void InitDataStore(ref SerializationInfo si, ref object[] memberData) { }

	// RVA: 0x1D770C8 Offset: 0x1D770C8 VA: 0x1D770C8
	internal void RecordFixup(long objectId, string name, long idRef) { }

	// RVA: 0x1D75CEC Offset: 0x1D75CEC VA: 0x1D75CEC
	internal void PopulateObjectMembers(object obj, object[] memberData) { }

	// RVA: 0x1D7C370 Offset: 0x1D7C370 VA: 0x1D7C370
	private int Position(string name) { }

	// RVA: 0x1D72314 Offset: 0x1D72314 VA: 0x1D72314
	internal Type[] GetMemberTypes(string[] inMemberNames, Type objectType) { }

	// RVA: 0x1D7C20C Offset: 0x1D7C20C VA: 0x1D7C20C
	internal Type GetMemberType(MemberInfo objMember) { }

	// RVA: 0x1D7BBE0 Offset: 0x1D7BBE0 VA: 0x1D7BBE0
	private static ReadObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
