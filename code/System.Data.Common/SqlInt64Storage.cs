// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332667-332720

internal sealed class SqlInt64Storage : DataStorage // TypeDefIndex: 5496
{
	// Fields
	private SqlInt64[] _values; // 0x50

	// Methods

	// RVA: 0x247CF78 Offset: 0x247CF78 VA: 0x247CF78
	public void .ctor(DataColumn column) { }

	// RVA: 0x247D0B4 Offset: 0x247D0B4 VA: 0x247D0B4 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x247DFA0 Offset: 0x247DFA0 VA: 0x247DFA0 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x247DFF8 Offset: 0x247DFF8 VA: 0x247DFF8 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x247E0B4 Offset: 0x247E0B4 VA: 0x247E0B4 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x247E138 Offset: 0x247E138 VA: 0x247E138 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x247E184 Offset: 0x247E184 VA: 0x247E184 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x247E220 Offset: 0x247E220 VA: 0x247E220 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x247E260 Offset: 0x247E260 VA: 0x247E260 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x247E2B4 Offset: 0x247E2B4 VA: 0x247E2B4 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x247E370 Offset: 0x247E370 VA: 0x247E370 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x247E5A4 Offset: 0x247E5A4 VA: 0x247E5A4 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x247E7BC Offset: 0x247E7BC VA: 0x247E7BC Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x247E80C Offset: 0x247E80C VA: 0x247E80C Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x247E92C Offset: 0x247E92C VA: 0x247E92C Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
