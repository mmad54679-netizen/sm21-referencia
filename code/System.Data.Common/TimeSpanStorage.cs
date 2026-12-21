// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 333120-333177

internal sealed class TimeSpanStorage : DataStorage // TypeDefIndex: 5504
{
	// Fields
	private static readonly TimeSpan s_defaultValue; // 0x0
	private TimeSpan[] _values; // 0x50

	// Methods

	// RVA: 0x2485128 Offset: 0x2485128 VA: 0x2485128
	public void .ctor(DataColumn column) { }

	// RVA: 0x2485244 Offset: 0x2485244 VA: 0x2485244 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2485EA4 Offset: 0x2485EA4 VA: 0x2485EA4 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x248604C Offset: 0x248604C VA: 0x248604C Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x24861C8 Offset: 0x24861C8 VA: 0x24861C8
	private static TimeSpan ConvertToTimeSpan(object value) { }

	// RVA: 0x24863C0 Offset: 0x24863C0 VA: 0x24863C0 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2486470 Offset: 0x2486470 VA: 0x2486470 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x24864DC Offset: 0x24864DC VA: 0x24864DC Slot: 9
	public override object Get(int record) { }

	// RVA: 0x24865F0 Offset: 0x24865F0 VA: 0x24865F0 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x24866FC Offset: 0x24866FC VA: 0x24866FC Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x24867C4 Offset: 0x24867C4 VA: 0x24867C4 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2486854 Offset: 0x2486854 VA: 0x2486854 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x24868F0 Offset: 0x24868F0 VA: 0x24868F0 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2486940 Offset: 0x2486940 VA: 0x2486940 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2486A50 Offset: 0x2486A50 VA: 0x2486A50 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }

	// RVA: 0x2486AD8 Offset: 0x2486AD8 VA: 0x2486AD8
	private static void .cctor() { }
}

// Namespace: System.Data.Common
