// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 298581-299193

public class InputField : Selectable, IUpdateSelectedHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, ISubmitHandler, ICanvasElement, ILayoutElement // TypeDefIndex: 4744
{
	// Fields
	protected TouchScreenKeyboard m_Keyboard; // 0xF8
	private static readonly char[] kSeparators; // 0x0
	[SerializeField] // RVA: 0xDEA7B0 Offset: 0xDEA7B0 VA: 0xDEA7B0
	[FormerlySerializedAsAttribute] // RVA: 0xDEA7B0 Offset: 0xDEA7B0 VA: 0xDEA7B0
	protected Text m_TextComponent; // 0x100
	[SerializeField] // RVA: 0xDEA7FC Offset: 0xDEA7FC VA: 0xDEA7FC
	protected Graphic m_Placeholder; // 0x108
	[SerializeField] // RVA: 0xDEA80C Offset: 0xDEA80C VA: 0xDEA80C
	private InputField.ContentType m_ContentType; // 0x110
	[FormerlySerializedAsAttribute] // RVA: 0xDEA81C Offset: 0xDEA81C VA: 0xDEA81C
	[SerializeField] // RVA: 0xDEA81C Offset: 0xDEA81C VA: 0xDEA81C
	private InputField.InputType m_InputType; // 0x114
	[FormerlySerializedAsAttribute] // RVA: 0xDEA868 Offset: 0xDEA868 VA: 0xDEA868
	[SerializeField] // RVA: 0xDEA868 Offset: 0xDEA868 VA: 0xDEA868
	private char m_AsteriskChar; // 0x118
	[FormerlySerializedAsAttribute] // RVA: 0xDEA8B4 Offset: 0xDEA8B4 VA: 0xDEA8B4
	[SerializeField] // RVA: 0xDEA8B4 Offset: 0xDEA8B4 VA: 0xDEA8B4
	private TouchScreenKeyboardType m_KeyboardType; // 0x11C
	[SerializeField] // RVA: 0xDEA900 Offset: 0xDEA900 VA: 0xDEA900
	private InputField.LineType m_LineType; // 0x120
	[FormerlySerializedAsAttribute] // RVA: 0xDEA910 Offset: 0xDEA910 VA: 0xDEA910
	[SerializeField] // RVA: 0xDEA910 Offset: 0xDEA910 VA: 0xDEA910
	private bool m_HideMobileInput; // 0x124
	[FormerlySerializedAsAttribute] // RVA: 0xDEA95C Offset: 0xDEA95C VA: 0xDEA95C
	[SerializeField] // RVA: 0xDEA95C Offset: 0xDEA95C VA: 0xDEA95C
	private InputField.CharacterValidation m_CharacterValidation; // 0x128
	[FormerlySerializedAsAttribute] // RVA: 0xDEA9A8 Offset: 0xDEA9A8 VA: 0xDEA9A8
	[SerializeField] // RVA: 0xDEA9A8 Offset: 0xDEA9A8 VA: 0xDEA9A8
	private int m_CharacterLimit; // 0x12C
	[FormerlySerializedAsAttribute] // RVA: 0xDEA9F4 Offset: 0xDEA9F4 VA: 0xDEA9F4
	[FormerlySerializedAsAttribute] // RVA: 0xDEA9F4 Offset: 0xDEA9F4 VA: 0xDEA9F4
	[FormerlySerializedAsAttribute] // RVA: 0xDEA9F4 Offset: 0xDEA9F4 VA: 0xDEA9F4
	[SerializeField] // RVA: 0xDEA9F4 Offset: 0xDEA9F4 VA: 0xDEA9F4
	private InputField.SubmitEvent m_OnEndEdit; // 0x130
	[FormerlySerializedAsAttribute] // RVA: 0xDEAA88 Offset: 0xDEAA88 VA: 0xDEAA88
	[FormerlySerializedAsAttribute] // RVA: 0xDEAA88 Offset: 0xDEAA88 VA: 0xDEAA88
	[SerializeField] // RVA: 0xDEAA88 Offset: 0xDEAA88 VA: 0xDEAA88
	private InputField.OnChangeEvent m_OnValueChanged; // 0x138
	[FormerlySerializedAsAttribute] // RVA: 0xDEAAF8 Offset: 0xDEAAF8 VA: 0xDEAAF8
	[SerializeField] // RVA: 0xDEAAF8 Offset: 0xDEAAF8 VA: 0xDEAAF8
	private InputField.OnValidateInput m_OnValidateInput; // 0x140
	[FormerlySerializedAsAttribute] // RVA: 0xDEAB44 Offset: 0xDEAB44 VA: 0xDEAB44
	[SerializeField] // RVA: 0xDEAB44 Offset: 0xDEAB44 VA: 0xDEAB44
	private Color m_CaretColor; // 0x148
	[SerializeField] // RVA: 0xDEAB90 Offset: 0xDEAB90 VA: 0xDEAB90
	private bool m_CustomCaretColor; // 0x158
	[SerializeField] // RVA: 0xDEABA0 Offset: 0xDEABA0 VA: 0xDEABA0
	private Color m_SelectionColor; // 0x15C
	[SerializeField] // RVA: 0xDEABB0 Offset: 0xDEABB0 VA: 0xDEABB0
	[FormerlySerializedAsAttribute] // RVA: 0xDEABB0 Offset: 0xDEABB0 VA: 0xDEABB0
	protected string m_Text; // 0x170
	[SerializeField] // RVA: 0xDEABFC Offset: 0xDEABFC VA: 0xDEABFC
	[RangeAttribute] // RVA: 0xDEABFC Offset: 0xDEABFC VA: 0xDEABFC
	private float m_CaretBlinkRate; // 0x178
	[SerializeField] // RVA: 0xDEAC3C Offset: 0xDEAC3C VA: 0xDEAC3C
	[RangeAttribute] // RVA: 0xDEAC3C Offset: 0xDEAC3C VA: 0xDEAC3C
	private int m_CaretWidth; // 0x17C
	[SerializeField] // RVA: 0xDEAC7C Offset: 0xDEAC7C VA: 0xDEAC7C
	private bool m_ReadOnly; // 0x180
	protected int m_CaretPosition; // 0x184
	protected int m_CaretSelectPosition; // 0x188
	private RectTransform caretRectTrans; // 0x190
	protected UIVertex[] m_CursorVerts; // 0x198
	private TextGenerator m_InputTextCache; // 0x1A0
	private CanvasRenderer m_CachedInputRenderer; // 0x1A8
	private bool m_PreventFontCallback; // 0x1B0
	protected Mesh m_Mesh; // 0x1B8
	private bool m_AllowInput; // 0x1C0
	private bool m_ShouldActivateNextUpdate; // 0x1C1
	private bool m_UpdateDrag; // 0x1C2
	private bool m_DragPositionOutOfBounds; // 0x1C3
	private const float kHScrollSpeed = 0.05;
	private const float kVScrollSpeed = 0.1;
	protected bool m_CaretVisible; // 0x1C4
	private Coroutine m_BlinkCoroutine; // 0x1C8
	private float m_BlinkStartTime; // 0x1D0
	protected int m_DrawStart; // 0x1D4
	protected int m_DrawEnd; // 0x1D8
	private Coroutine m_DragCoroutine; // 0x1E0
	private string m_OriginalText; // 0x1E8
	private bool m_WasCanceled; // 0x1F0
	private bool m_HasDoneFocusTransition; // 0x1F1
	private WaitForSecondsRealtime m_WaitForSecondsRealtime; // 0x1F8
	private bool m_TouchKeyboardAllowsInPlaceEditing; // 0x200
	private const string kEmailSpecialCharacters = "!#$%&\'*+-/=?^_`{|}~";
	private Event m_ProcessingEvent; // 0x208
	private const int k_MaxTextLength = 16382;

