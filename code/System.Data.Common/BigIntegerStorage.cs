// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331109-331165

internal sealed class BigIntegerStorage : DataStorage // TypeDefIndex: 5468
{
	// Fields
	private BigInteger[] _values; // 0x50

	// Methods

	// RVA: 0x202B430 Offset: 0x202B430 VA: 0x202B430
	internal void .ctor(DataColumn column) { }

	// RVA: 0x202B624 Offset: 0x202B624 VA: 0x202B624 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x202B680 Offset: 0x202B680 VA: 0x202B680 Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x202B7B0 Offset: 0x202B7B0 VA: 0x202B7B0 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x20212C4 Offset: 0x20212C4 VA: 0x20212C4
	internal static BigInteger ConvertToBigInteger(object value, IFormatProvider formatProvider) { }

	// RVA: 0x202B8F0 Offset: 0x202B8F0 VA: 0x202B8F0
	internal static object ConvertFromBigInteger(BigInteger value, Type type, IFormatProvider formatProvider) { }

	// RVA: 0x202C020 Offset: 0x202C020 VA: 0x202C020 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x202C0EC Offset: 0x202C0EC VA: 0x202C0EC Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x202C19C Offset: 0x202C19C VA: 0x202C19C Slot: 9
	public override object Get(int record) { }

	// RVA: 0x202C2A4 Offset: 0x202C2A4 VA: 0x202C2A4 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x202C41C Offset: 0x202C41C VA: 0x202C41C Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x202C570 Offset: 0x202C570 VA: 0x202C570 Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x202C634 Offset: 0x202C634 VA: 0x202C634 Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x202C700 Offset: 0x202C700 VA: 0x202C700 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x202C750 Offset: 0x202C750 VA: 0x202C750 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x202C86C Offset: 0x202C86C VA: 0x202C86C Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
