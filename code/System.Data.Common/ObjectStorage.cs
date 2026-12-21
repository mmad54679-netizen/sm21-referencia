// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331903-331985

internal sealed class ObjectStorage : DataStorage // TypeDefIndex: 5481
{
	// Fields
	private static readonly object s_defaultValue; // 0x0
	private object[] _values; // 0x50
	private readonly bool _implementsIXmlSerializable; // 0x58
	private static readonly object s_tempAssemblyCacheLock; // 0x8
	private static Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer> s_tempAssemblyCache; // 0x10
	private static readonly XmlSerializerFactory s_serializerFactory; // 0x18

	// Methods

	// RVA: 0x2030198 Offset: 0x2030198 VA: 0x2030198
	internal void .ctor(DataColumn column, Type type) { }

	// RVA: 0x203A1CC Offset: 0x203A1CC VA: 0x203A1CC Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x203A228 Offset: 0x203A228 VA: 0x203A228 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x203A8AC Offset: 0x203A8AC VA: 0x203A8AC Slot: 6
	public override int CompareValueTo(int recordNo1, object value) { }

	// RVA: 0x203AA9C Offset: 0x203AA9C VA: 0x203AA9C
	private int CompareTo(object valueNo1, object valueNo2) { }

	// RVA: 0x203A3FC Offset: 0x203A3FC VA: 0x203A3FC
	private int CompareWithFamilies(object valueNo1, object valueNo2) { }

	// RVA: 0x203AD8C Offset: 0x203AD8C VA: 0x203AD8C Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x203AE14 Offset: 0x203AE14 VA: 0x203AE14 Slot: 9
	public override object Get(int recordNo) { }

	// RVA: 0x203AC8C Offset: 0x203AC8C VA: 0x203AC8C
	private ObjectStorage.Families GetFamily(Type dataType) { }

	// RVA: 0x203AE5C Offset: 0x203AE5C VA: 0x203AE5C Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x203AEA0 Offset: 0x203AEA0 VA: 0x203AEA0 Slot: 12
	public override void Set(int recordNo, object value) { }

	// RVA: 0x203B7C0 Offset: 0x203B7C0 VA: 0x203B7C0 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x203B87C Offset: 0x203B87C VA: 0x203B87C Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x203BD78 Offset: 0x203BD78 VA: 0x203BD78 Slot: 15
	public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	// RVA: 0x203C8E8 Offset: 0x203C8E8 VA: 0x203C8E8 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x203CE78 Offset: 0x203CE78 VA: 0x203CE78 Slot: 17
	public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	// RVA: 0x203CFE8 Offset: 0x203CFE8 VA: 0x203CFE8 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x203D038 Offset: 0x203D038 VA: 0x203D038 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x203D244 Offset: 0x203D244 VA: 0x203D244 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }

	// RVA: 0x2031300 Offset: 0x2031300 VA: 0x2031300
	internal static void VerifyIDynamicMetaObjectProvider(Type type) { }

	// RVA: 0x203BCF4 Offset: 0x203BCF4 VA: 0x203BCF4
	internal static XmlSerializer GetXmlSerializer(Type type) { }

	// RVA: 0x203C3FC Offset: 0x203C3FC VA: 0x203C3FC
	internal static XmlSerializer GetXmlSerializer(Type type, XmlRootAttribute attribute) { }

	// RVA: 0x203D3E4 Offset: 0x203D3E4 VA: 0x203D3E4
	private static void .cctor() { }
}

// Namespace: 
