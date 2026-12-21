// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332133-332186

internal sealed class SqlBinaryStorage : DataStorage // TypeDefIndex: 5486
{
	// Fields
	private SqlBinary[] _values; // 0x50

	// Methods

	// RVA: 0x2469164 Offset: 0x2469164 VA: 0x2469164
	public void .ctor(DataColumn column) { }

	// RVA: 0x24692A0 Offset: 0x24692A0 VA: 0x24692A0 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x24694F8 Offset: 0x24694F8 VA: 0x24694F8 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2469548 Offset: 0x2469548 VA: 0x2469548 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2469604 Offset: 0x2469604 VA: 0x2469604 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2469858 Offset: 0x2469858 VA: 0x2469858 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x24698A0 Offset: 0x24698A0 VA: 0x24698A0 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2469930 Offset: 0x2469930 VA: 0x2469930 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2469970 Offset: 0x2469970 VA: 0x2469970 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x24699C0 Offset: 0x24699C0 VA: 0x24699C0 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2469A7C Offset: 0x2469A7C VA: 0x2469A7C Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2469CB0 Offset: 0x2469CB0 VA: 0x2469CB0 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2469EC8 Offset: 0x2469EC8 VA: 0x2469EC8 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2469F18 Offset: 0x2469F18 VA: 0x2469F18 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x246A028 Offset: 0x246A028 VA: 0x246A028 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
