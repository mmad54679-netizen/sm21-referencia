// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332451-332504

internal sealed class SqlDoubleStorage : DataStorage // TypeDefIndex: 5492
{
	// Fields
	private SqlDouble[] _values; // 0x50

	// Methods

	// RVA: 0x24775F0 Offset: 0x24775F0 VA: 0x24775F0
	public void .ctor(DataColumn column) { }

	// RVA: 0x247772C Offset: 0x247772C VA: 0x247772C Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x24784D4 Offset: 0x24784D4 VA: 0x24784D4 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x247852C Offset: 0x247852C VA: 0x247852C Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x24785E8 Offset: 0x24785E8 VA: 0x24785E8 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x247866C Offset: 0x247866C VA: 0x247866C Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x24786B8 Offset: 0x24786B8 VA: 0x24786B8 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2478754 Offset: 0x2478754 VA: 0x2478754 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2478794 Offset: 0x2478794 VA: 0x2478794 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x24787E8 Offset: 0x24787E8 VA: 0x24787E8 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x24788A4 Offset: 0x24788A4 VA: 0x24788A4 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2478AD8 Offset: 0x2478AD8 VA: 0x2478AD8 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2478CF0 Offset: 0x2478CF0 VA: 0x2478CF0 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2478D40 Offset: 0x2478D40 VA: 0x2478D40 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2478E60 Offset: 0x2478E60 VA: 0x2478E60 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
