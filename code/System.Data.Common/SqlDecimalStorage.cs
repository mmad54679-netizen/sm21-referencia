// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332397-332450

internal sealed class SqlDecimalStorage : DataStorage // TypeDefIndex: 5491
{
	// Fields
	private SqlDecimal[] _values; // 0x50

	// Methods

	// RVA: 0x24759D0 Offset: 0x24759D0 VA: 0x24759D0
	public void .ctor(DataColumn column) { }

	// RVA: 0x2475B1C Offset: 0x2475B1C VA: 0x2475B1C Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2476AF8 Offset: 0x2476AF8 VA: 0x2476AF8 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2476B7C Offset: 0x2476B7C VA: 0x2476B7C Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2476C58 Offset: 0x2476C58 VA: 0x2476C58 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2476CE8 Offset: 0x2476CE8 VA: 0x2476CE8 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2476D5C Offset: 0x2476D5C VA: 0x2476D5C Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2476E00 Offset: 0x2476E00 VA: 0x2476E00 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2476E44 Offset: 0x2476E44 VA: 0x2476E44 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2476EC0 Offset: 0x2476EC0 VA: 0x2476EC0 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2476F7C Offset: 0x2476F7C VA: 0x2476F7C Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x24771BC Offset: 0x24771BC VA: 0x24771BC Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x24773D4 Offset: 0x24773D4 VA: 0x24773D4 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2477424 Offset: 0x2477424 VA: 0x2477424 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2477570 Offset: 0x2477570 VA: 0x2477570 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
