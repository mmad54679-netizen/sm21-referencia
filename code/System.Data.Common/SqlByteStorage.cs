// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332187-332240

internal sealed class SqlByteStorage : DataStorage // TypeDefIndex: 5487
{
	// Fields
	private SqlByte[] _values; // 0x50

	// Methods

	// RVA: 0x246B28C Offset: 0x246B28C VA: 0x246B28C
	public void .ctor(DataColumn column) { }

	// RVA: 0x246B3C0 Offset: 0x246B3C0 VA: 0x246B3C0 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x246C254 Offset: 0x246C254 VA: 0x246C254 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x246C2A4 Offset: 0x246C2A4 VA: 0x246C2A4 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x246C360 Offset: 0x246C360 VA: 0x246C360 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x246C5C0 Offset: 0x246C5C0 VA: 0x246C5C0 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x246C608 Offset: 0x246C608 VA: 0x246C608 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x246C698 Offset: 0x246C698 VA: 0x246C698 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x246C6D8 Offset: 0x246C6D8 VA: 0x246C6D8 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x246C728 Offset: 0x246C728 VA: 0x246C728 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x246C7E4 Offset: 0x246C7E4 VA: 0x246C7E4 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x246CA18 Offset: 0x246CA18 VA: 0x246CA18 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x246CC30 Offset: 0x246CC30 VA: 0x246CC30 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x246CC80 Offset: 0x246CC80 VA: 0x246CC80 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x246CD90 Offset: 0x246CD90 VA: 0x246CD90 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
