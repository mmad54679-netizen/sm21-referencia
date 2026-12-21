// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332775-332828

internal sealed class SqlSingleStorage : DataStorage // TypeDefIndex: 5498
{
	// Fields
	private SqlSingle[] _values; // 0x50

	// Methods

	// RVA: 0x248043C Offset: 0x248043C VA: 0x248043C
	public void .ctor(DataColumn column) { }

	// RVA: 0x2480578 Offset: 0x2480578 VA: 0x2480578 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x24813C0 Offset: 0x24813C0 VA: 0x24813C0 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2481410 Offset: 0x2481410 VA: 0x2481410 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x24814CC Offset: 0x24814CC VA: 0x24814CC Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2481548 Offset: 0x2481548 VA: 0x2481548 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2481590 Offset: 0x2481590 VA: 0x2481590 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2481620 Offset: 0x2481620 VA: 0x2481620 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2481660 Offset: 0x2481660 VA: 0x2481660 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x24816B0 Offset: 0x24816B0 VA: 0x24816B0 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x248176C Offset: 0x248176C VA: 0x248176C Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x24819A0 Offset: 0x24819A0 VA: 0x24819A0 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2481BB8 Offset: 0x2481BB8 VA: 0x2481BB8 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2481C08 Offset: 0x2481C08 VA: 0x2481C08 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2481D18 Offset: 0x2481D18 VA: 0x2481D18 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
