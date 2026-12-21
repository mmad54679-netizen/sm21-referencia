// namespace: ChartAndGraph.DataSource
// kind: class
// source: dump.cs lines 582185-582241

internal abstract class ChartDataItemBase : IDataItem // TypeDefIndex: 11759
{
	// Fields
	private string mName; // 0x10
	private string mPrevName; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE4ACB0 Offset: 0xE4ACB0 VA: 0xE4ACB0
	private object <UserData>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE4ACC0 Offset: 0xE4ACC0 VA: 0xE4ACC0
	private ChartDynamicMaterial <Material>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE4ACD0 Offset: 0xE4ACD0 VA: 0xE4ACD0
	private Action<string, IDataItem> NameChanged; // 0x30

	// Properties
	public string Name { get; set; }
	public object UserData { get; set; }
	public ChartDynamicMaterial Material { get; set; }

	// Methods

	// RVA: 0x1D68E4C Offset: 0x1D68E4C VA: 0x1D68E4C Slot: 4
	public string get_Name() { }

	// RVA: 0x1D68E54 Offset: 0x1D68E54 VA: 0x1D68E54 Slot: 5
	public void set_Name(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65728 Offset: 0xE65728 VA: 0xE65728
	// RVA: 0x1D68ED0 Offset: 0x1D68ED0 VA: 0x1D68ED0
	public object get_UserData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65738 Offset: 0xE65738 VA: 0xE65738
	// RVA: 0x1D68ED8 Offset: 0x1D68ED8 VA: 0x1D68ED8
	public void set_UserData(object value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65748 Offset: 0xE65748 VA: 0xE65748
	// RVA: 0x1D68EE0 Offset: 0x1D68EE0 VA: 0x1D68EE0
	public ChartDynamicMaterial get_Material() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65758 Offset: 0xE65758 VA: 0xE65758
	// RVA: 0x1D68EE8 Offset: 0x1D68EE8 VA: 0x1D68EE8
	public void set_Material(ChartDynamicMaterial value) { }

	// RVA: 0x1D68E20 Offset: 0x1D68E20 VA: 0x1D68E20
	public void .ctor(string name) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65768 Offset: 0xE65768 VA: 0xE65768
	// RVA: 0x1D68EF0 Offset: 0x1D68EF0 VA: 0x1D68EF0 Slot: 7
	public void add_NameChanged(Action<string, IDataItem> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65778 Offset: 0xE65778 VA: 0xE65778
	// RVA: 0x1D68F94 Offset: 0x1D68F94 VA: 0x1D68F94 Slot: 8
	public void remove_NameChanged(Action<string, IDataItem> value) { }

	// RVA: 0x1D69038 Offset: 0x1D69038 VA: 0x1D69038 Slot: 6
	public void CancelNameChange() { }
}

// Namespace: ChartAndGraph.DataSource
