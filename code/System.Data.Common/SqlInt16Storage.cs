// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332559-332612

internal sealed class SqlInt16Storage : DataStorage // TypeDefIndex: 5494
{
	// Fields
	private SqlInt16[] _values; // 0x50

	// Methods

	// RVA: 0x2479C4C Offset: 0x2479C4C VA: 0x2479C4C
	public void .ctor(DataColumn column) { }

	// RVA: 0x2479D80 Offset: 0x2479D80 VA: 0x2479D80 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x247AC24 Offset: 0x247AC24 VA: 0x247AC24 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x247AC74 Offset: 0x247AC74 VA: 0x247AC74 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x247AD30 Offset: 0x247AD30 VA: 0x247AD30 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x247ADAC Offset: 0x247ADAC VA: 0x247ADAC Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x247ADF4 Offset: 0x247ADF4 VA: 0x247ADF4 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x247AE84 Offset: 0x247AE84 VA: 0x247AE84 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x247AEC4 Offset: 0x247AEC4 VA: 0x247AEC4 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x247AF14 Offset: 0x247AF14 VA: 0x247AF14 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x247AFD0 Offset: 0x247AFD0 VA: 0x247AFD0 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x247B204 Offset: 0x247B204 VA: 0x247B204 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x247B41C Offset: 0x247B41C VA: 0x247B41C Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x247B46C Offset: 0x247B46C VA: 0x247B46C Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x247B57C Offset: 0x247B57C VA: 0x247B57C Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