	// Properties
	private BaseInput input { get; }
	private string compositionString { get; }
	protected Mesh mesh { get; }
	protected TextGenerator cachedInputTextGenerator { get; }
	public bool shouldHideMobileInput { get; set; }
	private bool shouldActivateOnSelect { get; }
	public string text { get; set; }
	public bool isFocused { get; }
	public float caretBlinkRate { get; set; }
	public int caretWidth { get; set; }
	public Text textComponent { get; set; }
	public Graphic placeholder { get; set; }
	public Color caretColor { get; set; }
	public bool customCaretColor { get; set; }
	public Color selectionColor { get; set; }
	public InputField.SubmitEvent onEndEdit { get; set; }
	[ObsoleteAttribute] // RVA: 0xDED8C4 Offset: 0xDED8C4 VA: 0xDED8C4
	public InputField.OnChangeEvent onValueChange { get; set; }
	public InputField.OnChangeEvent onValueChanged { get; set; }
	public InputField.OnValidateInput onValidateInput { get; set; }
	public int characterLimit { get; set; }
	public InputField.ContentType contentType { get; set; }
	public InputField.LineType lineType { get; set; }
	public InputField.InputType inputType { get; set; }
	public TouchScreenKeyboard touchScreenKeyboard { get; }
	public TouchScreenKeyboardType keyboardType { get; set; }
	public InputField.CharacterValidation characterValidation { get; set; }
	public bool readOnly { get; set; }
	public bool multiLine { get; }
	public char asteriskChar { get; set; }
	public bool wasCanceled { get; }
	protected int caretPositionInternal { get; set; }
	protected int caretSelectPositionInternal { get; set; }
	private bool hasSelection { get; }
	public int caretPosition { get; set; }
	public int selectionAnchorPosition { get; set; }
	public int selectionFocusPosition { get; set; }
	private static string clipboard { get; set; }
	public virtual float minWidth { get; }
	public virtual float preferredWidth { get; }
	public virtual float flexibleWidth { get; }
	public virtual float minHeight { get; }
	public virtual float preferredHeight { get; }
	public virtual float flexibleHeight { get; }
	public virtual int layoutPriority { get; }

