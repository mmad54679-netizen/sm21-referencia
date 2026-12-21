// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 332505-332558

internal sealed class SqlGuidStorage : DataStorage // TypeDefIndex: 5493
{
	// Fields
	private SqlGuid[] _values; // 0x50

	// Methods

	// RVA: 0x2478EE0 Offset: 0x2478EE0 VA: 0x2478EE0
	public void .ctor(DataColumn column) { }

	// RVA: 0x247901C Offset: 0x247901C VA: 0x247901C Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2479274 Offset: 0x2479274 VA: 0x2479274 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x24792C4 Offset: 0x24792C4 VA: 0x24792C4 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2479380 Offset: 0x2479380 VA: 0x2479380 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x24793FC Offset: 0x24793FC VA: 0x24793FC Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2479444 Offset: 0x2479444 VA: 0x2479444 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x24794D4 Offset: 0x24794D4 VA: 0x24794D4 Slot: 11
	public override bool IsNull(int record) { }

	// RVA: 0x2479514 Offset: 0x2479514 VA: 0x2479514 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2479564 Offset: 0x2479564 VA: 0x2479564 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2479620 Offset: 0x2479620 VA: 0x2479620 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2479854 Offset: 0x2479854 VA: 0x2479854 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2479A6C Offset: 0x2479A6C VA: 0x2479A6C Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2479ABC Offset: 0x2479ABC VA: 0x2479ABC Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2479BCC Offset: 0x2479BCC VA: 0x2479BCC Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
