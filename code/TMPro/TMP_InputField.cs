// namespace: TMPro
// kind: class
// source: dump.cs lines 391876-392749

public class TMP_InputField : Selectable, IUpdateSelectedHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, ISubmitHandler, ICanvasElement, ILayoutElement, IScrollHandler // TypeDefIndex: 7091
{
	// Fields
	protected TouchScreenKeyboard m_SoftKeyboard; // 0xF8
	private static readonly char[] kSeparators; // 0x0
	[SerializeField] // RVA: 0xE2337C Offset: 0xE2337C VA: 0xE2337C
	protected RectTransform m_TextViewport; // 0x100
	[SerializeField] // RVA: 0xE2338C Offset: 0xE2338C VA: 0xE2338C
	protected TMP_Text m_TextComponent; // 0x108
	protected RectTransform m_TextComponentRectTransform; // 0x110
	[SerializeField] // RVA: 0xE2339C Offset: 0xE2339C VA: 0xE2339C
	protected Graphic m_Placeholder; // 0x118
	[SerializeField] // RVA: 0xE233AC Offset: 0xE233AC VA: 0xE233AC
	protected Scrollbar m_VerticalScrollbar; // 0x120
	[SerializeField] // RVA: 0xE233BC Offset: 0xE233BC VA: 0xE233BC
	protected TMP_ScrollbarEventHandler m_VerticalScrollbarEventHandler; // 0x128
	private bool m_IsDrivenByLayoutComponents; // 0x130
	private float m_ScrollPosition; // 0x134
	[SerializeField] // RVA: 0xE233CC Offset: 0xE233CC VA: 0xE233CC
	protected float m_ScrollSensitivity; // 0x138
	[SerializeField] // RVA: 0xE233DC Offset: 0xE233DC VA: 0xE233DC
	private TMP_InputField.ContentType m_ContentType; // 0x13C
	[SerializeField] // RVA: 0xE233EC Offset: 0xE233EC VA: 0xE233EC
	private TMP_InputField.InputType m_InputType; // 0x140
	[SerializeField] // RVA: 0xE233FC Offset: 0xE233FC VA: 0xE233FC
	private char m_AsteriskChar; // 0x144
	[SerializeField] // RVA: 0xE2340C Offset: 0xE2340C VA: 0xE2340C
	private TouchScreenKeyboardType m_KeyboardType; // 0x148
	[SerializeField] // RVA: 0xE2341C Offset: 0xE2341C VA: 0xE2341C
	private TMP_InputField.LineType m_LineType; // 0x14C
	[SerializeField] // RVA: 0xE2342C Offset: 0xE2342C VA: 0xE2342C
	private bool m_HideMobileInput; // 0x150
	[SerializeField] // RVA: 0xE2343C Offset: 0xE2343C VA: 0xE2343C
	private bool m_HideSoftKeyboard; // 0x151
	[SerializeField] // RVA: 0xE2344C Offset: 0xE2344C VA: 0xE2344C
	private TMP_InputField.CharacterValidation m_CharacterValidation; // 0x154
	[SerializeField] // RVA: 0xE2345C Offset: 0xE2345C VA: 0xE2345C
	private string m_RegexValue; // 0x158
	[SerializeField] // RVA: 0xE2346C Offset: 0xE2346C VA: 0xE2346C
	private float m_GlobalPointSize; // 0x160
	[SerializeField] // RVA: 0xE2347C Offset: 0xE2347C VA: 0xE2347C
	private int m_CharacterLimit; // 0x164
	[SerializeField] // RVA: 0xE2348C Offset: 0xE2348C VA: 0xE2348C
	private TMP_InputField.SubmitEvent m_OnEndEdit; // 0x168
	[SerializeField] // RVA: 0xE2349C Offset: 0xE2349C VA: 0xE2349C
	private TMP_InputField.SubmitEvent m_OnSubmit; // 0x170
	[SerializeField] // RVA: 0xE234AC Offset: 0xE234AC VA: 0xE234AC
	private TMP_InputField.SelectionEvent m_OnSelect; // 0x178
	[SerializeField] // RVA: 0xE234BC Offset: 0xE234BC VA: 0xE234BC
	private TMP_InputField.SelectionEvent m_OnDeselect; // 0x180
	[SerializeField] // RVA: 0xE234CC Offset: 0xE234CC VA: 0xE234CC
	private TMP_InputField.TextSelectionEvent m_OnTextSelection; // 0x188
	[SerializeField] // RVA: 0xE234DC Offset: 0xE234DC VA: 0xE234DC
	private TMP_InputField.TextSelectionEvent m_OnEndTextSelection; // 0x190
	[SerializeField] // RVA: 0xE234EC Offset: 0xE234EC VA: 0xE234EC
	private TMP_InputField.OnChangeEvent m_OnValueChanged; // 0x198
	[SerializeField] // RVA: 0xE234FC Offset: 0xE234FC VA: 0xE234FC
	private TMP_InputField.TouchScreenKeyboardEvent m_OnTouchScreenKeyboardStatusChanged; // 0x1A0
	[SerializeField] // RVA: 0xE2350C Offset: 0xE2350C VA: 0xE2350C
	private TMP_InputField.OnValidateInput m_OnValidateInput; // 0x1A8
	[SerializeField] // RVA: 0xE2351C Offset: 0xE2351C VA: 0xE2351C
	private Color m_CaretColor; // 0x1B0
	[SerializeField] // RVA: 0xE2352C Offset: 0xE2352C VA: 0xE2352C
	private bool m_CustomCaretColor; // 0x1C0
	[SerializeField] // RVA: 0xE2353C Offset: 0xE2353C VA: 0xE2353C
	private Color m_SelectionColor; // 0x1C4
	[SerializeField] // RVA: 0xE2354C Offset: 0xE2354C VA: 0xE2354C
	[TextAreaAttribute] // RVA: 0xE2354C Offset: 0xE2354C VA: 0xE2354C
	protected string m_Text; // 0x1D8
	[SerializeField] // RVA: 0xE2358C Offset: 0xE2358C VA: 0xE2358C
	[RangeAttribute] // RVA: 0xE2358C Offset: 0xE2358C VA: 0xE2358C
	private float m_CaretBlinkRate; // 0x1E0
	[SerializeField] // RVA: 0xE235CC Offset: 0xE235CC VA: 0xE235CC
	[RangeAttribute] // RVA: 0xE235CC Offset: 0xE235CC VA: 0xE235CC
	private int m_CaretWidth; // 0x1E4
	[SerializeField] // RVA: 0xE2360C Offset: 0xE2360C VA: 0xE2360C
	private bool m_ReadOnly; // 0x1E8
	[SerializeField] // RVA: 0xE2361C Offset: 0xE2361C VA: 0xE2361C
	private bool m_RichText; // 0x1E9
	protected int m_StringPosition; // 0x1EC
	protected int m_StringSelectPosition; // 0x1F0
	protected int m_CaretPosition; // 0x1F4
	protected int m_CaretSelectPosition; // 0x1F8
	private RectTransform caretRectTrans; // 0x200
	protected UIVertex[] m_CursorVerts; // 0x208
	private CanvasRenderer m_CachedInputRenderer; // 0x210
	private Vector2 m_LastPosition; // 0x218
	protected Mesh m_Mesh; // 0x220
	private bool m_AllowInput; // 0x228
	private bool m_ShouldActivateNextUpdate; // 0x229
	private bool m_UpdateDrag; // 0x22A
	private bool m_DragPositionOutOfBounds; // 0x22B
	private const float kHScrollSpeed = 0.05;
	private const float kVScrollSpeed = 0.1;
	protected bool m_CaretVisible; // 0x22C
	private Coroutine m_BlinkCoroutine; // 0x230
	private float m_BlinkStartTime; // 0x238
	private Coroutine m_DragCoroutine; // 0x240
	private string m_OriginalText; // 0x248
	private bool m_WasCanceled; // 0x250
	private bool m_HasDoneFocusTransition; // 0x251
	private WaitForSecondsRealtime m_WaitForSecondsRealtime; // 0x258
	private bool m_PreventCallback; // 0x260
	private bool m_TouchKeyboardAllowsInPlaceEditing; // 0x261
	private bool m_IsTextComponentUpdateRequired; // 0x262
	private bool m_IsScrollbarUpdateRequired; // 0x263
	private bool m_IsUpdatingScrollbarValues; // 0x264
	private bool m_isLastKeyBackspace; // 0x265
	private float m_PointerDownClickStartTime; // 0x268
	private float m_KeyDownStartTime; // 0x26C
	private float m_DoubleClickDelay; // 0x270
	private const string kEmailSpecialCharacters = "!#$%&\'*+-/=?^_`{|}~";
	[SerializeField] // RVA: 0xE2362C Offset: 0xE2362C VA: 0xE2362C
	protected TMP_FontAsset m_GlobalFontAsset; // 0x278
	[SerializeField] // RVA: 0xE2363C Offset: 0xE2363C VA: 0xE2363C
	protected bool m_OnFocusSelectAll; // 0x280
	protected bool m_isSelectAll; // 0x281
	[SerializeField] // RVA: 0xE2364C Offset: 0xE2364C VA: 0xE2364C
	protected bool m_ResetOnDeActivation; // 0x282
	private bool m_SelectionStillActive; // 0x283
	private bool m_ReleaseSelection; // 0x284
	private GameObject m_SelectedObject; // 0x288
	[SerializeField] // RVA: 0xE2365C Offset: 0xE2365C VA: 0xE2365C
	private bool m_RestoreOriginalTextOnEscape; // 0x290
	[SerializeField] // RVA: 0xE2366C Offset: 0xE2366C VA: 0xE2366C
	protected bool m_isRichTextEditingAllowed; // 0x291
	[SerializeField] // RVA: 0xE2367C Offset: 0xE2367C VA: 0xE2367C
	protected int m_LineLimit; // 0x294
	[SerializeField] // RVA: 0xE2368C Offset: 0xE2368C VA: 0xE2368C
	protected TMP_InputValidator m_InputValidator; // 0x298
	private bool m_isSelected; // 0x2A0
	private bool m_IsStringPositionDirty; // 0x2A1
	private bool m_IsCaretPositionDirty; // 0x2A2
	private bool m_forceRectTransformAdjustment; // 0x2A3
	private Event m_ProcessingEvent; // 0x2A8

