// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331268-331318

internal sealed class CharStorage : DataStorage // TypeDefIndex: 5471
{
	// Fields
	private char[] _values; // 0x50

	// Methods

	// RVA: 0x202E9F0 Offset: 0x202E9F0 VA: 0x202E9F0
	internal void .ctor(DataColumn column) { }

	// RVA: 0x202EAD8 Offset: 0x202EAD8 VA: 0x202EAD8 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x202EEA0 Offset: 0x202EEA0 VA: 0x202EEA0 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x202EF1C Offset: 0x202EF1C VA: 0x202EF1C Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x202F038 Offset: 0x202F038 VA: 0x202F038 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x202F194 Offset: 0x202F194 VA: 0x202F194 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x202F1FC Offset: 0x202F1FC VA: 0x202F1FC Slot: 9
	public override object Get(int record) { }

	// RVA: 0x202F2A8 Offset: 0x202F2A8 VA: 0x202F2A8 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x202F494 Offset: 0x202F494 VA: 0x202F494 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x202F558 Offset: 0x202F558 VA: 0x202F558 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x202F5E8 Offset: 0x202F5E8 VA: 0x202F5E8 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x202F684 Offset: 0x202F684 VA: 0x202F684 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x202F6D4 Offset: 0x202F6D4 VA: 0x202F6D4 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x202F7E4 Offset: 0x202F7E4 VA: 0x202F7E4 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
