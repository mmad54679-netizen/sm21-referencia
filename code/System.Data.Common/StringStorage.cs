// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 333063-333119

internal sealed class StringStorage : DataStorage // TypeDefIndex: 5503
{
	// Fields
	private string[] _values; // 0x50

	// Methods

	// RVA: 0x2484668 Offset: 0x2484668 VA: 0x2484668
	public void .ctor(DataColumn column) { }

	// RVA: 0x2484740 Offset: 0x2484740 VA: 0x2484740 Slot: 4
	public override object Aggregate(int[] recordNos, AggregateType kind) { }

	// RVA: 0x2484A34 Offset: 0x2484A34 VA: 0x2484A34 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2484AB8 Offset: 0x2484AB8 VA: 0x2484AB8 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2484B9C Offset: 0x2484B9C VA: 0x2484B9C Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2484BD4 Offset: 0x2484BD4 VA: 0x2484BD4 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2484C5C Offset: 0x2484C5C VA: 0x2484C5C Slot: 9
	public override object Get(int recordNo) { }

	// RVA: 0x2484CA4 Offset: 0x2484CA4 VA: 0x2484CA4 Slot: 10
	public override int GetStringLength(int record) { }

	// RVA: 0x2484CF0 Offset: 0x2484CF0 VA: 0x2484CF0 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2484D34 Offset: 0x2484D34 VA: 0x2484D34 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2484DE4 Offset: 0x2484DE4 VA: 0x2484DE4 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2484EA0 Offset: 0x2484EA0 VA: 0x2484EA0 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2484EA8 Offset: 0x2484EA8 VA: 0x2484EA8 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2484F10 Offset: 0x2484F10 VA: 0x2484F10 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2484F60 Offset: 0x2484F60 VA: 0x2484F60 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x24850A8 Offset: 0x24850A8 VA: 0x24850A8 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