	// Properties
	private BaseInput inputSystem { get; }
	private string compositionString { get; }
	protected Mesh mesh { get; }
	public bool shouldHideMobileInput { get; set; }
	public bool shouldHideSoftKeyboard { get; set; }
	public string text { get; set; }
	public bool isFocused { get; }
	public float caretBlinkRate { get; set; }
	public int caretWidth { get; set; }
	public RectTransform textViewport { get; set; }
	public TMP_Text textComponent { get; set; }
	public Graphic placeholder { get; set; }
	public Scrollbar verticalScrollbar { get; set; }
	public float scrollSensitivity { get; set; }
	public Color caretColor { get; set; }
	public bool customCaretColor { get; set; }
	public Color selectionColor { get; set; }
	public TMP_InputField.SubmitEvent onEndEdit { get; set; }
	public TMP_InputField.SubmitEvent onSubmit { get; set; }
	public TMP_InputField.SelectionEvent onSelect { get; set; }
	public TMP_InputField.SelectionEvent onDeselect { get; set; }
	public TMP_InputField.TextSelectionEvent onTextSelection { get; set; }
	public TMP_InputField.TextSelectionEvent onEndTextSelection { get; set; }
	public TMP_InputField.OnChangeEvent onValueChanged { get; set; }
	public TMP_InputField.TouchScreenKeyboardEvent onTouchScreenKeyboardStatusChanged { get; set; }
	public TMP_InputField.OnValidateInput onValidateInput { get; set; }
	public int characterLimit { get; set; }
	public float pointSize { get; set; }
	public TMP_FontAsset fontAsset { get; set; }
	public bool onFocusSelectAll { get; set; }
	public bool resetOnDeActivation { get; set; }
	public bool restoreOriginalTextOnEscape { get; set; }
	public bool isRichTextEditingAllowed { get; set; }
	public TMP_InputField.ContentType contentType { get; set; }
	public TMP_InputField.LineType lineType { get; set; }
	public int lineLimit { get; set; }
	public TMP_InputField.InputType inputType { get; set; }
	public TouchScreenKeyboardType keyboardType { get; set; }
	public TMP_InputField.CharacterValidation characterValidation { get; set; }
	public TMP_InputValidator inputValidator { get; set; }
	public bool readOnly { get; set; }
	public bool richText { get; set; }
	public bool multiLine { get; }
	public char asteriskChar { get; set; }
	public bool wasCanceled { get; }
	protected int caretPositionInternal { get; set; }
	protected int stringPositionInternal { get; set; }
	protected int caretSelectPositionInternal { get; set; }
	protected int stringSelectPositionInternal { get; set; }
	private bool hasSelection { get; }
	public int caretPosition { get; set; }
	public int selectionAnchorPosition { get; set; }
	public int selectionFocusPosition { get; set; }
	public int stringPosition { get; set; }
	public int selectionStringAnchorPosition { get; set; }
	public int selectionStringFocusPosition { get; set; }
	private static string clipboard { get; set; }
	public virtual float minWidth { get; }
	public virtual float preferredWidth { get; }
	public virtual float flexibleWidth { get; }
	public virtual float minHeight { get; }
	public virtual float preferredHeight { get; }
	public virtual float flexibleHeight { get; }
	public virtual int layoutPriority { get; }

