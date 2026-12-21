// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332721-332774

internal sealed class SqlMoneyStorage : DataStorage // TypeDefIndex: 5497
{
	// Fields
	private SqlMoney[] _values; // 0x50

	// Methods

	// RVA: 0x247E9AC Offset: 0x247E9AC VA: 0x247E9AC
	public void .ctor(DataColumn column) { }

	// RVA: 0x247EAE8 Offset: 0x247EAE8 VA: 0x247EAE8 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x247FA30 Offset: 0x247FA30 VA: 0x247FA30 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x247FA88 Offset: 0x247FA88 VA: 0x247FA88 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x247FB44 Offset: 0x247FB44 VA: 0x247FB44 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x247FBC8 Offset: 0x247FBC8 VA: 0x247FBC8 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x247FC14 Offset: 0x247FC14 VA: 0x247FC14 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x247FCB0 Offset: 0x247FCB0 VA: 0x247FCB0 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x247FCF0 Offset: 0x247FCF0 VA: 0x247FCF0 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x247FD44 Offset: 0x247FD44 VA: 0x247FD44 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x247FE00 Offset: 0x247FE00 VA: 0x247FE00 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2480034 Offset: 0x2480034 VA: 0x2480034 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x248024C Offset: 0x248024C VA: 0x248024C Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x248029C Offset: 0x248029C VA: 0x248029C Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x24803BC Offset: 0x24803BC VA: 0x24803BC Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
