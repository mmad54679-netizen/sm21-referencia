// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 581804-581887

public class TextFormatting : IInternalSettings // TypeDefIndex: 11746
{
	// Fields
	[SerializeField] // RVA: 0xE4AC24 Offset: 0xE4AC24 VA: 0xE4AC24
	private string prefix; // 0x10
	[SerializeField] // RVA: 0xE4AC34 Offset: 0xE4AC34 VA: 0xE4AC34
	private string suffix; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE4AC44 Offset: 0xE4AC44 VA: 0xE4AC44
	private EventHandler OnDataUpdate; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE4AC54 Offset: 0xE4AC54 VA: 0xE4AC54
	private EventHandler OnDataChanged; // 0x28

	// Properties
	public string Suffix { get; set; }
	public string Prefix { get; set; }

	// Methods

	// RVA: 0x15EE8A8 Offset: 0x15EE8A8 VA: 0x15EE8A8
	public string get_Suffix() { }

	// RVA: 0x15EE8B0 Offset: 0x15EE8B0 VA: 0x15EE8B0
	public void set_Suffix(string value) { }

	// RVA: 0x15EE8C0 Offset: 0x15EE8C0 VA: 0x15EE8C0
	public string get_Prefix() { }

	// RVA: 0x15EE8C8 Offset: 0x15EE8C8 VA: 0x15EE8C8
	public void set_Prefix(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE656E8 Offset: 0xE656E8 VA: 0xE656E8
	// RVA: 0x15EE8D8 Offset: 0x15EE8D8 VA: 0x15EE8D8
	private void add_OnDataUpdate(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE656F8 Offset: 0xE656F8 VA: 0xE656F8
	// RVA: 0x15EE97C Offset: 0x15EE97C VA: 0x15EE97C
	private void remove_OnDataUpdate(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65708 Offset: 0xE65708 VA: 0xE65708
	// RVA: 0x15EEA20 Offset: 0x15EEA20 VA: 0x15EEA20
	private void add_OnDataChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65718 Offset: 0xE65718 VA: 0xE65718
	// RVA: 0x15EEAC4 Offset: 0x15EEAC4 VA: 0x15EEAC4
	private void remove_OnDataChanged(EventHandler value) { }

	// RVA: 0x15EEB68 Offset: 0x15EEB68 VA: 0x15EEB68 Slot: 8
	protected virtual void RaiseOnChanged() { }

	// RVA: 0x15EEC00 Offset: 0x15EEC00 VA: 0x15EEC00 Slot: 9
	protected virtual void RaiseOnUpdate() { }

	// RVA: 0x15EEC98 Offset: 0x15EEC98 VA: 0x15EEC98 Slot: 4
	private void ChartAndGraph.IInternalSettings.add_InternalOnDataUpdate(EventHandler value) { }

	// RVA: 0x15EEC9C Offset: 0x15EEC9C VA: 0x15EEC9C Slot: 5
	private void ChartAndGraph.IInternalSettings.remove_InternalOnDataUpdate(EventHandler value) { }

	// RVA: 0x15EECA0 Offset: 0x15EECA0 VA: 0x15EECA0 Slot: 6
	private void ChartAndGraph.IInternalSettings.add_InternalOnDataChanged(EventHandler value) { }

	// RVA: 0x15EECA4 Offset: 0x15EECA4 VA: 0x15EECA4 Slot: 7
	private void ChartAndGraph.IInternalSettings.remove_InternalOnDataChanged(EventHandler value) { }

	// RVA: 0x15EECA8 Offset: 0x15EECA8 VA: 0x15EECA8
	private string FormatKeywords(string str, string category, string group) { }

	// RVA: 0x15EEDAC Offset: 0x15EEDAC VA: 0x15EEDAC
	private void FormatKeywords(StringBuilder builder, string category, string group) { }

	// RVA: 0x15EEE64 Offset: 0x15EEE64 VA: 0x15EEE64
	private string ValidString(string str) { }

	// RVA: 0x15EEEB8 Offset: 0x15EEEB8 VA: 0x15EEEB8
	public void Format(StringBuilder builder, string data, string category, string group) { }

	// RVA: 0x15E3D3C Offset: 0x15E3D3C VA: 0x15E3D3C
	public string Format(string data, string category, string group) { }

	// RVA: 0x15EEFB4 Offset: 0x15EEFB4 VA: 0x15EEFB4
	public void .ctor() { }
}

// Namespace: ChartAndGraph