	// Methods

	// RVA: 0x14FFD9C Offset: 0x14FFD9C VA: 0x14FFD9C
	private BaseInput get_inputSystem() { }

	// RVA: 0x14FFEDC Offset: 0x14FFEDC VA: 0x14FFEDC
	private string get_compositionString() { }

	// RVA: 0x14FFF80 Offset: 0x14FFF80 VA: 0x14FFF80
	protected void .ctor() { }

	// RVA: 0x15002A4 Offset: 0x15002A4 VA: 0x15002A4
	protected Mesh get_mesh() { }

	// RVA: 0x1500348 Offset: 0x1500348 VA: 0x1500348
	public bool get_shouldHideMobileInput() { }

	// RVA: 0x150039C Offset: 0x150039C VA: 0x150039C
	public void set_shouldHideMobileInput(bool value) { }

	// RVA: 0x150043C Offset: 0x150043C VA: 0x150043C
	public bool get_shouldHideSoftKeyboard() { }

	// RVA: 0x15004B0 Offset: 0x15004B0 VA: 0x15004B0
	public void set_shouldHideSoftKeyboard(bool value) { }

	// RVA: 0x15005AC Offset: 0x15005AC VA: 0x15005AC
	private bool isKeyboardUsingEvents() { }

	// RVA: 0x15005E8 Offset: 0x15005E8 VA: 0x15005E8
	public string get_text() { }

	// RVA: 0x15005F0 Offset: 0x15005F0 VA: 0x15005F0
	public void set_text(string value) { }

	// RVA: 0x1500728 Offset: 0x1500728 VA: 0x1500728
	public void SetTextWithoutNotify(string input) { }

	// RVA: 0x15005F8 Offset: 0x15005F8 VA: 0x15005F8
	private void SetText(string value, bool sendCallback = True) { }

	// RVA: 0x1500C1C Offset: 0x1500C1C VA: 0x1500C1C
	public bool get_isFocused() { }

	// RVA: 0x1500C24 Offset: 0x1500C24 VA: 0x1500C24
	public float get_caretBlinkRate() { }

	// RVA: 0x1500C2C Offset: 0x1500C2C VA: 0x1500C2C
	public void set_caretBlinkRate(float value) { }

	// RVA: 0x1500D10 Offset: 0x1500D10 VA: 0x1500D10
	public int get_caretWidth() { }

	// RVA: 0x1500D18 Offset: 0x1500D18 VA: 0x1500D18
	public void set_caretWidth(int value) { }

	// RVA: 0x1500DFC Offset: 0x1500DFC VA: 0x1500DFC
	public RectTransform get_textViewport() { }

	// RVA: 0x14F53FC Offset: 0x14F53FC VA: 0x14F53FC
	public void set_textViewport(RectTransform value) { }

	// RVA: 0x1500E04 Offset: 0x1500E04 VA: 0x1500E04
	public TMP_Text get_textComponent() { }

	// RVA: 0x14F545C Offset: 0x14F545C VA: 0x14F545C
	public void set_textComponent(TMP_Text value) { }

	// RVA: 0x1500E0C Offset: 0x1500E0C VA: 0x1500E0C
	public Graphic get_placeholder() { }

	// RVA: 0x14F54D8 Offset: 0x14F54D8 VA: 0x14F54D8
	public void set_placeholder(Graphic value) { }

	// RVA: 0x1500E14 Offset: 0x1500E14 VA: 0x1500E14
	public Scrollbar get_verticalScrollbar() { }

