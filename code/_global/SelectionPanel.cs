// namespace: (global)
// kind: class
// source: dump.cs lines 441433-441574

public class SelectionPanel : Selectable, ISelectHandler, IEventSystemHandler, IDeselectHandler, IPointerEnterHandler // TypeDefIndex: 8420
{
	// Fields
	[SerializeField] // RVA: 0xE3DAC0 Offset: 0xE3DAC0 VA: 0xE3DAC0
	private Text optionText; // 0xF8
	[SerializeField] // RVA: 0xE3DAD0 Offset: 0xE3DAD0 VA: 0xE3DAD0
	private Text selectionText; // 0x100
	[SerializeField] // RVA: 0xE3DAE0 Offset: 0xE3DAE0 VA: 0xE3DAE0
	private HoldButton leftButton; // 0x108
	[SerializeField] // RVA: 0xE3DAF0 Offset: 0xE3DAF0 VA: 0xE3DAF0
	private HoldButton rightButton; // 0x110
	[SerializeField] // RVA: 0xE3DB00 Offset: 0xE3DB00 VA: 0xE3DB00
	private string[] _selectionOptions; // 0x118
	[SerializeField] // RVA: 0xE3DB10 Offset: 0xE3DB10 VA: 0xE3DB10
	private bool _useNumbersOnly; // 0x120
	[SerializeField] // RVA: 0xE3DB20 Offset: 0xE3DB20 VA: 0xE3DB20
	private int _minValue; // 0x124
	[SerializeField] // RVA: 0xE3DB30 Offset: 0xE3DB30 VA: 0xE3DB30
	private int _maxValue; // 0x128
	[SerializeField] // RVA: 0xE3DB40 Offset: 0xE3DB40 VA: 0xE3DB40
	private bool _allowOverflow; // 0x12C
	[SerializeField] // RVA: 0xE3DB50 Offset: 0xE3DB50 VA: 0xE3DB50
	private StringChangeEvent _onTextChanged; // 0x130
	[SerializeField] // RVA: 0xE3DB60 Offset: 0xE3DB60 VA: 0xE3DB60
	private float _changeTimerMin; // 0x138
	[SerializeField] // RVA: 0xE3DB70 Offset: 0xE3DB70 VA: 0xE3DB70
	private float _changeTimerMax; // 0x13C
	private float _currentChangeTime; // 0x140
	private float _changeTimer; // 0x144
	private bool _isSelected; // 0x148
	[SerializeField] // RVA: 0xE3DB80 Offset: 0xE3DB80 VA: 0xE3DB80
	private int _index; // 0x14C

	// Properties
	public bool useNumbersOnly { get; set; }
	public int minValue { get; set; }
	public int maxValue { get; set; }
	public bool allowOverflow { get; set; }
	private bool isSelected { get; set; }
	public float changeTimerMin { get; set; }
	public float changeTimerMax { get; set; }
	public StringChangeEvent onTextChanged { get; set; }
	public string[] selectionOptions { get; set; }
	public int Index { get; set; }

	// Methods

	// RVA: 0x1217128 Offset: 0x1217128 VA: 0x1217128
	public bool get_useNumbersOnly() { }

	// RVA: 0x1217130 Offset: 0x1217130 VA: 0x1217130
	public void set_useNumbersOnly(bool value) { }

	// RVA: 0x121745C Offset: 0x121745C VA: 0x121745C
	public int get_minValue() { }

	// RVA: 0x1217464 Offset: 0x1217464 VA: 0x1217464
	public void set_minValue(int value) { }

	// RVA: 0x1217488 Offset: 0x1217488 VA: 0x1217488
	public int get_maxValue() { }

	// RVA: 0x1217490 Offset: 0x1217490 VA: 0x1217490
	public void set_maxValue(int value) { }

	// RVA: 0x12174AC Offset: 0x12174AC VA: 0x12174AC
	public bool get_allowOverflow() { }

	// RVA: 0x12174B4 Offset: 0x12174B4 VA: 0x12174B4
	public void set_allowOverflow(bool value) { }

	// RVA: 0x12174C0 Offset: 0x12174C0 VA: 0x12174C0
	private bool get_isSelected() { }

	// RVA: 0x12174C8 Offset: 0x12174C8 VA: 0x12174C8
	private void set_isSelected(bool value) { }

	// RVA: 0x12174E0 Offset: 0x12174E0 VA: 0x12174E0
	public float get_changeTimerMin() { }

	// RVA: 0x12174E8 Offset: 0x12174E8 VA: 0x12174E8
	public void set_changeTimerMin(float value) { }

	// RVA: 0x12174F0 Offset: 0x12174F0 VA: 0x12174F0
	public float get_changeTimerMax() { }

	// RVA: 0x12174F8 Offset: 0x12174F8 VA: 0x12174F8
	public void set_changeTimerMax(float value) { }

	// RVA: 0x1217500 Offset: 0x1217500 VA: 0x1217500
	public StringChangeEvent get_onTextChanged() { }

	// RVA: 0x1217508 Offset: 0x1217508 VA: 0x1217508
	public void set_onTextChanged(StringChangeEvent value) { }

	// RVA: 0x1217510 Offset: 0x1217510 VA: 0x1217510
	public string[] get_selectionOptions() { }

	// RVA: 0x1217518 Offset: 0x1217518 VA: 0x1217518
	public void set_selectionOptions(string[] value) { }

	// RVA: 0x1217528 Offset: 0x1217528 VA: 0x1217528
	public int get_Index() { }

	// RVA: 0x1217144 Offset: 0x1217144 VA: 0x1217144
	public void set_Index(int value) { }

	// RVA: 0x121755C Offset: 0x121755C VA: 0x121755C Slot: 4
	protected override void Awake() { }

	// RVA: 0x1217844 Offset: 0x1217844 VA: 0x1217844 Slot: 39
	protected virtual void Update() { }

	// RVA: 0x1217A2C Offset: 0x1217A2C VA: 0x1217A2C
	public string GetIndexedValueAsString() { }

	// RVA: 0x1217A78 Offset: 0x1217A78 VA: 0x1217A78
	public int GetIndexedValueAsInteger() { }

	// RVA: 0x1217B20 Offset: 0x1217B20 VA: 0x1217B20
	public bool GetIndexedValueAsBoolean() { }

	// RVA: 0x1217BB0 Offset: 0x1217BB0 VA: 0x1217BB0
	private void IncrementIndex() { }

	// RVA: 0x1217BE8 Offset: 0x1217BE8 VA: 0x1217BE8
	private void DecrementIndex() { }

	// RVA: 0x1217C20 Offset: 0x1217C20 VA: 0x1217C20 Slot: 36
	public override void OnSelect(BaseEventData eventData) { }

	// RVA: 0x1217C58 Offset: 0x1217C58 VA: 0x1217C58 Slot: 37
	public override void OnDeselect(BaseEventData eventData) { }

	// RVA: 0x1217C8C Offset: 0x1217C8C VA: 0x1217C8C Slot: 34
	public override void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x1217CC0 Offset: 0x1217CC0 VA: 0x1217CC0
	public void .ctor() { }
}

// Namespace: 
