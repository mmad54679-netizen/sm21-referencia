// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332994-333062

internal sealed class SqlUdtStorage : DataStorage // TypeDefIndex: 5502
{
	// Fields
	private object[] _values; // 0x50
	private readonly bool _implementsIXmlSerializable; // 0x58
	private readonly bool _implementsIComparable; // 0x59
	private static readonly Dictionary<Type, object> s_typeToNull; // 0x0

	// Methods

	// RVA: 0x2482F28 Offset: 0x2482F28 VA: 0x2482F28
	public void .ctor(DataColumn column, Type type) { }

	// RVA: 0x2483200 Offset: 0x2483200 VA: 0x2483200
	private void .ctor(DataColumn column, Type type, object nullValue) { }

	// RVA: 0x2482FB0 Offset: 0x2482FB0 VA: 0x2482FB0
	internal static object GetStaticNullForUdtType(Type type) { }

	// RVA: 0x2483370 Offset: 0x2483370 VA: 0x2483370 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2483494 Offset: 0x2483494 VA: 0x2483494 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x24834F0 Offset: 0x24834F0 VA: 0x24834F0 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2483534 Offset: 0x2483534 VA: 0x2483534 Slot: 6
	public override int CompareValueTo(int recordNo1, object value) { }

	// RVA: 0x24837C8 Offset: 0x24837C8 VA: 0x24837C8 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2483860 Offset: 0x2483860 VA: 0x2483860 Slot: 9
	public override object Get(int recordNo) { }

	// RVA: 0x248389C Offset: 0x248389C VA: 0x248389C Slot: 12
	public override void Set(int recordNo, object value) { }

	// RVA: 0x2483A08 Offset: 0x2483A08 VA: 0x2483A08 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2483AD0 Offset: 0x2483AD0 VA: 0x2483AD0 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2483D78 Offset: 0x2483D78 VA: 0x2483D78 Slot: 15
	public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	// RVA: 0x2483FE4 Offset: 0x2483FE4 VA: 0x2483FE4 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x248426C Offset: 0x248426C VA: 0x248426C Slot: 17
	public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	// RVA: 0x24843DC Offset: 0x24843DC VA: 0x24843DC Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x248442C Offset: 0x248442C VA: 0x248442C Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2484574 Offset: 0x2484574 VA: 0x2484574 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }

	// RVA: 0x24845F4 Offset: 0x24845F4 VA: 0x24845F4
	private static void .cctor() { }
}

// Namespace: System.Data.Common
