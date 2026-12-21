// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 333178-333229

internal sealed class UInt16Storage : DataStorage // TypeDefIndex: 5505
{
	// Fields
	private static readonly ushort s_defaultValue; // 0x0
	private ushort[] _values; // 0x50

	// Methods

	// RVA: 0x2486B54 Offset: 0x2486B54 VA: 0x2486B54
	public void .ctor(DataColumn column) { }

	// RVA: 0x2486C54 Offset: 0x2486C54 VA: 0x2486C54 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2487500 Offset: 0x2487500 VA: 0x2487500 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x24875D4 Offset: 0x24875D4 VA: 0x24875D4 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x24876FC Offset: 0x24876FC VA: 0x24876FC Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x2487850 Offset: 0x2487850 VA: 0x2487850 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x24878BC Offset: 0x24878BC VA: 0x24878BC Slot: 9
	public override object Get(int record) { }

	// RVA: 0x2487990 Offset: 0x2487990 VA: 0x2487990 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x2487B3C Offset: 0x2487B3C VA: 0x2487B3C Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2487C04 Offset: 0x2487C04 VA: 0x2487C04 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x2487C94 Offset: 0x2487C94 VA: 0x2487C94 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2487D30 Offset: 0x2487D30 VA: 0x2487D30 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x2487D80 Offset: 0x2487D80 VA: 0x2487D80 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2487E90 Offset: 0x2487E90 VA: 0x2487E90 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
