// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331801-331851

internal sealed class Int32Storage : DataStorage // TypeDefIndex: 5479
{
	// Fields
	private int[] _values; // 0x50

	// Methods

	// RVA: 0x20304F4 Offset: 0x20304F4 VA: 0x20304F4
	internal void .ctor(DataColumn column) { }

	// RVA: 0x2037DCC Offset: 0x2037DCC VA: 0x2037DCC Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2038678 Offset: 0x2038678 VA: 0x2038678 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x20386F0 Offset: 0x20386F0 VA: 0x20386F0 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x20387F8 Offset: 0x20387F8 VA: 0x20387F8 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2038954 Offset: 0x2038954 VA: 0x2038954 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x20389BC Offset: 0x20389BC VA: 0x20389BC Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2038A68 Offset: 0x2038A68 VA: 0x2038A68 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2038C0C Offset: 0x2038C0C VA: 0x2038C0C Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2038CD0 Offset: 0x2038CD0 VA: 0x2038CD0 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2038D60 Offset: 0x2038D60 VA: 0x2038D60 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2038DFC Offset: 0x2038DFC VA: 0x2038DFC Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2038E4C Offset: 0x2038E4C VA: 0x2038E4C Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2038F58 Offset: 0x2038F58 VA: 0x2038F58 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
