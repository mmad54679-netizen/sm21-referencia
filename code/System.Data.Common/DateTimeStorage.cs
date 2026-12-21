// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331592-331646

internal sealed class DateTimeStorage : DataStorage // TypeDefIndex: 5475
{
	// Fields
	private static readonly DateTime s_defaultValue; // 0x0
	private DateTime[] _values; // 0x50

	// Methods

	// RVA: 0x2030990 Offset: 0x2030990 VA: 0x2030990
	internal void .ctor(DataColumn column) { }

	// RVA: 0x2033074 Offset: 0x2033074 VA: 0x2033074 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x20335A4 Offset: 0x20335A4 VA: 0x20335A4 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2033748 Offset: 0x2033748 VA: 0x2033748 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x20338C8 Offset: 0x20338C8 VA: 0x20338C8 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2033A24 Offset: 0x2033A24 VA: 0x2033A24 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2033A8C Offset: 0x2033A8C VA: 0x2033A8C Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2033B98 Offset: 0x2033B98 VA: 0x2033B98 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2033EC8 Offset: 0x2033EC8 VA: 0x2033EC8 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2033F8C Offset: 0x2033F8C VA: 0x2033F8C Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2034054 Offset: 0x2034054 VA: 0x2034054 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2034158 Offset: 0x2034158 VA: 0x2034158 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x20341A8 Offset: 0x20341A8 VA: 0x20341A8 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x20342F8 Offset: 0x20342F8 VA: 0x20342F8 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }

	// RVA: 0x20344C4 Offset: 0x20344C4 VA: 0x20344C4
	private static void .cctor() { }
}

// Namespace: System.Data.Common
