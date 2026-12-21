// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 575705-575846

public abstract class EventHandlingGraphic : MaskableGraphic // TypeDefIndex: 11630
{
	// Fields
	private ChartItemEffect mHoverPrefab; // 0xC0
	private ChartItemEffect mCurrentHover; // 0xC8
	private List<ChartItemEffect> mHoverObjectes; // 0xD0
	private List<ChartItemEffect> mHoverFreeObjects; // 0xD8
	protected Nullable<Rect> ViewRect; // 0xE0
	protected Nullable<Rect> mUvRect; // 0xF4
	private bool mForceMouseMove; // 0x108
	private bool mIsMouseIn; // 0x109
	private Transform mHoverTransform; // 0x110
	private int mPickedIndex; // 0x118
	private int mPickedType; // 0x11C
	private object mPickedData; // 0x120
	private Vector2 mLastMousePosition; // 0x128
	private GraphicRaycaster mCaster; // 0x130
	[CompilerGeneratedAttribute] // RVA: 0xE49DF4 Offset: 0xE49DF4 VA: 0xE49DF4
	private int <refrenceIndex>k__BackingField; // 0x138
	private SensitivityControl mControl; // 0x140
	[CompilerGeneratedAttribute] // RVA: 0xE49E04 Offset: 0xE49E04 VA: 0xE49E04
	private EventHandlingGraphic.GraphicEvent Hover; // 0x148
	[CompilerGeneratedAttribute] // RVA: 0xE49E14 Offset: 0xE49E14 VA: 0xE49E14
	private EventHandlingGraphic.GraphicEvent Click; // 0x150
	[CompilerGeneratedAttribute] // RVA: 0xE49E24 Offset: 0xE49E24 VA: 0xE49E24
	private Action Leave; // 0x158

	// Properties
	protected int refrenceIndex { get; set; }
	public float Sensitivity { get; }
	protected abstract Vector2 Min { get; }
	protected abstract Vector2 Max { get; }
	protected abstract float MouseInThreshold { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE65160 Offset: 0xE65160 VA: 0xE65160
	// RVA: 0x1D6A5A4 Offset: 0x1D6A5A4 VA: 0x1D6A5A4
	protected int get_refrenceIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65170 Offset: 0xE65170 VA: 0xE65170
	// RVA: 0x1D6A5AC Offset: 0x1D6A5AC VA: 0x1D6A5AC
	private void set_refrenceIndex(int value) { }

	// RVA: 0x1D6A5B4 Offset: 0x1D6A5B4 VA: 0x1D6A5B4
	public void SetRefrenceIndex(int index) { }

	// RVA: 0x1D6A5BC Offset: 0x1D6A5BC VA: 0x1D6A5BC
	public float get_Sensitivity() { }

	// RVA: 0x1D6A6A4 Offset: 0x1D6A6A4 VA: 0x1D6A6A4
	public void ClearEvents() { }

	// RVA: -1 Offset: -1 Slot: 65
	protected abstract Vector2 get_Min();

	// RVA: -1 Offset: -1 Slot: 66
	protected abstract Vector2 get_Max();

	[CompilerGeneratedAttribute] // RVA: 0xE65180 Offset: 0xE65180 VA: 0xE65180
	// RVA: 0x1D5BD44 Offset: 0x1D5BD44 VA: 0x1D5BD44
	public void add_Hover(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65190 Offset: 0xE65190 VA: 0xE65190
	// RVA: 0x1D6A82C Offset: 0x1D6A82C VA: 0x1D6A82C
	public void remove_Hover(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE651A0 Offset: 0xE651A0 VA: 0xE651A0
	// RVA: 0x1D5BE94 Offset: 0x1D5BE94 VA: 0x1D5BE94
	public void add_Click(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE651B0 Offset: 0xE651B0 VA: 0xE651B0
	// RVA: 0x1D6A8D4 Offset: 0x1D6A8D4 VA: 0x1D6A8D4
	public void remove_Click(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE651C0 Offset: 0xE651C0 VA: 0xE651C0
	// RVA: 0x1D5BDEC Offset: 0x1D5BDEC VA: 0x1D5BDEC
	public void add_Leave(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE651D0 Offset: 0xE651D0 VA: 0xE651D0
	// RVA: 0x1D6A97C Offset: 0x1D6A97C VA: 0x1D6A97C
	public void remove_Leave(Action value) { }

	// RVA: 0x1D6AA24 Offset: 0x1D6AA24 VA: 0x1D6AA24
	public void SetViewRect(Rect r, Rect uvRect) { }

	// RVA: 0x1D6AB1C Offset: 0x1D6AB1C VA: 0x1D6AB1C
	public void HoverTransform(Transform t) { }

	// RVA: 0x1D6AB24 Offset: 0x1D6AB24 VA: 0x1D6AB24
	public void SetHoverPrefab(ChartItemEffect prefab) { }

	// RVA: 0x1D6AB2C Offset: 0x1D6AB2C VA: 0x1D6AB2C
	public void RefreshInputs() { }

	// RVA: 0x1D6AB38 Offset: 0x1D6AB38 VA: 0x1D6AB38 Slot: 67
	protected virtual void Update() { }

	// RVA: -1 Offset: -1 Slot: 68
	protected abstract void SetUpHoverObject(ChartItemEffect hover, int index, int type, object selectionData);

	// RVA: -1 Offset: -1 Slot: 69
	protected abstract float get_MouseInThreshold();

	// RVA: -1 Offset: -1 Slot: 70
	protected abstract void Pick(Vector3 mouse, out int pickedIndex, out int pickedType, out object SelectionData);

	// RVA: 0x1D6AED0 Offset: 0x1D6AED0 VA: 0x1D6AED0
	protected void SetUpAllHoverObjects() { }

	// RVA: 0x1D6B02C Offset: 0x1D6B02C VA: 0x1D6B02C
	protected void SetupHoverObjectToRect(ChartItemEffect hover, int index, int type, Rect rect) { }

	// RVA: 0x1D6B1A0 Offset: 0x1D6B1A0 VA: 0x1D6B1A0
	private void TriggerOut(ChartItemEffect hover) { }

	// RVA: 0x1D6B260 Offset: 0x1D6B260 VA: 0x1D6B260
	private void TriggerIn(ChartItemEffect hover) { }

	// RVA: 0x1D6B324 Offset: 0x1D6B324 VA: 0x1D6B324
	public ChartItemEffect LockHoverObject(int index, int type, object selectionData) { }

	// RVA: 0x1D6B5A8 Offset: 0x1D6B5A8 VA: 0x1D6B5A8
	private void Effect_Deactivate(ChartItemEffect obj) { }

	// RVA: 0x1D6AF68 Offset: 0x1D6AF68 VA: 0x1D6AF68
	private void SetUpHoverObject(ChartItemEffect hover) { }

	// RVA: 0x1D6B64C Offset: 0x1D6B64C VA: 0x1D6B64C
	private void DoMouse(Vector3 mouse, bool leave, bool force) { }

	// RVA: 0x1D6AB60 Offset: 0x1D6AB60 VA: 0x1D6AB60
	public void HandleMouseMove(bool force) { }

	// RVA: 0x1D6BB68 Offset: 0x1D6BB68 VA: 0x1D6BB68
	private void HandleMouseDown() { }

	// RVA: 0x1D6BD70 Offset: 0x1D6BD70 VA: 0x1D6BD70
	protected void .ctor() { }
}

// Namespace: 