	// Methods

	// RVA: 0x20997D0 Offset: 0x20997D0 VA: 0x20997D0
	private BaseInput get_input() { }

	// RVA: 0x2099910 Offset: 0x2099910 VA: 0x2099910
	private string get_compositionString() { }

	// RVA: 0x20999B4 Offset: 0x20999B4 VA: 0x20999B4
	protected void .ctor() { }

	// RVA: 0x2099BF0 Offset: 0x2099BF0 VA: 0x2099BF0
	protected Mesh get_mesh() { }

	// RVA: 0x2099C94 Offset: 0x2099C94 VA: 0x2099C94
	protected TextGenerator get_cachedInputTextGenerator() { }

	// RVA: 0x2099D00 Offset: 0x2099D00 VA: 0x2099D00
	public void set_shouldHideMobileInput(bool value) { }

	// RVA: 0x2099D60 Offset: 0x2099D60 VA: 0x2099D60
	public bool get_shouldHideMobileInput() { }

	// RVA: 0x2099DB4 Offset: 0x2099DB4 VA: 0x2099DB4
	private bool get_shouldActivateOnSelect() { }

	// RVA: 0x2099DD4 Offset: 0x2099DD4 VA: 0x2099DD4
	public string get_text() { }

	// RVA: 0x2099DDC Offset: 0x2099DDC VA: 0x2099DDC
	public void set_text(string value) { }

	// RVA: 0x209A0B4 Offset: 0x209A0B4 VA: 0x209A0B4
	public void SetTextWithoutNotify(string input) { }

	// RVA: 0x2099DE4 Offset: 0x2099DE4 VA: 0x2099DE4
	private void SetText(string value, bool sendCallback = True) { }

	// RVA: 0x209A5C0 Offset: 0x209A5C0 VA: 0x209A5C0
	public bool get_isFocused() { }

	// RVA: 0x209A5C8 Offset: 0x209A5C8 VA: 0x209A5C8
	public float get_caretBlinkRate() { }

	// RVA: 0x209A5D0 Offset: 0x209A5D0 VA: 0x209A5D0
	public void set_caretBlinkRate(float value) { }

	// RVA: 0x209A6B4 Offset: 0x209A6B4 VA: 0x209A6B4
	public int get_caretWidth() { }

	// RVA: 0x209A6BC Offset: 0x209A6BC VA: 0x209A6BC
	public void set_caretWidth(int value) { }

