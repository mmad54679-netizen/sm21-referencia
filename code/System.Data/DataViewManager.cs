// namespace: System.Data
// kind: class
// source: dump.cs lines 324349-324370

public class DataViewManager : MarshalByValueComponent // TypeDefIndex: 5356
{
	// Fields
	private DataViewSettingCollection _dataViewSettingsCollection; // 0x20
	internal int _nViews; // 0x28
	private static NotSupportedException s_notSupported; // 0x0

	// Properties
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9FC8 Offset: 0xDF9FC8 VA: 0xDF9FC8
	public DataViewSettingCollection DataViewSettings { get; }

	// Methods

	// RVA: 0x1F7D854 Offset: 0x1F7D854 VA: 0x1F7D854
	public DataViewSettingCollection get_DataViewSettings() { }

	// RVA: 0x1F7D85C Offset: 0x1F7D85C VA: 0x1F7D85C
	private static void .cctor() { }
}

// Namespace: System.Data
[FlagsAttribute] // RVA: 0xDF8B00 Offset: 0xDF8B00 VA: 0xDF8B00
