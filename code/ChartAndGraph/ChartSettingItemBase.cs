// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579477-579565

public abstract class ChartSettingItemBase : MonoBehaviour, IInternalSettings // TypeDefIndex: 11703
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE4A2E4 Offset: 0xE4A2E4 VA: 0xE4A2E4
	private EventHandler OnDataUpdate; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE4A2F4 Offset: 0xE4A2F4 VA: 0xE4A2F4
	private EventHandler OnDataChanged; // 0x20
	private AnyChart mChart; // 0x28

	// Properties
	protected abstract Action<IInternalUse, bool> Assign { get; }
	private AnyChart SafeChart { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE65540 Offset: 0xE65540 VA: 0xE65540
	// RVA: 0x1D63EC8 Offset: 0x1D63EC8 VA: 0x1D63EC8
	private void add_OnDataUpdate(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65550 Offset: 0xE65550 VA: 0xE65550
	// RVA: 0x1D63F6C Offset: 0x1D63F6C VA: 0x1D63F6C
	private void remove_OnDataUpdate(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65560 Offset: 0xE65560 VA: 0xE65560
	// RVA: 0x1D64010 Offset: 0x1D64010 VA: 0x1D64010
	private void add_OnDataChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65570 Offset: 0xE65570 VA: 0xE65570
	// RVA: 0x1D640B4 Offset: 0x1D640B4 VA: 0x1D640B4
	private void remove_OnDataChanged(EventHandler value) { }

	// RVA: -1 Offset: -1 Slot: 8
	protected abstract Action<IInternalUse, bool> get_Assign();

	// RVA: 0x1D64158 Offset: 0x1D64158 VA: 0x1D64158
	private AnyChart get_SafeChart() { }

	// RVA: 0x1D641F0 Offset: 0x1D641F0 VA: 0x1D641F0
	protected void AddInnerItem(IInternalSettings item) { }

	// RVA: 0x1D6436C Offset: 0x1D6436C VA: 0x1D6436C
	private void Item_InternalOnDataUpdate(object sender, EventArgs e) { }

	// RVA: 0x1D64378 Offset: 0x1D64378 VA: 0x1D64378
	private void Item_InternalOnDataChanged(object sender, EventArgs e) { }

	// RVA: 0x1D64384 Offset: 0x1D64384 VA: 0x1D64384 Slot: 9
	protected virtual void RaiseOnChanged() { }

	// RVA: 0x1D6441C Offset: 0x1D6441C VA: 0x1D6441C Slot: 10
	protected virtual void RaiseOnUpdate() { }

	// RVA: 0x1D644B4 Offset: 0x1D644B4 VA: 0x1D644B4
	private void SafeAssign(bool clear) { }

	// RVA: 0x1D64580 Offset: 0x1D64580 VA: 0x1D64580 Slot: 11
	protected virtual void OnEnable() { }

	// RVA: 0x1D64588 Offset: 0x1D64588 VA: 0x1D64588 Slot: 12
	protected virtual void OnDisable() { }

	// RVA: 0x1D64590 Offset: 0x1D64590 VA: 0x1D64590 Slot: 13
	protected virtual void OnDestory() { }

	// RVA: 0x1D64598 Offset: 0x1D64598 VA: 0x1D64598 Slot: 14
	protected virtual void OnValidate() { }

	// RVA: 0x1D64698 Offset: 0x1D64698 VA: 0x1D64698 Slot: 15
	protected virtual void Start() { }

	// RVA: 0x1D646A0 Offset: 0x1D646A0 VA: 0x1D646A0 Slot: 4
	private void ChartAndGraph.IInternalSettings.add_InternalOnDataUpdate(EventHandler value) { }

	// RVA: 0x1D646A4 Offset: 0x1D646A4 VA: 0x1D646A4 Slot: 5
	private void ChartAndGraph.IInternalSettings.remove_InternalOnDataUpdate(EventHandler value) { }

	// RVA: 0x1D646A8 Offset: 0x1D646A8 VA: 0x1D646A8 Slot: 6
	private void ChartAndGraph.IInternalSettings.add_InternalOnDataChanged(EventHandler value) { }

	// RVA: 0x1D646AC Offset: 0x1D646AC VA: 0x1D646AC Slot: 7
	private void ChartAndGraph.IInternalSettings.remove_InternalOnDataChanged(EventHandler value) { }

	// RVA: 0x1D646B0 Offset: 0x1D646B0 VA: 0x1D646B0
	protected void .ctor() { }
}

// Namespace: ChartAndGraph
[RequireComponent] // RVA: 0xE389E0 Offset: 0xE389E0 VA: 0xE389E0
[RequireComponent] // RVA: 0xE389E0 Offset: 0xE389E0 VA: 0xE389E0