	// RVA: 0x209A7A0 Offset: 0x209A7A0 VA: 0x209A7A0
	public Text get_textComponent() { }

	// RVA: 0x209A7A8 Offset: 0x209A7A8 VA: 0x209A7A8
	public void set_textComponent(Text value) { }

	// RVA: 0x209A9FC Offset: 0x209A9FC VA: 0x209A9FC
	public Graphic get_placeholder() { }

	// RVA: 0x209AA04 Offset: 0x209AA04 VA: 0x209AA04
	public void set_placeholder(Graphic value) { }

	// RVA: 0x209AA64 Offset: 0x209AA64 VA: 0x209AA64
	public Color get_caretColor() { }

	// RVA: 0x209AAAC Offset: 0x209AAAC VA: 0x209AAAC
	public void set_caretColor(Color value) { }

	// RVA: 0x209AAE8 Offset: 0x209AAE8 VA: 0x209AAE8
	public bool get_customCaretColor() { }

	// RVA: 0x209AAF0 Offset: 0x209AAF0 VA: 0x209AAF0
	public void set_customCaretColor(bool value) { }

	// RVA: 0x209AB14 Offset: 0x209AB14 VA: 0x209AB14
	public Color get_selectionColor() { }

	// RVA: 0x209AB28 Offset: 0x209AB28 VA: 0x209AB28
	public void set_selectionColor(Color value) { }

	// RVA: 0x209AB64 Offset: 0x209AB64 VA: 0x209AB64
	public InputField.SubmitEvent get_onEndEdit() { }

	// RVA: 0x209AB6C Offset: 0x209AB6C VA: 0x209AB6C
	public void set_onEndEdit(InputField.SubmitEvent value) { }

	// RVA: 0x209ABCC Offset: 0x209ABCC VA: 0x209ABCC
	public InputField.OnChangeEvent get_onValueChange() { }

	// RVA: 0x209ABD4 Offset: 0x209ABD4 VA: 0x209ABD4
	public void set_onValueChange(InputField.OnChangeEvent value) { }

	// RVA: 0x209AC38 Offset: 0x209AC38 VA: 0x209AC38
	public InputField.OnChangeEvent get_onValueChanged() { }

	// RVA: 0x209ABD8 Offset: 0x209ABD8 VA: 0x209ABD8
	public void set_onValueChanged(InputField.OnChangeEvent value) { }

	// RVA: 0x209AC40 Offset: 0x209AC40 VA: 0x209AC40
	public InputField.OnValidateInput get_onValidateInput() { }

	// RVA: 0x209AC48 Offset: 0x209AC48 VA: 0x209AC48
	public void set_onValidateInput(InputField.OnValidateInput value) { }

	// RVA: 0x209ACA8 Offset: 0x209ACA8 VA: 0x209ACA8
	public int get_characterLimit() { }

	// RVA: 0x209ACB0 Offset: 0x209ACB0 VA: 0x209ACB0
	public void set_characterLimit(int value) { }

	// RVA: 0x209AD74 Offset: 0x209AD74 VA: 0x209AD74
	public InputField.ContentType get_contentType() { }

	// RVA: 0x209AD7C Offset: 0x209AD7C VA: 0x209AD7C
	public void set_contentType(InputField.ContentType value) { }

	// RVA: 0x209AEB0 Offset: 0x209AEB0 VA: 0x209AEB0
	public InputField.LineType get_lineType() { }

	// RVA: 0x209AEB8 Offset: 0x209AEB8 VA: 0x209AEB8
	public void set_lineType(InputField.LineType value) { }

	// RVA: 0x209AFEC Offset: 0x209AFEC VA: 0x209AFEC
	public InputField.InputType get_inputType() { }

	// RVA: 0x209AFF4 Offset: 0x209AFF4 VA: 0x209AFF4
	public void set_inputType(InputField.InputType value) { }

	// RVA: 0x209B098 Offset: 0x209B098 VA: 0x209B098
	public TouchScreenKeyboard get_touchScreenKeyboard() { }

	// RVA: 0x209B0A0 Offset: 0x209B0A0 VA: 0x209B0A0
	public TouchScreenKeyboardType get_keyboardType() { }

