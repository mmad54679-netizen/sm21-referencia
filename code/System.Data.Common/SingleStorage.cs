// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332943-332993

internal sealed class SingleStorage : DataStorage // TypeDefIndex: 5501
{
	// Fields
	private float[] _values; // 0x50

	// Methods

	// RVA: 0x20306C4 Offset: 0x20306C4 VA: 0x20306C4
	public void .ctor(DataColumn column) { }

	// RVA: 0x203E8F0 Offset: 0x203E8F0 VA: 0x203E8F0 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x203F0AC Offset: 0x203F0AC VA: 0x203F0AC Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x203F130 Offset: 0x203F130 VA: 0x203F130 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x203F250 Offset: 0x203F250 VA: 0x203F250 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x203F3A8 Offset: 0x203F3A8 VA: 0x203F3A8 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x203F410 Offset: 0x203F410 VA: 0x203F410 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x203F4C0 Offset: 0x203F4C0 VA: 0x203F4C0 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x203F664 Offset: 0x203F664 VA: 0x203F664 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x203F728 Offset: 0x203F728 VA: 0x203F728 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x203F7B4 Offset: 0x203F7B4 VA: 0x203F7B4 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x203F850 Offset: 0x203F850 VA: 0x203F850 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x203F8A0 Offset: 0x203F8A0 VA: 0x203F8A0 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x203F9B0 Offset: 0x203F9B0 VA: 0x203F9B0 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
