// namespace: UnityEngine.Rendering.UI
// kind: class
// source: dump.cs lines 318080-318183

public class DebugUIHandlerWidget : MonoBehaviour // TypeDefIndex: 5245
{
	// Fields
	[HideInInspector] // RVA: 0xDF569C Offset: 0xDF569C VA: 0xDF569C
	public Color colorDefault; // 0x18
	[HideInInspector] // RVA: 0xDF56AC Offset: 0xDF56AC VA: 0xDF56AC
	public Color colorSelected; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDF56BC Offset: 0xDF56BC VA: 0xDF56BC
	private DebugUIHandlerWidget <parentUIHandler>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDF56CC Offset: 0xDF56CC VA: 0xDF56CC
	private DebugUIHandlerWidget <previousUIHandler>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xDF56DC Offset: 0xDF56DC VA: 0xDF56DC
	private DebugUIHandlerWidget <nextUIHandler>k__BackingField; // 0x48
	protected DebugUI.Widget m_Widget; // 0x50

	// Properties
	public DebugUIHandlerWidget parentUIHandler { get; set; }
	public DebugUIHandlerWidget previousUIHandler { get; set; }
	public DebugUIHandlerWidget nextUIHandler { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF7240 Offset: 0xDF7240 VA: 0xDF7240
	// RVA: 0x2B49AD4 Offset: 0x2B49AD4 VA: 0x2B49AD4
	public DebugUIHandlerWidget get_parentUIHandler() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7250 Offset: 0xDF7250 VA: 0xDF7250
	// RVA: 0x2B49ADC Offset: 0x2B49ADC VA: 0x2B49ADC
	public void set_parentUIHandler(DebugUIHandlerWidget value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7260 Offset: 0xDF7260 VA: 0xDF7260
	// RVA: 0x2B49AE4 Offset: 0x2B49AE4 VA: 0x2B49AE4
	public DebugUIHandlerWidget get_previousUIHandler() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7270 Offset: 0xDF7270 VA: 0xDF7270
	// RVA: 0x2B49AEC Offset: 0x2B49AEC VA: 0x2B49AEC
	public void set_previousUIHandler(DebugUIHandlerWidget value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7280 Offset: 0xDF7280 VA: 0xDF7280
	// RVA: 0x2B49AF4 Offset: 0x2B49AF4 VA: 0x2B49AF4
	public DebugUIHandlerWidget get_nextUIHandler() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7290 Offset: 0xDF7290 VA: 0xDF7290
	// RVA: 0x2B49AFC Offset: 0x2B49AFC VA: 0x2B49AFC
	public void set_nextUIHandler(DebugUIHandlerWidget value) { }

	// RVA: 0x2B49B04 Offset: 0x2B49B04 VA: 0x2B49B04 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x2B49B08 Offset: 0x2B49B08 VA: 0x2B49B08 Slot: 5
	internal virtual void SetWidget(DebugUI.Widget widget) { }

	// RVA: 0x2B49B10 Offset: 0x2B49B10 VA: 0x2B49B10
	internal DebugUI.Widget GetWidget() { }

	// RVA: -1 Offset: -1
	protected T CastWidget<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724E04 Offset: 0x1724E04 VA: 0x1724E04
	|-DebugUIHandlerWidget.CastWidget<object>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.BitField>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.BoolField>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.Button>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.ColorField>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.Container>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.EnumField>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.FloatField>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.Foldout>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.IntField>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.UIntField>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.Value>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.Vector2Field>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.Vector3Field>
	|-DebugUIHandlerWidget.CastWidget<DebugUI.Vector4Field>
	*/

	// RVA: 0x2B49B18 Offset: 0x2B49B18 VA: 0x2B49B18 Slot: 6
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	// RVA: 0x2B49B20 Offset: 0x2B49B20 VA: 0x2B49B20 Slot: 7
	public virtual void OnDeselection() { }

	// RVA: 0x2B49B24 Offset: 0x2B49B24 VA: 0x2B49B24 Slot: 8
	public virtual void OnAction() { }

	// RVA: 0x2B49B28 Offset: 0x2B49B28 VA: 0x2B49B28 Slot: 9
	public virtual void OnIncrement(bool fast) { }

	// RVA: 0x2B49B2C Offset: 0x2B49B2C VA: 0x2B49B2C Slot: 10
	public virtual void OnDecrement(bool fast) { }

	// RVA: 0x2B49B30 Offset: 0x2B49B30 VA: 0x2B49B30 Slot: 11
	public virtual DebugUIHandlerWidget Previous() { }

	// RVA: 0x2B496E4 Offset: 0x2B496E4 VA: 0x2B496E4 Slot: 12
	public virtual DebugUIHandlerWidget Next() { }

	// RVA: 0x2B4981C Offset: 0x2B4981C VA: 0x2B4981C
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.UI
[ExecuteAlways] // RVA: 0xDF504C Offset: 0xDF504C VA: 0xDF504C