	// RVA: 0x209B0A8 Offset: 0x209B0A8 VA: 0x209B0A8
	public void set_keyboardType(TouchScreenKeyboardType value) { }

	// RVA: 0x209B134 Offset: 0x209B134 VA: 0x209B134
	public InputField.CharacterValidation get_characterValidation() { }

	// RVA: 0x209B13C Offset: 0x209B13C VA: 0x209B13C
	public void set_characterValidation(InputField.CharacterValidation value) { }

	// RVA: 0x209B1C8 Offset: 0x209B1C8 VA: 0x209B1C8
	public bool get_readOnly() { }

	// RVA: 0x209B1D0 Offset: 0x209B1D0 VA: 0x209B1D0
	public void set_readOnly(bool value) { }

	// RVA: 0x209B1DC Offset: 0x209B1DC VA: 0x209B1DC
	public bool get_multiLine() { }

	// RVA: 0x209B1F0 Offset: 0x209B1F0 VA: 0x209B1F0
	public char get_asteriskChar() { }

	// RVA: 0x209B1F8 Offset: 0x209B1F8 VA: 0x209B1F8
	public void set_asteriskChar(char value) { }

	// RVA: 0x209B274 Offset: 0x209B274 VA: 0x209B274
	public bool get_wasCanceled() { }

	// RVA: 0x209B27C Offset: 0x209B27C VA: 0x209B27C
	protected void ClampPos(ref int pos) { }

	// RVA: 0x209B2B4 Offset: 0x209B2B4 VA: 0x209B2B4
	protected int get_caretPositionInternal() { }

	// RVA: 0x209B2E4 Offset: 0x209B2E4 VA: 0x209B2E4
	protected void set_caretPositionInternal(int value) { }

	// RVA: 0x209B31C Offset: 0x209B31C VA: 0x209B31C
	protected int get_caretSelectPositionInternal() { }

	// RVA: 0x209B34C Offset: 0x209B34C VA: 0x209B34C
	protected void set_caretSelectPositionInternal(int value) { }

	// RVA: 0x209B384 Offset: 0x209B384 VA: 0x209B384
	private bool get_hasSelection() { }

	// RVA: 0x209B3B8 Offset: 0x209B3B8 VA: 0x209B3B8
	public int get_caretPosition() { }

	// RVA: 0x209B3E8 Offset: 0x209B3E8 VA: 0x209B3E8
	public void set_caretPosition(int value) { }

	// RVA: 0x209B4D4 Offset: 0x209B4D4 VA: 0x209B4D4
	public int get_selectionAnchorPosition() { }

	// RVA: 0x209B414 Offset: 0x209B414 VA: 0x209B414
	public void set_selectionAnchorPosition(int value) { }

	// RVA: 0x209B504 Offset: 0x209B504 VA: 0x209B504
	public int get_selectionFocusPosition() { }

	// RVA: 0x209B474 Offset: 0x209B474 VA: 0x209B474
	public void set_selectionFocusPosition(int value) { }

	// RVA: 0x209B534 Offset: 0x209B534 VA: 0x209B534 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x209B774 Offset: 0x209B774 VA: 0x209B774 Slot: 7
	protected override void OnDisable() { }

	[IteratorStateMachineAttribute] // RVA: 0xDEBEC4 Offset: 0xDEBEC4 VA: 0xDEBEC4
	// RVA: 0x209BB34 Offset: 0x209BB34 VA: 0x209BB34
	private IEnumerator CaretBlink() { }

	// RVA: 0x209BBA4 Offset: 0x209BBA4 VA: 0x209BBA4
	private void SetCaretVisible() { }

	// RVA: 0x209A654 Offset: 0x209A654 VA: 0x209A654
	private void SetCaretActive() { }

	// RVA: 0x209BBE4 Offset: 0x209BBE4 VA: 0x209BBE4
	private void UpdateCaretMaterial() { }

	// RVA: 0x209BD10 Offset: 0x209BD10 VA: 0x209BD10
	protected void OnFocus() { }

	// RVA: 0x209BD14 Offset: 0x209BD14 VA: 0x209BD14
	protected void SelectAll() { }

	// RVA: 0x209BD60 Offset: 0x209BD60 VA: 0x209BD60
	public void MoveTextEnd(bool shift) { }

