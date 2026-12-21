// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576542-576641

public abstract class ChartItemEffect : MonoBehaviour // TypeDefIndex: 11646
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE49F84 Offset: 0xE49F84 VA: 0xE49F84
	private int <ItemIndex>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE49F94 Offset: 0xE49F94 VA: 0xE49F94
	private int <ItemType>k__BackingField; // 0x1C
	[CompilerGeneratedAttribute] // RVA: 0xE49FA4 Offset: 0xE49FA4 VA: 0xE49FA4
	private object <ItemData>k__BackingField; // 0x20
	private CharItemEffectController mController; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE49FB4 Offset: 0xE49FB4 VA: 0xE49FB4
	private Action<ChartItemEffect> Deactivate; // 0x30

	// Properties
	internal int ItemIndex { get; set; }
	internal int ItemType { get; set; }
	internal object ItemData { get; set; }
	protected CharItemEffectController Controller { get; }
	internal abstract Vector3 ScaleMultiplier { get; }
	internal abstract Quaternion Rotation { get; }
	internal abstract Vector3 Translation { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE65310 Offset: 0xE65310 VA: 0xE65310
	// RVA: 0x1D602B8 Offset: 0x1D602B8 VA: 0x1D602B8
	internal int get_ItemIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65320 Offset: 0xE65320 VA: 0xE65320
	// RVA: 0x1D602C0 Offset: 0x1D602C0 VA: 0x1D602C0
	internal void set_ItemIndex(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65330 Offset: 0xE65330 VA: 0xE65330
	// RVA: 0x1D602C8 Offset: 0x1D602C8 VA: 0x1D602C8
	internal int get_ItemType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65340 Offset: 0xE65340 VA: 0xE65340
	// RVA: 0x1D602D0 Offset: 0x1D602D0 VA: 0x1D602D0
	internal void set_ItemType(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65350 Offset: 0xE65350 VA: 0xE65350
	// RVA: 0x1D602D8 Offset: 0x1D602D8 VA: 0x1D602D8
	internal object get_ItemData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65360 Offset: 0xE65360 VA: 0xE65360
	// RVA: 0x1D602E0 Offset: 0x1D602E0 VA: 0x1D602E0
	internal void set_ItemData(object value) { }

	// RVA: 0x1D602E8 Offset: 0x1D602E8 VA: 0x1D602E8
	protected CharItemEffectController get_Controller() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65370 Offset: 0xE65370 VA: 0xE65370
	// RVA: 0x1D603DC Offset: 0x1D603DC VA: 0x1D603DC
	public void add_Deactivate(Action<ChartItemEffect> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65380 Offset: 0xE65380 VA: 0xE65380
	// RVA: 0x1D60480 Offset: 0x1D60480 VA: 0x1D60480
	public void remove_Deactivate(Action<ChartItemEffect> value) { }

	// RVA: 0x1D60524 Offset: 0x1D60524 VA: 0x1D60524
	protected void RaiseDeactivated() { }

	// RVA: 0x1D60588 Offset: 0x1D60588 VA: 0x1D60588
	private void Register() { }

	// RVA: 0x1D60628 Offset: 0x1D60628 VA: 0x1D60628
	private void Unregister() { }

	// RVA: 0x1D606C8 Offset: 0x1D606C8 VA: 0x1D606C8 Slot: 4
	protected virtual void OnDisable() { }

	// RVA: 0x1D606CC Offset: 0x1D606CC VA: 0x1D606CC Slot: 5
	protected virtual void OnEnable() { }

	// RVA: 0x1D606D0 Offset: 0x1D606D0 VA: 0x1D606D0 Slot: 6
	protected virtual void Start() { }

	// RVA: 0x1D606D4 Offset: 0x1D606D4 VA: 0x1D606D4 Slot: 7
	protected virtual void Destroy() { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void TriggerIn(bool deactivateOnEnd);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void TriggerOut(bool deactivateOnEnd);

	// RVA: -1 Offset: -1 Slot: 10
	internal abstract Vector3 get_ScaleMultiplier();

	// RVA: -1 Offset: -1 Slot: 11
	internal abstract Quaternion get_Rotation();

	// RVA: -1 Offset: -1 Slot: 12
	internal abstract Vector3 get_Translation();

	// RVA: 0x1D606D8 Offset: 0x1D606D8 VA: 0x1D606D8
	protected void .ctor() { }
}

// Namespace: ChartAndGraph
