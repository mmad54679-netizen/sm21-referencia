// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331537-331591

internal sealed class DateTimeOffsetStorage : DataStorage // TypeDefIndex: 5474
{
	// Fields
	private static readonly DateTimeOffset s_defaultValue; // 0x0
	private DateTimeOffset[] _values; // 0x50

	// Methods

	// RVA: 0x2030AA8 Offset: 0x2030AA8 VA: 0x2030AA8
	internal void .ctor(DataColumn column) { }

	// RVA: 0x2031FD8 Offset: 0x2031FD8 VA: 0x2031FD8 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2032520 Offset: 0x2032520 VA: 0x2032520 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2032700 Offset: 0x2032700 VA: 0x2032700 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x203289C Offset: 0x203289C VA: 0x203289C Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2032950 Offset: 0x2032950 VA: 0x2032950 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x20329BC Offset: 0x20329BC VA: 0x20329BC Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2032AE4 Offset: 0x2032AE4 VA: 0x2032AE4 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2032C10 Offset: 0x2032C10 VA: 0x2032C10 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2032CD4 Offset: 0x2032CD4 VA: 0x2032CD4 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2032D64 Offset: 0x2032D64 VA: 0x2032D64 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2032E04 Offset: 0x2032E04 VA: 0x2032E04 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2032E54 Offset: 0x2032E54 VA: 0x2032E54 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2032F70 Offset: 0x2032F70 VA: 0x2032F70 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }

	// RVA: 0x2032FF8 Offset: 0x2032FF8 VA: 0x2032FF8
	private static void .cctor() { }
}

// Namespace: System.Data.Common
