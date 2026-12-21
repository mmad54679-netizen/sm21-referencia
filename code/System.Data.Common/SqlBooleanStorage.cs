// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332889-332942

internal sealed class SqlBooleanStorage : DataStorage // TypeDefIndex: 5500
{
	// Fields
	private SqlBoolean[] _values; // 0x50

	// Methods

	// RVA: 0x246A0A8 Offset: 0x246A0A8 VA: 0x246A0A8
	public void .ctor(DataColumn column) { }

	// RVA: 0x246A1E4 Offset: 0x246A1E4 VA: 0x246A1E4 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x246A6D0 Offset: 0x246A6D0 VA: 0x246A6D0 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x246A720 Offset: 0x246A720 VA: 0x246A720 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x246A7DC Offset: 0x246A7DC VA: 0x246A7DC Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x246AA3C Offset: 0x246AA3C VA: 0x246AA3C Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x246AA84 Offset: 0x246AA84 VA: 0x246AA84 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x246AB14 Offset: 0x246AB14 VA: 0x246AB14 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x246AB54 Offset: 0x246AB54 VA: 0x246AB54 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x246ABA4 Offset: 0x246ABA4 VA: 0x246ABA4 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x246AC60 Offset: 0x246AC60 VA: 0x246AC60 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x246AE94 Offset: 0x246AE94 VA: 0x246AE94 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x246B0AC Offset: 0x246B0AC VA: 0x246B0AC Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x246B0FC Offset: 0x246B0FC VA: 0x246B0FC Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x246B20C Offset: 0x246B20C VA: 0x246B20C Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
