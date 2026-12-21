// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332613-332666

internal sealed class SqlInt32Storage : DataStorage // TypeDefIndex: 5495
{
	// Fields
	private SqlInt32[] _values; // 0x50

	// Methods

	// RVA: 0x247B5FC Offset: 0x247B5FC VA: 0x247B5FC
	public void .ctor(DataColumn column) { }

	// RVA: 0x247B738 Offset: 0x247B738 VA: 0x247B738 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x247C5A0 Offset: 0x247C5A0 VA: 0x247C5A0 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x247C5F0 Offset: 0x247C5F0 VA: 0x247C5F0 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x247C6AC Offset: 0x247C6AC VA: 0x247C6AC Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x247C728 Offset: 0x247C728 VA: 0x247C728 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x247C770 Offset: 0x247C770 VA: 0x247C770 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x247C800 Offset: 0x247C800 VA: 0x247C800 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x247C840 Offset: 0x247C840 VA: 0x247C840 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x247C890 Offset: 0x247C890 VA: 0x247C890 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x247C94C Offset: 0x247C94C VA: 0x247C94C Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x247CB80 Offset: 0x247CB80 VA: 0x247CB80 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x247CD98 Offset: 0x247CD98 VA: 0x247CD98 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x247CDE8 Offset: 0x247CDE8 VA: 0x247CDE8 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x247CEF8 Offset: 0x247CEF8 VA: 0x247CEF8 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
