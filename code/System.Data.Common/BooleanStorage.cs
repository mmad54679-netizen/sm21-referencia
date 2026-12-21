// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331166-331216

internal sealed class BooleanStorage : DataStorage // TypeDefIndex: 5469
{
	// Fields
	private bool[] _values; // 0x50

	// Methods

	// RVA: 0x202C8F4 Offset: 0x202C8F4 VA: 0x202C8F4
	internal void .ctor(DataColumn column) { }

	// RVA: 0x202C9DC Offset: 0x202C9DC VA: 0x202C9DC Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x202CDC8 Offset: 0x202CDC8 VA: 0x202CDC8 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x202CE48 Offset: 0x202CE48 VA: 0x202CE48 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x202CF64 Offset: 0x202CF64 VA: 0x202CF64 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x202D0C4 Offset: 0x202D0C4 VA: 0x202D0C4 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x202D12C Offset: 0x202D12C VA: 0x202D12C Slot: 9
	public override object Get(int record) { }

	// RVA: 0x202D1D8 Offset: 0x202D1D8 VA: 0x202D1D8 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x202D380 Offset: 0x202D380 VA: 0x202D380 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x202D444 Offset: 0x202D444 VA: 0x202D444 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x202D4D8 Offset: 0x202D4D8 VA: 0x202D4D8 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x202D574 Offset: 0x202D574 VA: 0x202D574 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x202D5C4 Offset: 0x202D5C4 VA: 0x202D5C4 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x202D6D4 Offset: 0x202D6D4 VA: 0x202D6D4 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
