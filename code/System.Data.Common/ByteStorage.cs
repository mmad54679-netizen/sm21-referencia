// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331217-331267

internal sealed class ByteStorage : DataStorage // TypeDefIndex: 5470
{
	// Fields
	private byte[] _values; // 0x50

	// Methods

	// RVA: 0x202D75C Offset: 0x202D75C VA: 0x202D75C
	internal void .ctor(DataColumn column) { }

	// RVA: 0x202D844 Offset: 0x202D844 VA: 0x202D844 Slot: 4
	public override object Aggregate(int[] records, AggregateType kind) { }

	// RVA: 0x202E06C Offset: 0x202E06C VA: 0x202E06C Slot: 5
	public override int Compare(int recordNo1, int recordNo2) { }

	// RVA: 0x202E0E8 Offset: 0x202E0E8 VA: 0x202E0E8 Slot: 6
	public override int CompareValueTo(int recordNo, object value) { }

	// RVA: 0x202E204 Offset: 0x202E204 VA: 0x202E204 Slot: 7
	public override object ConvertValue(object value) { }

	// RVA: 0x202E360 Offset: 0x202E360 VA: 0x202E360 Slot: 8
	public override void Copy(int recordNo1, int recordNo2) { }

	// RVA: 0x202E3C8 Offset: 0x202E3C8 VA: 0x202E3C8 Slot: 9
	public override object Get(int record) { }

	// RVA: 0x202E474 Offset: 0x202E474 VA: 0x202E474 Slot: 12
	public override void Set(int record, object value) { }

	// RVA: 0x202E618 Offset: 0x202E618 VA: 0x202E618 Slot: 13
	public override void SetCapacity(int capacity) { }

	// RVA: 0x202E6DC Offset: 0x202E6DC VA: 0x202E6DC Slot: 14
	public override object ConvertXmlToObject(string s) { }

	// RVA: 0x202E76C Offset: 0x202E76C VA: 0x202E76C Slot: 16
	public override string ConvertObjectToXml(object value) { }

	// RVA: 0x202E808 Offset: 0x202E808 VA: 0x202E808 Slot: 18
	protected override object GetEmptyStorage(int recordCount) { }

	// RVA: 0x202E858 Offset: 0x202E858 VA: 0x202E858 Slot: 19
	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x202E968 Offset: 0x202E968 VA: 0x202E968 Slot: 20
	protected override void SetStorage(object store, BitArray nullbits) { }
}

// Namespace: System.Data.Common