	// RVA: 0x1500E1C Offset: 0x1500E1C VA: 0x1500E1C
	public void set_verticalScrollbar(Scrollbar value) { }

	// RVA: 0x1500FBC Offset: 0x1500FBC VA: 0x1500FBC
	public float get_scrollSensitivity() { }

	// RVA: 0x1500FC4 Offset: 0x1500FC4 VA: 0x1500FC4
	public void set_scrollSensitivity(float value) { }

	// RVA: 0x1501040 Offset: 0x1501040 VA: 0x1501040
	public Color get_caretColor() { }

	// RVA: 0x1501088 Offset: 0x1501088 VA: 0x1501088
	public void set_caretColor(Color value) { }

	// RVA: 0x15010C0 Offset: 0x15010C0 VA: 0x15010C0
	public bool get_customCaretColor() { }

	// RVA: 0x15010C8 Offset: 0x15010C8 VA: 0x15010C8
	public void set_customCaretColor(bool value) { }

	// RVA: 0x15010EC Offset: 0x15010EC VA: 0x15010EC
	public Color get_selectionColor() { }

	// RVA: 0x1501100 Offset: 0x1501100 VA: 0x1501100
	public void set_selectionColor(Color value) { }

	// RVA: 0x1501138 Offset: 0x1501138 VA: 0x1501138
	public TMP_InputField.SubmitEvent get_onEndEdit() { }

	// RVA: 0x1501140 Offset: 0x1501140 VA: 0x1501140
	public void set_onEndEdit(TMP_InputField.SubmitEvent value) { }

	// RVA: 0x15011A0 Offset: 0x15011A0 VA: 0x15011A0
	public TMP_InputField.SubmitEvent get_onSubmit() { }

	// RVA: 0x15011A8 Offset: 0x15011A8 VA: 0x15011A8
	public void set_onSubmit(TMP_InputField.SubmitEvent value) { }

	// RVA: 0x1501208 Offset: 0x1501208 VA: 0x1501208
	public TMP_InputField.SelectionEvent get_onSelect() { }

	// RVA: 0x1501210 Offset: 0x1501210 VA: 0x1501210
	public void set_onSelect(TMP_InputField.SelectionEvent value) { }

	// RVA: 0x1501270 Offset: 0x1501270 VA: 0x1501270
	public TMP_InputField.SelectionEvent get_onDeselect() { }

	// RVA: 0x1501278 Offset: 0x1501278 VA: 0x1501278
	public void set_onDeselect(TMP_InputField.SelectionEvent value) { }

	// RVA: 0x15012D8 Offset: 0x15012D8 VA: 0x15012D8
	public TMP_InputField.TextSelectionEvent get_onTextSelection() { }

	// RVA: 0x15012E0 Offset: 0x15012E0 VA: 0x15012E0
	public void set_onTextSelection(TMP_InputField.TextSelectionEvent value) { }

	// RVA: 0x1501340 Offset: 0x1501340 VA: 0x1501340
	public TMP_InputField.TextSelectionEvent get_onEndTextSelection() { }

	// RVA: 0x1501348 Offset: 0x1501348 VA: 0x1501348
	public void set_onEndTextSelection(TMP_InputField.TextSelectionEvent value) { }

	// RVA: 0x15013A8 Offset: 0x15013A8 VA: 0x15013A8
	public TMP_InputField.OnChangeEvent get_onValueChanged() { }

	// RVA: 0x15013B0 Offset: 0x15013B0 VA: 0x15013B0
	public void set_onValueChanged(TMP_InputField.OnChangeEvent value) { }

	// RVA: 0x1501410 Offset: 0x1501410 VA: 0x1501410
	public TMP_InputField.TouchScreenKeyboardEvent get_onTouchScreenKeyboardStatusChanged() { }

	// RVA: 0x1501418 Offset: 0x1501418 VA: 0x1501418
	public void set_onTouchScreenKeyboardStatusChanged(TMP_InputField.TouchScreenKeyboardEvent value) { }

	// RVA: 0x1501478 Offset: 0x1501478 VA: 0x1501478
	public TMP_InputField.OnValidateInput get_onValidateInput() { }

	// RVA: 0x1501480 Offset: 0x1501480 VA: 0x1501480
	public void set_onValidateInput(TMP_InputField.OnValidateInput value) { }

	// RVA: 0x15014E0 Offset: 0x15014E0 VA: 0x15014E0
	public int get_characterLimit() { }

	// RVA: 0x15014E8 Offset: 0x15014E8 VA: 0x15014E8
	public void set_characterLimit(int value) { }

	// RVA: 0x15015AC Offset: 0x15015AC VA: 0x15015AC
	public float get_pointSize() { }

	// RVA: 0x15015B4 Offset: 0x15015B4 VA: 0x15015B4
	public void set_pointSize(float value) { }

	// RVA: 0x1501758 Offset: 0x1501758 VA: 0x1501758
	public TMP_FontAsset get_fontAsset() { }

	// RVA: 0x14F5538 Offset: 0x14F5538 VA: 0x14F5538
	public void set_fontAsset(TMP_FontAsset value) { }

	// RVA: 0x150184C Offset: 0x150184C VA: 0x150184C
	public bool get_onFocusSelectAll() { }

	// RVA: 0x1501854 Offset: 0x1501854 VA: 0x1501854
	public void set_onFocusSelectAll(bool value) { }

	// RVA: 0x1501860 Offset: 0x1501860 VA: 0x1501860
	public bool get_resetOnDeActivation() { }

	// RVA: 0x1501868 Offset: 0x1501868 VA: 0x1501868
	public void set_resetOnDeActivation(bool value) { }

	// RVA: 0x1501874 Offset: 0x1501874 VA: 0x1501874
	public bool get_restoreOriginalTextOnEscape() { }

