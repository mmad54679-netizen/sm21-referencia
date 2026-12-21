// namespace: System.Data
// kind: class
// source: dump.cs lines 322625-322707

public class DataRowView : ICustomTypeDescriptor, INotifyPropertyChanged // TypeDefIndex: 5340
{
	// Fields
	private readonly DataView _dataView; // 0x10
	private readonly DataRow _row; // 0x18
	private bool _delayBeginEdit; // 0x20
	private static readonly PropertyDescriptorCollection s_zeroPropertyDescriptorCollection; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF91DC Offset: 0xDF91DC VA: 0xDF91DC
	private PropertyChangedEventHandler PropertyChanged; // 0x28

	// Properties
	public DataView DataView { get; }
	private DataRowVersion RowVersionDefault { get; }
	public DataRow Row { get; }
	public bool IsNew { get; }

	// Methods

	// RVA: 0x18137AC Offset: 0x18137AC VA: 0x18137AC
	internal void .ctor(DataView dataView, DataRow row) { }

	// RVA: 0x18137E4 Offset: 0x18137E4 VA: 0x18137E4 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x18137F0 Offset: 0x18137F0 VA: 0x18137F0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1813810 Offset: 0x1813810 VA: 0x1813810
	public DataView get_DataView() { }

	// RVA: 0x1813818 Offset: 0x1813818 VA: 0x1813818
	private DataRowVersion get_RowVersionDefault() { }

	// RVA: 0x1813844 Offset: 0x1813844 VA: 0x1813844
	internal int GetRecord() { }

	// RVA: 0x1813878 Offset: 0x1813878 VA: 0x1813878
	internal bool HasRecord() { }

	// RVA: 0x18138AC Offset: 0x18138AC VA: 0x18138AC
	internal object GetColumnValue(DataColumn column) { }

	// RVA: 0x18138E8 Offset: 0x18138E8 VA: 0x18138E8
	internal void SetColumnValue(DataColumn column, object value) { }

	// RVA: 0x18139A0 Offset: 0x18139A0 VA: 0x18139A0
	public DataView CreateChildView(DataRelation relation, bool followParent) { }

	// RVA: 0x1813B54 Offset: 0x1813B54 VA: 0x1813B54
	public DataView CreateChildView(DataRelation relation) { }

	// RVA: 0x1813B5C Offset: 0x1813B5C VA: 0x1813B5C
	public DataRow get_Row() { }

	// RVA: 0x1813B64 Offset: 0x1813B64 VA: 0x1813B64 Slot: 9
	public void EndEdit() { }

	// RVA: 0x1813BC0 Offset: 0x1813BC0 VA: 0x1813BC0
	public bool get_IsNew() { }

	// RVA: 0x1813BE8 Offset: 0x1813BE8 VA: 0x1813BE8
	internal void RaisePropertyChangedEvent(string propName) { }

	// RVA: 0x1813C7C Offset: 0x1813C7C VA: 0x1813C7C Slot: 4
	private AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	// RVA: 0x1813CDC Offset: 0x1813CDC VA: 0x1813CDC Slot: 5
	private TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	// RVA: 0x1813CE4 Offset: 0x1813CE4 VA: 0x1813CE4 Slot: 6
	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	// RVA: 0x1813D90 Offset: 0x1813D90 VA: 0x1813D90 Slot: 7
	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	// RVA: 0x1814044 Offset: 0x1814044 VA: 0x1814044 Slot: 8
	private object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	// RVA: 0x1814048 Offset: 0x1814048 VA: 0x1814048
	private static void .cctor() { }
}

// Namespace: System.Data
