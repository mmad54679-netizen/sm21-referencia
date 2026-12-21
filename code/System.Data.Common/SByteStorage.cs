// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332019-332069

internal sealed class SByteStorage : DataStorage // TypeDefIndex: 5484
{
	// Fields
	private sbyte[] _values; // 0x50

	// Methods

	// RVA: 0x2030324 Offset: 0x2030324 VA: 0x2030324
	public void .ctor(DataColumn column) { }

	// RVA: 0x203D6BC Offset: 0x203D6BC VA: 0x203D6BC Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x203DF10 Offset: 0x203DF10 VA: 0x203DF10 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x203DFD4 Offset: 0x203DFD4 VA: 0x203DFD4 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x203E0F0 Offset: 0x203E0F0 VA: 0x203E0F0 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x203E24C Offset: 0x203E24C VA: 0x203E24C Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x203E2B4 Offset: 0x203E2B4 VA: 0x203E2B4 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x203E374 Offset: 0x203E374 VA: 0x203E374 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x203E518 Offset: 0x203E518 VA: 0x203E518 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x203E5DC Offset: 0x203E5DC VA: 0x203E5DC Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x203E66C Offset: 0x203E66C VA: 0x203E66C Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x203E708 Offset: 0x203E708 VA: 0x203E708 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x203E758 Offset: 0x203E758 VA: 0x203E758 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x203E868 Offset: 0x203E868 VA: 0x203E868 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
