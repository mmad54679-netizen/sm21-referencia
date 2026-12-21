// namespace: System.Data
// kind: class
// source: dump.cs lines 320472-320504

public class DataColumnChangeEventArgs : EventArgs // TypeDefIndex: 5306
{
	// Fields
	private DataColumn _column; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF912C Offset: 0xDF912C VA: 0xDF912C
	private readonly DataRow <Row>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDF913C Offset: 0xDF913C VA: 0xDF913C
	private object <ProposedValue>k__BackingField; // 0x20

	// Properties
	public object ProposedValue { get; set; }

	// Methods

	// RVA: 0x223C478 Offset: 0x223C478 VA: 0x223C478
	internal void .ctor(DataRow row) { }

	// RVA: 0x223C4F4 Offset: 0x223C4F4 VA: 0x223C4F4
	public void .ctor(DataRow row, DataColumn column, object value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF92AC Offset: 0xDF92AC VA: 0xDF92AC
	// RVA: 0x223C584 Offset: 0x223C584 VA: 0x223C584
	public object get_ProposedValue() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF92BC Offset: 0xDF92BC VA: 0xDF92BC
	// RVA: 0x223C58C Offset: 0x223C58C VA: 0x223C58C
	public void set_ProposedValue(object value) { }

	// RVA: 0x223C594 Offset: 0x223C594 VA: 0x223C594
	internal void InitializeColumnChangeEvent(DataColumn column, object value) { }
}

// Namespace: System.Data