	// RVA: 0x150187C Offset: 0x150187C VA: 0x150187C
	public void set_restoreOriginalTextOnEscape(bool value) { }

	// RVA: 0x1501888 Offset: 0x1501888 VA: 0x1501888
	public bool get_isRichTextEditingAllowed() { }

	// RVA: 0x1501890 Offset: 0x1501890 VA: 0x1501890
	public void set_isRichTextEditingAllowed(bool value) { }

	// RVA: 0x150189C Offset: 0x150189C VA: 0x150189C
	public TMP_InputField.ContentType get_contentType() { }

	// RVA: 0x15018A4 Offset: 0x15018A4 VA: 0x15018A4
	public void set_contentType(TMP_InputField.ContentType value) { }

	// RVA: 0x15019D8 Offset: 0x15019D8 VA: 0x15019D8
	public TMP_InputField.LineType get_lineType() { }

	// RVA: 0x15019E0 Offset: 0x15019E0 VA: 0x15019E0
	public void set_lineType(TMP_InputField.LineType value) { }

	// RVA: 0x1501B14 Offset: 0x1501B14 VA: 0x1501B14
	public int get_lineLimit() { }

	// RVA: 0x1501B1C Offset: 0x1501B1C VA: 0x1501B1C
	public void set_lineLimit(int value) { }

	// RVA: 0x1501B9C Offset: 0x1501B9C VA: 0x1501B9C
	public TMP_InputField.InputType get_inputType() { }

	// RVA: 0x1501BA4 Offset: 0x1501BA4 VA: 0x1501BA4
	public void set_inputType(TMP_InputField.InputType value) { }

	// RVA: 0x1501C48 Offset: 0x1501C48 VA: 0x1501C48
	public TouchScreenKeyboardType get_keyboardType() { }

	// RVA: 0x1501C50 Offset: 0x1501C50 VA: 0x1501C50
	public void set_keyboardType(TouchScreenKeyboardType value) { }

	// RVA: 0x1501CDC Offset: 0x1501CDC VA: 0x1501CDC
	public TMP_InputField.CharacterValidation get_characterValidation() { }

	// RVA: 0x1501CE4 Offset: 0x1501CE4 VA: 0x1501CE4
	public void set_characterValidation(TMP_InputField.CharacterValidation value) { }

	// RVA: 0x1501D70 Offset: 0x1501D70 VA: 0x1501D70
	public TMP_InputValidator get_inputValidator() { }

	// RVA: 0x1501D78 Offset: 0x1501D78 VA: 0x1501D78
	public void set_inputValidator(TMP_InputValidator value) { }

	// RVA: 0x1501E1C Offset: 0x1501E1C VA: 0x1501E1C
	public bool get_readOnly() { }

	// RVA: 0x1501E24 Offset: 0x1501E24 VA: 0x1501E24
	public void set_readOnly(bool value) { }

	// RVA: 0x1501E30 Offset: 0x1501E30 VA: 0x1501E30
	public bool get_richText() { }

	// RVA: 0x1501E38 Offset: 0x1501E38 VA: 0x1501E38
	public void set_richText(bool value) { }

	// RVA: 0x1501EDC Offset: 0x1501EDC VA: 0x1501EDC
	public bool get_multiLine() { }

	// RVA: 0x1501EF0 Offset: 0x1501EF0 VA: 0x1501EF0
	public char get_asteriskChar() { }

	// RVA: 0x1501EF8 Offset: 0x1501EF8 VA: 0x1501EF8
	public void set_asteriskChar(char value) { }

	// RVA: 0x1501F74 Offset: 0x1501F74 VA: 0x1501F74
	public bool get_wasCanceled() { }

	// RVA: 0x1501F7C Offset: 0x1501F7C VA: 0x1501F7C
	protected void ClampStringPos(ref int pos) { }

	// RVA: 0x1501FB4 Offset: 0x1501FB4 VA: 0x1501FB4
	protected void ClampCaretPos(ref int pos) { }

	// RVA: 0x1501FFC Offset: 0x1501FFC VA: 0x1501FFC
	protected int get_caretPositionInternal() { }

	// RVA: 0x150202C Offset: 0x150202C VA: 0x150202C
	protected void set_caretPositionInternal(int value) { }

	// RVA: 0x150203C Offset: 0x150203C VA: 0x150203C
	protected int get_stringPositionInternal() { }

	// RVA: 0x150206C Offset: 0x150206C VA: 0x150206C
	protected void set_stringPositionInternal(int value) { }

	// RVA: 0x15020A4 Offset: 0x15020A4 VA: 0x15020A4
	protected int get_caretSelectPositionInternal() { }

	// RVA: 0x15020D4 Offset: 0x15020D4 VA: 0x15020D4
	protected void set_caretSelectPositionInternal(int value) { }

	// RVA: 0x15020E4 Offset: 0x15020E4 VA: 0x15020E4
	protected int get_stringSelectPositionInternal() { }

	// RVA: 0x1502114 Offset: 0x1502114 VA: 0x1502114
	protected void set_stringSelectPositionInternal(int value) { }

	// RVA: 0x150214C Offset: 0x150214C VA: 0x150214C
	private bool get_hasSelection() { }

	// RVA: 0x1502180 Offset: 0x1502180 VA: 0x1502180
	public int get_caretPosition() { }

	// RVA: 0x1502184 Offset: 0x1502184 VA: 0x1502184
	public void set_caretPosition(int value) { }

	// RVA: 0x1502254 Offset: 0x1502254 VA: 0x1502254
	public int get_selectionAnchorPosition() { }

	// RVA: 0x15021BC Offset: 0x15021BC VA: 0x15021BC
	public void set_selectionAnchorPosition(int value) { }

	// RVA: 0x1502258 Offset: 0x1502258 VA: 0x1502258
	public int get_selectionFocusPosition() { }