	// RVA: 0x209BDFC Offset: 0x209BDFC VA: 0x209BDFC
	public void MoveTextStart(bool shift) { }

	// RVA: 0x209BE84 Offset: 0x209BE84 VA: 0x209BE84
	private static string get_clipboard() { }

	// RVA: 0x209BE8C Offset: 0x209BE8C VA: 0x209BE8C
	private static void set_clipboard(string value) { }

	// RVA: 0x209BE94 Offset: 0x209BE94 VA: 0x209BE94
	private bool InPlaceEditing() { }

	// RVA: 0x209BED0 Offset: 0x209BED0 VA: 0x209BED0
	private void UpdateCaretFromKeyboard() { }

	// RVA: 0x209BFBC Offset: 0x209BFBC VA: 0x209BFBC Slot: 59
	protected virtual void LateUpdate() { }

	[ObsoleteAttribute] // RVA: 0xDEBF28 Offset: 0xDEBF28 VA: 0xDEBF28
	// RVA: 0x209D398 Offset: 0x209D398 VA: 0x209D398
	public Vector2 ScreenToLocal(Vector2 screen) { }

	// RVA: 0x209D68C Offset: 0x209D68C VA: 0x209D68C
	private int GetUnclampedCharacterLineFromPosition(Vector2 pos, TextGenerator generator) { }

	// RVA: 0x209D8C0 Offset: 0x209D8C0 VA: 0x209D8C0
	protected int GetCharacterIndexFromPosition(Vector2 pos) { }

	// RVA: 0x209DD5C Offset: 0x209DD5C VA: 0x209DD5C
	private bool MayDrag(PointerEventData eventData) { }

	// RVA: 0x209DE4C Offset: 0x209DE4C VA: 0x209DE4C Slot: 60
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x209DE78 Offset: 0x209DE78 VA: 0x209DE78 Slot: 61
	public virtual void OnDrag(PointerEventData eventData) { }

	[IteratorStateMachineAttribute] // RVA: 0xDEBF60 Offset: 0xDEBF60 VA: 0xDEBF60
	// RVA: 0x209E058 Offset: 0x209E058 VA: 0x209E058
	private IEnumerator MouseDragOutsideRect(PointerEventData eventData) { }

	// RVA: 0x209E0D4 Offset: 0x209E0D4 VA: 0x209E0D4 Slot: 62
	public virtual void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x209E0FC Offset: 0x209E0FC VA: 0x209E0FC Slot: 32
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x209E2FC Offset: 0x209E2FC VA: 0x209E2FC
	protected InputField.EditState KeyPressed(Event evt) { }

	// RVA: 0x209EE78 Offset: 0x209EE78 VA: 0x209EE78
	private bool IsValidChar(char c) { }

	// RVA: 0x209EEE8 Offset: 0x209EEE8 VA: 0x209EEE8
	public void ProcessEvent(Event e) { }

	// RVA: 0x209EEEC Offset: 0x209EEEC VA: 0x209EEEC Slot: 63
	public virtual void OnUpdateSelected(BaseEventData eventData) { }

	// RVA: 0x209E888 Offset: 0x209E888 VA: 0x209E888
	private string GetSelectedString() { }

	// RVA: 0x209F020 Offset: 0x209F020 VA: 0x209F020
	private int FindtNextWordBegin() { }

	// RVA: 0x209ECD8 Offset: 0x209ECD8 VA: 0x209ECD8
	private void MoveRight(bool shift, bool ctrl) { }

	// RVA: 0x209F0F4 Offset: 0x209F0F4 VA: 0x209F0F4
	private int FindtPrevWordBegin() { }

	// RVA: 0x209EB50 Offset: 0x209EB50 VA: 0x209EB50
	private void MoveLeft(bool shift, bool ctrl) { }

	// RVA: 0x209F1AC Offset: 0x209F1AC VA: 0x209F1AC
	private int DetermineCharacterLine(int charPos, TextGenerator generator) { }

	// RVA: 0x209F2CC Offset: 0x209F2CC VA: 0x209F2CC
	private int LineUpCharacterPosition(int originalPos, bool goToFirstChar) { }

