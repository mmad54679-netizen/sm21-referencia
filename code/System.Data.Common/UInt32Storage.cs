// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 333230-333281

internal sealed class UInt32Storage : DataStorage // TypeDefIndex: 5506
{
	// Fields
	private static readonly uint s_defaultValue; // 0x0
	private uint[] _values; // 0x50

	// Methods

	// RVA: 0x2487F18 Offset: 0x2487F18 VA: 0x2487F18
	public void .ctor(DataColumn column) { }

	// RVA: 0x2488018 Offset: 0x2488018 VA: 0x2488018 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x24888C8 Offset: 0x24888C8 VA: 0x24888C8 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x24889AC Offset: 0x24889AC VA: 0x24889AC Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2488AD4 Offset: 0x2488AD4 VA: 0x2488AD4 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2488C28 Offset: 0x2488C28 VA: 0x2488C28 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2488C94 Offset: 0x2488C94 VA: 0x2488C94 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2488D68 Offset: 0x2488D68 VA: 0x2488D68 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2488F14 Offset: 0x2488F14 VA: 0x2488F14 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2488FDC Offset: 0x2488FDC VA: 0x2488FDC Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x248906C Offset: 0x248906C VA: 0x248906C Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2489108 Offset: 0x2489108 VA: 0x2489108 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2489158 Offset: 0x2489158 VA: 0x2489158 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2489268 Offset: 0x2489268 VA: 0x2489268 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
