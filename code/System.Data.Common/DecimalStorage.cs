// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331647-331698

internal sealed class DecimalStorage : DataStorage // TypeDefIndex: 5476
{
	// Fields
	private static readonly Decimal s_defaultValue; // 0x0
	private Decimal[] _values; // 0x50

	// Methods

	// RVA: 0x2030894 Offset: 0x2030894 VA: 0x2030894
	internal void .ctor(DataColumn column) { }

	// RVA: 0x2034540 Offset: 0x2034540 VA: 0x2034540 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x2034F44 Offset: 0x2034F44 VA: 0x2034F44 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x20350EC Offset: 0x20350EC VA: 0x20350EC Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x203526C Offset: 0x203526C VA: 0x203526C Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x20353C8 Offset: 0x20353C8 VA: 0x20353C8 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x2035434 Offset: 0x2035434 VA: 0x2035434 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x20354E8 Offset: 0x20354E8 VA: 0x20354E8 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x20356A4 Offset: 0x20356A4 VA: 0x20356A4 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x2035768 Offset: 0x2035768 VA: 0x2035768 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x20357F8 Offset: 0x20357F8 VA: 0x20357F8 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x2035898 Offset: 0x2035898 VA: 0x2035898 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x20358E8 Offset: 0x20358E8 VA: 0x20358E8 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x2035A04 Offset: 0x2035A04 VA: 0x2035A04 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