	// RVA: 0x209F63C Offset: 0x209F63C VA: 0x209F63C
	private int LineDownCharacterPosition(int originalPos, bool goToLastChar) { }

	// RVA: 0x209EE6C Offset: 0x209EE6C VA: 0x209EE6C
	private void MoveDown(bool shift) { }

	// RVA: 0x209F908 Offset: 0x209F908 VA: 0x209F908
	private void MoveDown(bool shift, bool goToLastChar) { }

	// RVA: 0x209EE60 Offset: 0x209EE60 VA: 0x209EE60
	private void MoveUp(bool shift) { }

	// RVA: 0x209FAA0 Offset: 0x209FAA0 VA: 0x209FAA0
	private void MoveUp(bool shift, bool goToFirstChar) { }

	// RVA: 0x209E938 Offset: 0x209E938 VA: 0x209E938
	private void Delete() { }

	// RVA: 0x209E7E0 Offset: 0x209E7E0 VA: 0x209E7E0
	private void ForwardSpace() { }

	// RVA: 0x209E6F0 Offset: 0x209E6F0 VA: 0x209E6F0
	private void Backspace() { }

	// RVA: 0x209FC44 Offset: 0x209FC44 VA: 0x209FC44
	private void Insert(char c) { }

	// RVA: 0x209EAF8 Offset: 0x209EAF8 VA: 0x209EAF8
	private void UpdateTouchKeyboardFromEditChanges() { }

	// RVA: 0x209D374 Offset: 0x209D374 VA: 0x209D374
	private void SendOnValueChangedAndUpdateLabel() { }

	// RVA: 0x209A0BC Offset: 0x209A0BC VA: 0x209A0BC
	private void SendOnValueChanged() { }

	// RVA: 0x209FD30 Offset: 0x209FD30 VA: 0x209FD30
	protected void SendOnSubmit() { }

	// RVA: 0x209FDAC Offset: 0x209FDAC VA: 0x209FDAC Slot: 64
	protected virtual void Append(string input) { }

	// RVA: 0x209FE6C Offset: 0x209FE6C VA: 0x209FE6C Slot: 65
	protected virtual void Append(char input) { }

	// RVA: 0x209A138 Offset: 0x209A138 VA: 0x209A138
	protected void UpdateLabel() { }

	// RVA: 0x20A0BD0 Offset: 0x20A0BD0 VA: 0x20A0BD0
	private bool IsSelectionVisible() { }

	// RVA: 0x20A0C40 Offset: 0x20A0C40 VA: 0x20A0C40
	private static int GetLineStartPosition(TextGenerator gen, int line) { }

	// RVA: 0x209DBB0 Offset: 0x209DBB0 VA: 0x209DBB0
	private static int GetLineEndPosition(TextGenerator gen, int line) { }

	// RVA: 0x209FFCC Offset: 0x209FFCC VA: 0x209FFCC
	private void SetDrawRangeToContainCaretPosition(int caretPos) { }

	// RVA: 0x20A0DD0 Offset: 0x20A0DD0 VA: 0x20A0DD0
	public void ForceLabelUpdate() { }

	// RVA: 0x209A738 Offset: 0x209A738 VA: 0x209A738
	private void MarkGeometryAsDirty() { }

	// RVA: 0x20A0DD4 Offset: 0x20A0DD4 VA: 0x20A0DD4 Slot: 66
	public virtual void Rebuild(CanvasUpdate update) { }

	// RVA: 0x20A11DC Offset: 0x20A11DC VA: 0x20A11DC Slot: 67
	public virtual void LayoutComplete() { }

	// RVA: 0x20A11E0 Offset: 0x20A11E0 VA: 0x20A11E0 Slot: 68
	public virtual void GraphicUpdateComplete() { }

	// RVA: 0x20A0DE4 Offset: 0x20A0DE4 VA: 0x20A0DE4
	private void UpdateGeometry() { }

	// RVA: 0x209C6F4 Offset: 0x209C6F4 VA: 0x209C6F4
	private void AssignPositioningIfNeeded() { }

	// RVA: 0x20A11E4 Offset: 0x20A11E4 VA: 0x20A11E4
	private void OnFillVBO(Mesh vbo) { }

