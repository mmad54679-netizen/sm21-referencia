// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332343-332396

internal sealed class SqlDateTimeStorage : DataStorage // TypeDefIndex: 5490
{
	// Fields
	private SqlDateTime[] _values; // 0x50

	// Methods

	// RVA: 0x24747D0 Offset: 0x24747D0 VA: 0x24747D0
	public void .ctor(DataColumn column) { }

	// RVA: 0x247491C Offset: 0x247491C VA: 0x247491C Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2474F60 Offset: 0x2474F60 VA: 0x2474F60 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2474FC4 Offset: 0x2474FC4 VA: 0x2474FC4 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2475088 Offset: 0x2475088 VA: 0x2475088 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2475110 Offset: 0x2475110 VA: 0x2475110 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2475174 Offset: 0x2475174 VA: 0x2475174 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x247521C Offset: 0x247521C VA: 0x247521C Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2475260 Offset: 0x2475260 VA: 0x2475260 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x24752BC Offset: 0x24752BC VA: 0x24752BC Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2475378 Offset: 0x2475378 VA: 0x2475378 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x24755B8 Offset: 0x24755B8 VA: 0x24755B8 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x24757D0 Offset: 0x24757D0 VA: 0x24757D0 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2475820 Offset: 0x2475820 VA: 0x2475820 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2475950 Offset: 0x2475950 VA: 0x2475950 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