	// RVA: 0x1502208 Offset: 0x1502208 VA: 0x1502208
	public void set_selectionFocusPosition(int value) { }

	// RVA: 0x150225C Offset: 0x150225C VA: 0x150225C
	public int get_stringPosition() { }

	// RVA: 0x1502260 Offset: 0x1502260 VA: 0x1502260
	public void set_stringPosition(int value) { }

	// RVA: 0x1502360 Offset: 0x1502360 VA: 0x1502360
	public int get_selectionStringAnchorPosition() { }

	// RVA: 0x1502298 Offset: 0x1502298 VA: 0x1502298
	public void set_selectionStringAnchorPosition(int value) { }

	// RVA: 0x1502364 Offset: 0x1502364 VA: 0x1502364
	public int get_selectionStringFocusPosition() { }

	// RVA: 0x15022FC Offset: 0x15022FC VA: 0x15022FC
	public void set_selectionStringFocusPosition(int value) { }

	// RVA: 0x1502368 Offset: 0x1502368 VA: 0x1502368 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1502FA4 Offset: 0x1502FA4 VA: 0x1502FA4 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1503430 Offset: 0x1503430 VA: 0x1503430
	private void ON_TEXT_CHANGED(Object obj) { }

	[IteratorStateMachineAttribute] // RVA: 0xE240D0 Offset: 0xE240D0 VA: 0xE240D0
	// RVA: 0x15035A4 Offset: 0x15035A4 VA: 0x15035A4
	private IEnumerator CaretBlink() { }

	// RVA: 0x1503614 Offset: 0x1503614 VA: 0x1503614
	private void SetCaretVisible() { }

	// RVA: 0x1500CB0 Offset: 0x1500CB0 VA: 0x1500CB0
	private void SetCaretActive() { }

	// RVA: 0x1503654 Offset: 0x1503654 VA: 0x1503654
	protected void OnFocus() { }

	// RVA: 0x1503664 Offset: 0x1503664 VA: 0x1503664
	protected void SelectAll() { }

	// RVA: 0x15036B8 Offset: 0x15036B8 VA: 0x15036B8
	public void MoveTextEnd(bool shift) { }

	// RVA: 0x150386C Offset: 0x150386C VA: 0x150386C
	public void MoveTextStart(bool shift) { }

	// RVA: 0x1503980 Offset: 0x1503980 VA: 0x1503980
	public void MoveToEndOfLine(bool shift, bool ctrl) { }

	// RVA: 0x1503AFC Offset: 0x1503AFC VA: 0x1503AFC
	public void MoveToStartOfLine(bool shift, bool ctrl) { }

	// RVA: 0x1503C88 Offset: 0x1503C88 VA: 0x1503C88
	private static string get_clipboard() { }

	// RVA: 0x1503C90 Offset: 0x1503C90 VA: 0x1503C90
	private static void set_clipboard(string value) { }

	// RVA: 0x1503C98 Offset: 0x1503C98 VA: 0x1503C98
	private bool InPlaceEditing() { }

	// RVA: 0x1503D5C Offset: 0x1503D5C VA: 0x1503D5C
	private void UpdateStringPositionFromKeyboard() { }

	// RVA: 0x1503E9C Offset: 0x1503E9C VA: 0x1503E9C Slot: 60
	protected virtual void LateUpdate() { }

	// RVA: 0x15050C0 Offset: 0x15050C0 VA: 0x15050C0
	private bool MayDrag(PointerEventData eventData) { }

	// RVA: 0x15051DC Offset: 0x15051DC VA: 0x15051DC Slot: 61
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x1505208 Offset: 0x1505208 VA: 0x1505208 Slot: 62
	public virtual void OnDrag(PointerEventData eventData) { }

	[IteratorStateMachineAttribute] // RVA: 0xE24134 Offset: 0xE24134 VA: 0xE24134
	// RVA: 0x15054E8 Offset: 0x15054E8 VA: 0x15054E8
	private IEnumerator MouseDragOutsideRect(PointerEventData eventData) { }

	// RVA: 0x1505564 Offset: 0x1505564 VA: 0x1505564 Slot: 63
	public virtual void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x150558C Offset: 0x150558C VA: 0x150558C Slot: 32
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x1505D14 Offset: 0x1505D14 VA: 0x1505D14
	protected TMP_InputField.EditState KeyPressed(Event evt) { }

	// RVA: 0x15073F0 Offset: 0x15073F0 VA: 0x15073F0 Slot: 64
	protected virtual bool IsValidChar(char c) { }

	// RVA: 0x1507400 Offset: 0x1507400 VA: 0x1507400
	public void ProcessEvent(Event e) { }

	// RVA: 0x1507404 Offset: 0x1507404 VA: 0x1507404 Slot: 65
	public virtual void OnUpdateSelected(BaseEventData eventData) { }

	// RVA: 0x15075A8 Offset: 0x15075A8 VA: 0x15075A8 Slot: 66
	public virtual void OnScroll(PointerEventData eventData) { }

	// RVA: 0x15066B0 Offset: 0x15066B0 VA: 0x15066B0
	private string GetSelectedString() { }

	// RVA: 0x1507720 Offset: 0x1507720 VA: 0x1507720
	private int FindNextWordBegin() { }

	// RVA: 0x1507008 Offset: 0x1507008 VA: 0x1507008
	private void MoveRight(bool shift, bool ctrl) { }

	// RVA: 0x15077F4 Offset: 0x15077F4 VA: 0x15077F4
	private int FindPrevWordBegin() { }

	// RVA: 0x1506C4C Offset: 0x1506C4C VA: 0x1506C4C
	private void MoveLeft(bool shift, bool ctrl) { }

