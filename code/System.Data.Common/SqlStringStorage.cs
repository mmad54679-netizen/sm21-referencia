// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332829-332888

internal sealed class SqlStringStorage : DataStorage // TypeDefIndex: 5499
{
	// Fields
	private SqlString[] _values; // 0x50

	// Methods

	// RVA: 0x2481D98 Offset: 0x2481D98 VA: 0x2481D98
	public void .ctor(DataColumn column) { }

	// RVA: 0x2481ED4 Offset: 0x2481ED4 VA: 0x2481ED4 Slot: 4
	public override object Aggregate(int[] recordNos, AggregateType kind) { }

	// RVA: 0x2482348 Offset: 0x2482348 VA: 0x2482348 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x24823C4 Offset: 0x24823C4 VA: 0x24823C4
	public int Compare(SqlString valueNo1, SqlString valueNo2) { }

	// RVA: 0x248248C Offset: 0x248248C VA: 0x248248C Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2482560 Offset: 0x2482560 VA: 0x2482560 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x24825E8 Offset: 0x24825E8 VA: 0x24825E8 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x248264C Offset: 0x248264C VA: 0x248264C Slot: 9
	public override object Get(int record) { }

	// RVA: 0x24826E8 Offset: 0x24826E8 VA: 0x24826E8 Slot: 10
	public override int GetStringLength(int record) { }

	// RVA: 0x2482768 Offset: 0x2482768 VA: 0x2482768 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x24827AC Offset: 0x24827AC VA: 0x24827AC Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2482818 Offset: 0x2482818 VA: 0x2482818 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x24828D4 Offset: 0x24828D4 VA: 0x24828D4 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2482B0C Offset: 0x2482B0C VA: 0x2482B0C Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2482D24 Offset: 0x2482D24 VA: 0x2482D24 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2482D74 Offset: 0x2482D74 VA: 0x2482D74 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2482EA8 Offset: 0x2482EA8 VA: 0x2482EA8 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
