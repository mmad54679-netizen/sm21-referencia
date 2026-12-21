// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332292-332342

internal sealed class SqlCharsStorage : DataStorage // TypeDefIndex: 5489
{
	// Fields
	private SqlChars[] _values; // 0x50

	// Methods

	// RVA: 0x246DAC0 Offset: 0x246DAC0 VA: 0x246DAC0
	public void .ctor(DataColumn column) { }

	// RVA: 0x246DBA8 Offset: 0x246DBA8 VA: 0x246DBA8 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x246DDDC Offset: 0x246DDDC VA: 0x246DDDC Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x246DDE4 Offset: 0x246DDE4 VA: 0x246DDE4 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x246DDEC Offset: 0x246DDEC VA: 0x246DDEC Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x246DE74 Offset: 0x246DE74 VA: 0x246DE74 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x246DEB0 Offset: 0x246DEB0 VA: 0x246DEB0 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x246DEF4 Offset: 0x246DEF4 VA: 0x246DEF4 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x246E038 Offset: 0x246E038 VA: 0x246E038 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x246E0F4 Offset: 0x246E0F4 VA: 0x246E0F4 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x246E34C Offset: 0x246E34C VA: 0x246E34C Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x246E564 Offset: 0x246E564 VA: 0x246E564 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x246E5B4 Offset: 0x246E5B4 VA: 0x246E5B4 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x246E6FC Offset: 0x246E6FC VA: 0x246E6FC Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