	// RVA: 0x15078AC Offset: 0x15078AC VA: 0x15078AC
	private int LineUpCharacterPosition(int originalPos, bool goToFirstChar) { }

	// RVA: 0x1507AC0 Offset: 0x1507AC0 VA: 0x1507AC0
	private int LineDownCharacterPosition(int originalPos, bool goToLastChar) { }

	// RVA: 0x1507CD0 Offset: 0x1507CD0 VA: 0x1507CD0
	private int PageUpCharacterPosition(int originalPos, bool goToFirstChar) { }

	// RVA: 0x1507F80 Offset: 0x1507F80 VA: 0x1507F80
	private int PageDownCharacterPosition(int originalPos, bool goToLastChar) { }

	// RVA: 0x15073CC Offset: 0x15073CC VA: 0x15073CC
	private void MoveDown(bool shift) { }

	// RVA: 0x1508230 Offset: 0x1508230 VA: 0x1508230
	private void MoveDown(bool shift, bool goToLastChar) { }

	// RVA: 0x15073C0 Offset: 0x15073C0 VA: 0x15073C0
	private void MoveUp(bool shift) { }

	// RVA: 0x1508428 Offset: 0x1508428 VA: 0x1508428
	private void MoveUp(bool shift, bool goToFirstChar) { }

	// RVA: 0x15073D8 Offset: 0x15073D8 VA: 0x15073D8
	private void MovePageUp(bool shift) { }

	// RVA: 0x150860C Offset: 0x150860C VA: 0x150860C
	private void MovePageUp(bool shift, bool goToFirstChar) { }

	// RVA: 0x15073E4 Offset: 0x15073E4 VA: 0x15073E4
	private void MovePageDown(bool shift) { }

	// RVA: 0x1508978 Offset: 0x1508978 VA: 0x1508978
	private void MovePageDown(bool shift, bool goToLastChar) { }

	// RVA: 0x1506760 Offset: 0x1506760 VA: 0x1506760
	private void Delete() { }

	// RVA: 0x15064B8 Offset: 0x15064B8 VA: 0x15064B8
	private void DeleteKey() { }

	// RVA: 0x150615C Offset: 0x150615C VA: 0x150615C
	private void Backspace() { }

	// RVA: 0x1508CF8 Offset: 0x1508CF8 VA: 0x1508CF8 Slot: 67
	protected virtual void Append(string input) { }

	// RVA: 0x1508DAC Offset: 0x1508DAC VA: 0x1508DAC Slot: 68
	protected virtual void Append(char input) { }

	// RVA: 0x1508EAC Offset: 0x1508EAC VA: 0x1508EAC
	private void Insert(char c) { }

	// RVA: 0x1506C00 Offset: 0x1506C00 VA: 0x1506C00
	private void UpdateTouchKeyboardFromEditChanges() { }

	// RVA: 0x150509C Offset: 0x150509C VA: 0x150509C
	private void SendOnValueChangedAndUpdateLabel() { }

	// RVA: 0x1500BB8 Offset: 0x1500BB8 VA: 0x1500BB8
	private void SendOnValueChanged() { }

	// RVA: 0x1509014 Offset: 0x1509014 VA: 0x1509014
	protected void SendOnEndEdit() { }

	// RVA: 0x1507544 Offset: 0x1507544 VA: 0x1507544
	protected void SendOnSubmit() { }

	// RVA: 0x1509078 Offset: 0x1509078 VA: 0x1509078
	protected void SendOnFocus() { }

	// RVA: 0x15090DC Offset: 0x15090DC VA: 0x15090DC
	protected void SendOnFocusLost() { }

	// RVA: 0x1509140 Offset: 0x1509140 VA: 0x1509140
	protected void SendOnTextSelection() { }

	// RVA: 0x15091DC Offset: 0x15091DC VA: 0x15091DC
	protected void SendOnEndTextSelection() { }

	// RVA: 0x15049B4 Offset: 0x15049B4 VA: 0x15049B4
	protected void SendTouchScreenKeyboardStatusChanged() { }

	// RVA: 0x15008A0 Offset: 0x15008A0 VA: 0x15008A0
	protected void UpdateLabel() { }

	// RVA: 0x1504848 Offset: 0x1504848 VA: 0x1504848
	private void UpdateScrollbar() { }

	// RVA: 0x1509270 Offset: 0x1509270 VA: 0x1509270
	private void OnScrollbarValueChange(float value) { }

	// RVA: 0x1500730 Offset: 0x1500730 VA: 0x1500730
	private void AdjustTextPositionRelativeToViewport(float relativePosition) { }

	// RVA: 0x1503528 Offset: 0x1503528 VA: 0x1503528
	private int GetCaretPositionFromStringIndex(int stringIndex) { }

	// RVA: 0x15092CC Offset: 0x15092CC VA: 0x15092CC
	private int GetMinCaretPositionFromStringIndex(int stringIndex) { }

	// RVA: 0x150934C Offset: 0x150934C VA: 0x150934C
	private int GetMaxCaretPositionFromStringIndex(int stringIndex) { }

	// RVA: 0x1503800 Offset: 0x1503800 VA: 0x1503800
	private int GetStringIndexFromCaretPosition(int caretPosition) { }

	// RVA: 0x15093C8 Offset: 0x15093C8 VA: 0x15093C8
	public void ForceLabelUpdate() { }

	// RVA: 0x1500D94 Offset: 0x1500D94 VA: 0x1500D94
	private void MarkGeometryAsDirty() { }

	// RVA: 0x15093CC Offset: 0x15093CC VA: 0x15093CC Slot: 69
	public virtual void Rebuild(CanvasUpdate update) { }

	// RVA: 0x15094A0 Offset: 0x15094A0 VA: 0x15094A0 Slot: 70
	public virtual void LayoutComplete() { }