	// RVA: 0x20A13D8 Offset: 0x20A13D8 VA: 0x20A13D8
	private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset) { }

	// RVA: 0x20A2508 Offset: 0x20A2508 VA: 0x20A2508
	private void CreateCursorVerts() { }

	// RVA: 0x20A1BBC Offset: 0x20A1BBC VA: 0x20A1BBC
	private void GenerateHighlight(VertexHelper vbo, Vector2 roundingOffset) { }

	// RVA: 0x209CCFC Offset: 0x209CCFC VA: 0x209CCFC
	protected char Validate(string text, int pos, char ch) { }

	// RVA: 0x20A2658 Offset: 0x20A2658 VA: 0x20A2658
	public void ActivateInputField() { }

	// RVA: 0x209C3AC Offset: 0x209C3AC VA: 0x209C3AC
	private void ActivateInputFieldInternal() { }

	// RVA: 0x20A2798 Offset: 0x20A2798 VA: 0x20A2798 Slot: 36
	public override void OnSelect(BaseEventData eventData) { }

	// RVA: 0x20A27DC Offset: 0x20A27DC VA: 0x20A27DC Slot: 69
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x209B98C Offset: 0x209B98C VA: 0x209B98C
	public void DeactivateInputField() { }

	// RVA: 0x20A27FC Offset: 0x20A27FC VA: 0x20A27FC Slot: 37
	public override void OnDeselect(BaseEventData eventData) { }

	// RVA: 0x20A282C Offset: 0x20A282C VA: 0x20A282C Slot: 70
	public virtual void OnSubmit(BaseEventData eventData) { }

	// RVA: 0x209ADF8 Offset: 0x209ADF8 VA: 0x209ADF8
	private void EnforceContentType() { }

	// RVA: 0x2099B40 Offset: 0x2099B40 VA: 0x2099B40
	private void EnforceTextHOverflow() { }

	// RVA: 0x209AF7C Offset: 0x209AF7C VA: 0x209AF7C
	private void SetToCustomIfContentTypeIsNot(InputField.ContentType[] allowedContentTypes) { }

	// RVA: 0x209B080 Offset: 0x209B080 VA: 0x209B080
	private void SetToCustom() { }

	// RVA: 0x20A2880 Offset: 0x20A2880 VA: 0x20A2880 Slot: 26
	protected override void DoStateTransition(Selectable.SelectionState state, bool instant) { }

	// RVA: 0x20A28AC Offset: 0x20A28AC VA: 0x20A28AC Slot: 71
	public virtual void CalculateLayoutInputHorizontal() { }

	// RVA: 0x20A28B0 Offset: 0x20A28B0 VA: 0x20A28B0 Slot: 72
	public virtual void CalculateLayoutInputVertical() { }

	// RVA: 0x20A28B4 Offset: 0x20A28B4 VA: 0x20A28B4 Slot: 73
	public virtual float get_minWidth() { }

	// RVA: 0x20A28BC Offset: 0x20A28BC VA: 0x20A28BC Slot: 74
	public virtual float get_preferredWidth() { }

	// RVA: 0x20A2A1C Offset: 0x20A2A1C VA: 0x20A2A1C Slot: 75
	public virtual float get_flexibleWidth() { }

	// RVA: 0x20A2A24 Offset: 0x20A2A24 VA: 0x20A2A24 Slot: 76
	public virtual float get_minHeight() { }

	// RVA: 0x20A2A2C Offset: 0x20A2A2C VA: 0x20A2A2C Slot: 77
	public virtual float get_preferredHeight() { }

	// RVA: 0x20A2BA8 Offset: 0x20A2BA8 VA: 0x20A2BA8 Slot: 78
	public virtual float get_flexibleHeight() { }

	// RVA: 0x20A2BB0 Offset: 0x20A2BB0 VA: 0x20A2BB0 Slot: 79
	public virtual int get_layoutPriority() { }

	// RVA: 0x20A2BB8 Offset: 0x20A2BB8 VA: 0x20A2BB8
	private static void .cctor() { }

	// RVA: 0x20A2C34 Offset: 0x20A2C34 VA: 0x20A2C34 Slot: 46
	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }
}

// Namespace: 
