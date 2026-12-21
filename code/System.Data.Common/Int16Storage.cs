// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331750-331800

internal sealed class Int16Storage : DataStorage // TypeDefIndex: 5478
{
	// Fields
	private short[] _values; // 0x50

	// Methods

	// RVA: 0x203040C Offset: 0x203040C VA: 0x203040C
	internal void .ctor(DataColumn column) { }

	// RVA: 0x2036BC8 Offset: 0x2036BC8 VA: 0x2036BC8 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2037470 Offset: 0x2037470 VA: 0x2037470 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x20374DC Offset: 0x20374DC VA: 0x20374DC Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x20375E4 Offset: 0x20375E4 VA: 0x20375E4 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2037740 Offset: 0x2037740 VA: 0x2037740 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x20377A8 Offset: 0x20377A8 VA: 0x20377A8 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2037854 Offset: 0x2037854 VA: 0x2037854 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x20379F8 Offset: 0x20379F8 VA: 0x20379F8 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2037ABC Offset: 0x2037ABC VA: 0x2037ABC Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2037B4C Offset: 0x2037B4C VA: 0x2037B4C Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2037BE8 Offset: 0x2037BE8 VA: 0x2037BE8 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2037C38 Offset: 0x2037C38 VA: 0x2037C38 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2037D44 Offset: 0x2037D44 VA: 0x2037D44 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
