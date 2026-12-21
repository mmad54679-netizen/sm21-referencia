// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 333282-333334

internal sealed class UInt64Storage : DataStorage // TypeDefIndex: 5507
{
	// Fields
	private static readonly ulong s_defaultValue; // 0x0
	private ulong[] _values; // 0x50

	// Methods

	// RVA: 0x24892F0 Offset: 0x24892F0 VA: 0x24892F0
	public void .ctor(DataColumn column) { }

	// RVA: 0x24893F0 Offset: 0x24893F0 VA: 0x24893F0 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2489CB0 Offset: 0x2489CB0 VA: 0x2489CB0 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x2489DC0 Offset: 0x2489DC0 VA: 0x2489DC0 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x2489EE8 Offset: 0x2489EE8 VA: 0x2489EE8 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x248A03C Offset: 0x248A03C VA: 0x248A03C Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x248A0A8 Offset: 0x248A0A8 VA: 0x248A0A8 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x248A184 Offset: 0x248A184 VA: 0x248A184 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x248A330 Offset: 0x248A330 VA: 0x248A330 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x248A3F8 Offset: 0x248A3F8 VA: 0x248A3F8 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x248A488 Offset: 0x248A488 VA: 0x248A488 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x248A524 Offset: 0x248A524 VA: 0x248A524 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x248A574 Offset: 0x248A574 VA: 0x248A574 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x248A684 Offset: 0x248A684 VA: 0x248A684 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF90EC Offset: 0xDF90EC VA: 0xDF90EC