	// RVA: 0x15094A4 Offset: 0x15094A4 VA: 0x15094A4 Slot: 71
	public virtual void GraphicUpdateComplete() { }

	// RVA: 0x15093DC Offset: 0x15093DC VA: 0x15093DC
	private void UpdateGeometry() { }

	// RVA: 0x150295C Offset: 0x150295C VA: 0x150295C
	private void AssignPositioningIfNeeded() { }

	// RVA: 0x15094A8 Offset: 0x15094A8 VA: 0x15094A8
	private void OnFillVBO(Mesh vbo) { }

	// RVA: 0x1509794 Offset: 0x1509794 VA: 0x1509794
	private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset) { }

	// RVA: 0x150A52C Offset: 0x150A52C VA: 0x150A52C
	private void CreateCursorVerts() { }

	// RVA: 0x1509C34 Offset: 0x1509C34 VA: 0x1509C34
	private void GenerateHightlight(VertexHelper vbo, Vector2 roundingOffset) { }

	// RVA: 0x150A67C Offset: 0x150A67C VA: 0x150A67C
	private void AdjustRectTransformRelativeToViewport(Vector2 startPosition, float height, bool isCharVisible) { }

	// RVA: 0x1504A30 Offset: 0x1504A30 VA: 0x1504A30
	protected char Validate(string text, int pos, char ch) { }

	// RVA: 0x150AD68 Offset: 0x150AD68 VA: 0x150AD68
	public void ActivateInputField() { }

	// RVA: 0x1504468 Offset: 0x1504468 VA: 0x1504468
	private void ActivateInputFieldInternal() { }

	// RVA: 0x150AE9C Offset: 0x150AE9C VA: 0x150AE9C Slot: 36
	public override void OnSelect(BaseEventData eventData) { }

	// RVA: 0x150AECC Offset: 0x150AECC VA: 0x150AECC Slot: 72
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x150AEEC Offset: 0x150AEEC VA: 0x150AEEC
	public void OnControlClick() { }

	// RVA: 0x150AEF0 Offset: 0x150AEF0 VA: 0x150AEF0
	public void ReleaseSelection() { }

	// RVA: 0x1503298 Offset: 0x1503298 VA: 0x1503298
	public void DeactivateInputField(bool clearSelection = False) { }

	// RVA: 0x150AEF8 Offset: 0x150AEF8 VA: 0x150AEF8 Slot: 37
	public override void OnDeselect(BaseEventData eventData) { }

	// RVA: 0x150AF34 Offset: 0x150AF34 VA: 0x150AF34 Slot: 73
	public virtual void OnSubmit(BaseEventData eventData) { }

	// RVA: 0x1501920 Offset: 0x1501920 VA: 0x1501920
	private void EnforceContentType() { }

	// RVA: 0x15001F4 Offset: 0x15001F4 VA: 0x15001F4
	private void SetTextComponentWrapMode() { }

	// RVA: 0x1501E44 Offset: 0x1501E44 VA: 0x1501E44
	private void SetTextComponentRichTextMode() { }

	// RVA: 0x1501AA4 Offset: 0x1501AA4 VA: 0x1501AA4
	private void SetToCustomIfContentTypeIsNot(TMP_InputField.ContentType[] allowedContentTypes) { }

	// RVA: 0x1501C30 Offset: 0x1501C30 VA: 0x1501C30
	private void SetToCustom() { }

	// RVA: 0x1501E04 Offset: 0x1501E04 VA: 0x1501E04
	private void SetToCustom(TMP_InputField.CharacterValidation characterValidation) { }

	// RVA: 0x150AF98 Offset: 0x150AF98 VA: 0x150AF98 Slot: 26
	protected override void DoStateTransition(Selectable.SelectionState state, bool instant) { }

	// RVA: 0x150AFC4 Offset: 0x150AFC4 VA: 0x150AFC4 Slot: 74
	public virtual void CalculateLayoutInputHorizontal() { }

	// RVA: 0x150AFC8 Offset: 0x150AFC8 VA: 0x150AFC8 Slot: 75
	public virtual void CalculateLayoutInputVertical() { }

	// RVA: 0x150AFCC Offset: 0x150AFCC VA: 0x150AFCC Slot: 76
	public virtual float get_minWidth() { }

	// RVA: 0x150AFD4 Offset: 0x150AFD4 VA: 0x150AFD4 Slot: 77
	public virtual float get_preferredWidth() { }

	// RVA: 0x150B088 Offset: 0x150B088 VA: 0x150B088 Slot: 78
	public virtual float get_flexibleWidth() { }

	// RVA: 0x150B090 Offset: 0x150B090 VA: 0x150B090 Slot: 79
	public virtual float get_minHeight() { }

	// RVA: 0x150B098 Offset: 0x150B098 VA: 0x150B098 Slot: 80
	public virtual float get_preferredHeight() { }

	// RVA: 0x150B138 Offset: 0x150B138 VA: 0x150B138 Slot: 81
	public virtual float get_flexibleHeight() { }

	// RVA: 0x150B140 Offset: 0x150B140 VA: 0x150B140 Slot: 82
	public virtual int get_layoutPriority() { }

	// RVA: 0x150166C Offset: 0x150166C VA: 0x150166C
	public void SetGlobalPointSize(float pointSize) { }

	// RVA: 0x1501760 Offset: 0x1501760 VA: 0x1501760
	public void SetGlobalFontAsset(TMP_FontAsset fontAsset) { }

	// RVA: 0x150B148 Offset: 0x150B148 VA: 0x150B148
	private static void .cctor() { }

	// RVA: 0x150B1C4 Offset: 0x150B1C4 VA: 0x150B1C4 Slot: 46
	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }
}

// Namespace: 
