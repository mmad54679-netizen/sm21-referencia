// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332241-332291

internal sealed class SqlBytesStorage : DataStorage // TypeDefIndex: 5488
{
	// Fields
	private SqlBytes[] _values; // 0x50

	// Methods

	// RVA: 0x246CE10 Offset: 0x246CE10 VA: 0x246CE10
	public void .ctor(DataColumn column) { }

	// RVA: 0x246CEF8 Offset: 0x246CEF8 VA: 0x246CEF8 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x246D12C Offset: 0x246D12C VA: 0x246D12C Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x246D134 Offset: 0x246D134 VA: 0x246D134 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x246D13C Offset: 0x246D13C VA: 0x246D13C Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x246D1C4 Offset: 0x246D1C4 VA: 0x246D1C4 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x246D200 Offset: 0x246D200 VA: 0x246D200 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x246D244 Offset: 0x246D244 VA: 0x246D244 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x246D388 Offset: 0x246D388 VA: 0x246D388 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x246D444 Offset: 0x246D444 VA: 0x246D444 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x246D690 Offset: 0x246D690 VA: 0x246D690 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x246D8A8 Offset: 0x246D8A8 VA: 0x246D8A8 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x246D8F8 Offset: 0x246D8F8 VA: 0x246D8F8 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x246DA40 Offset: 0x246DA40 VA: 0x246DA40 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
