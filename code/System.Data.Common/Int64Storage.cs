// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331852-331902

internal sealed class Int64Storage : DataStorage // TypeDefIndex: 5480
{
	// Fields
	private long[] _values; // 0x50

	// Methods

	// RVA: 0x20305DC Offset: 0x20305DC VA: 0x20305DC
	internal void .ctor(DataColumn column) { }

	// RVA: 0x2038FE0 Offset: 0x2038FE0 VA: 0x2038FE0 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2039864 Offset: 0x2039864 VA: 0x2039864 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x20398DC Offset: 0x20398DC VA: 0x20398DC Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x20399E4 Offset: 0x20399E4 VA: 0x20399E4 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2039B40 Offset: 0x2039B40 VA: 0x2039B40 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2039BA8 Offset: 0x2039BA8 VA: 0x2039BA8 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2039C54 Offset: 0x2039C54 VA: 0x2039C54 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2039DF8 Offset: 0x2039DF8 VA: 0x2039DF8 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2039EBC Offset: 0x2039EBC VA: 0x2039EBC Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2039F4C Offset: 0x2039F4C VA: 0x2039F4C Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2039FE8 Offset: 0x2039FE8 VA: 0x2039FE8 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x203A038 Offset: 0x203A038 VA: 0x203A038 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x203A144 Offset: 0x203A144 VA: 0x203A144 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
