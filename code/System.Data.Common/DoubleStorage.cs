// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331699-331749

internal sealed class DoubleStorage : DataStorage // TypeDefIndex: 5477
{
	// Fields
	private double[] _values; // 0x50

	// Methods

	// RVA: 0x20307AC Offset: 0x20307AC VA: 0x20307AC
	internal void .ctor(DataColumn column) { }

	// RVA: 0x2035A8C Offset: 0x2035A8C VA: 0x2035A8C Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x203623C Offset: 0x203623C VA: 0x203623C Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x20362C0 Offset: 0x20362C0 VA: 0x20362C0 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x20363E0 Offset: 0x20363E0 VA: 0x20363E0 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2036538 Offset: 0x2036538 VA: 0x2036538 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x20365A0 Offset: 0x20365A0 VA: 0x20365A0 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2036650 Offset: 0x2036650 VA: 0x2036650 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x20367F4 Offset: 0x20367F4 VA: 0x20367F4 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x20368B8 Offset: 0x20368B8 VA: 0x20368B8 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2036944 Offset: 0x2036944 VA: 0x2036944 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x20369E0 Offset: 0x20369E0 VA: 0x20369E0 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2036A30 Offset: 0x2036A30 VA: 0x2036A30 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2036B40 Offset: 0x2036B40 VA: 0x2036B40 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
