// namespace: UnityEngine
// kind: class
// source: dump.cs lines 289417-289746

public class TextEditor // TypeDefIndex: 4514
{
	// Fields
	public TouchScreenKeyboard keyboardOnScreen; // 0x10
	public int controlID; // 0x18
	public GUIStyle style; // 0x20
	public bool multiline; // 0x28
	public bool hasHorizontalCursorPos; // 0x29
	public bool isPasswordField; // 0x2A
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB424 Offset: 0xDCB424 VA: 0xDCB424
	internal bool m_HasFocus; // 0x2B
	public Vector2 scrollOffset; // 0x2C
	private GUIContent m_Content; // 0x38
	private Rect m_Position; // 0x40
	private int m_CursorIndex; // 0x50
	private int m_SelectIndex; // 0x54
	private bool m_RevealCursor; // 0x58
	public Vector2 graphicalCursorPos; // 0x5C
	public Vector2 graphicalSelectCursorPos; // 0x64
	private bool m_MouseDragSelectsWholeWords; // 0x6C
	private int m_DblClickInitPos; // 0x70
	private TextEditor.DblClickSnapping m_DblClickSnap; // 0x74
	private bool m_bJustSelected; // 0x75
	private int m_iAltCursorPos; // 0x78
	private string oldText; // 0x80
	private int oldPos; // 0x88
	private int oldSelectPos; // 0x8C
	private static Dictionary<Event, TextEditor.TextEditOp> s_Keyactions; // 0x0

	// Properties
	public string text { get; set; }
	public Rect position { get; set; }
	internal virtual Rect localPosition { get; }
	public int cursorIndex { get; set; }
	public int selectIndex { get; set; }
	public bool hasSelection { get; }

	// Methods

	// RVA: 0x2B93AA8 Offset: 0x2B93AA8 VA: 0x2B93AA8
	public string get_text() { }

	// RVA: 0x2B93AC4 Offset: 0x2B93AC4 VA: 0x2B93AC4
	public void set_text(string value) { }

	// RVA: 0x2B93B98 Offset: 0x2B93B98 VA: 0x2B93B98
	public Rect get_position() { }

	// RVA: 0x2B93BA4 Offset: 0x2B93BA4 VA: 0x2B93BA4
	public void set_position(Rect value) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC51C Offset: 0xDCC51C VA: 0xDCC51C
	// RVA: 0x2B94064 Offset: 0x2B94064 VA: 0x2B94064 Slot: 4
	internal virtual Rect get_localPosition() { }

	// RVA: 0x2B94070 Offset: 0x2B94070 VA: 0x2B94070
	public int get_cursorIndex() { }

	// RVA: 0x2B94078 Offset: 0x2B94078 VA: 0x2B94078
	public void set_cursorIndex(int value) { }

	// RVA: 0x2B940E0 Offset: 0x2B940E0 VA: 0x2B940E0
	public int get_selectIndex() { }

	// RVA: 0x2B940E8 Offset: 0x2B940E8 VA: 0x2B940E8
	public void set_selectIndex(int value) { }

	// RVA: 0x2B94148 Offset: 0x2B94148 VA: 0x2B94148
	private void ClearCursorPos() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC594 Offset: 0xDCC594 VA: 0xDCC594
	// RVA: 0x2B94158 Offset: 0x2B94158 VA: 0x2B94158
	public void .ctor() { }

	// RVA: 0x2B94244 Offset: 0x2B94244 VA: 0x2B94244
	public void OnFocus() { }

	// RVA: 0x2B942E8 Offset: 0x2B942E8 VA: 0x2B942E8
	public void OnLostFocus() { }

	// RVA: 0x2B94358 Offset: 0x2B94358 VA: 0x2B94358
	private void GrabGraphicalCursorPos() { }

	// RVA: 0x2B943E0 Offset: 0x2B943E0 VA: 0x2B943E0
	public bool HandleKeyEvent(Event e) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC5A4 Offset: 0xDCC5A4 VA: 0xDCC5A4
	// RVA: 0x2B943E8 Offset: 0x2B943E8 VA: 0x2B943E8
	internal bool HandleKeyEvent(Event e, bool textIsReadOnly) { }

	// RVA: 0x2B94F28 Offset: 0x2B94F28 VA: 0x2B94F28
	public bool DeleteLineBack() { }

	// RVA: 0x2B951C0 Offset: 0x2B951C0 VA: 0x2B951C0
	public bool DeleteWordBack() { }

	// RVA: 0x2B95350 Offset: 0x2B95350 VA: 0x2B95350
	public bool DeleteWordForward() { }

	// RVA: 0x2B955D8 Offset: 0x2B955D8 VA: 0x2B955D8
	public bool Delete() { }

	// RVA: 0x2B95794 Offset: 0x2B95794 VA: 0x2B95794
	public bool Backspace() { }

	// RVA: 0x2B94294 Offset: 0x2B94294 VA: 0x2B94294
	public void SelectAll() { }

	// RVA: 0x2B95928 Offset: 0x2B95928 VA: 0x2B95928
	public void SelectNone() { }

	// RVA: 0x2B9500C Offset: 0x2B9500C VA: 0x2B9500C
	public bool get_hasSelection() { }

	// RVA: 0x2B9501C Offset: 0x2B9501C VA: 0x2B9501C
	public bool DeleteSelection() { }

	// RVA: 0x2B95958 Offset: 0x2B95958 VA: 0x2B95958
	public void ReplaceSelection(string replace) { }

	// RVA: 0x2B959F4 Offset: 0x2B959F4 VA: 0x2B959F4
	public void Insert(char c) { }

	// RVA: 0x2B95A2C Offset: 0x2B95A2C VA: 0x2B95A2C
	public void MoveRight() { }

	// RVA: 0x2B95AB4 Offset: 0x2B95AB4 VA: 0x2B95AB4
	public void MoveLeft() { }

	// RVA: 0x2B95B18 Offset: 0x2B95B18 VA: 0x2B95B18
	public void MoveUp() { }

	// RVA: 0x2B95BCC Offset: 0x2B95BCC VA: 0x2B95BCC
	public void MoveDown() { }

	// RVA: 0x2B95CB4 Offset: 0x2B95CB4 VA: 0x2B95CB4
	public void MoveLineStart() { }

	// RVA: 0x2B95D50 Offset: 0x2B95D50 VA: 0x2B95D50
	public void MoveLineEnd() { }

	// RVA: 0x2B95E04 Offset: 0x2B95E04 VA: 0x2B95E04
	public void MoveGraphicalLineStart() { }

	// RVA: 0x2B95F34 Offset: 0x2B95F34 VA: 0x2B95F34
	public void MoveGraphicalLineEnd() { }

	// RVA: 0x2B96038 Offset: 0x2B96038 VA: 0x2B96038
	public void MoveTextStart() { }

	// RVA: 0x2B96064 Offset: 0x2B96064 VA: 0x2B96064
	public void MoveTextEnd() { }

	// RVA: 0x2B960B0 Offset: 0x2B960B0 VA: 0x2B960B0
	private int IndexOfEndOfLine(int startIndex) { }

	// RVA: 0x2B96118 Offset: 0x2B96118 VA: 0x2B96118
	public void MoveParagraphForward() { }

	// RVA: 0x2B961A4 Offset: 0x2B961A4 VA: 0x2B961A4
	public void MoveParagraphBackward() { }

	// RVA: 0x2B9623C Offset: 0x2B9623C VA: 0x2B9623C
	public void MoveCursorToPosition(Vector2 cursorPosition) { }

	// RVA: 0x2B96290 Offset: 0x2B96290 VA: 0x2B96290
	protected internal void MoveCursorToPosition_Internal(Vector2 cursorPosition, bool shift) { }

	// RVA: 0x2B963C0 Offset: 0x2B963C0 VA: 0x2B963C0
	public void SelectToPosition(Vector2 cursorPosition) { }

	// RVA: 0x2B968F8 Offset: 0x2B968F8 VA: 0x2B968F8
	public void SelectLeft() { }

	// RVA: 0x2B96954 Offset: 0x2B96954 VA: 0x2B96954
	public void SelectRight() { }

	// RVA: 0x2B969B0 Offset: 0x2B969B0 VA: 0x2B969B0
	public void SelectUp() { }

	// RVA: 0x2B96A18 Offset: 0x2B96A18 VA: 0x2B96A18
	public void SelectDown() { }

	// RVA: 0x2B96A9C Offset: 0x2B96A9C VA: 0x2B96A9C
	public void SelectTextEnd() { }

	// RVA: 0x2B96AD8 Offset: 0x2B96AD8 VA: 0x2B96AD8
	public void SelectTextStart() { }

	// RVA: 0x2B96AE0 Offset: 0x2B96AE0 VA: 0x2B96AE0
	public void MouseDragSelectsWholeWords(bool on) { }

	// RVA: 0x2B96AF4 Offset: 0x2B96AF4 VA: 0x2B96AF4
	public void DblClickSnap(TextEditor.DblClickSnapping snapping) { }

	// RVA: 0x2B95E50 Offset: 0x2B95E50 VA: 0x2B95E50
	private int GetGraphicalLineStart(int p) { }

	// RVA: 0x2B95F80 Offset: 0x2B95F80 VA: 0x2B95F80
	private int GetGraphicalLineEnd(int p) { }

	// RVA: 0x2B96AFC Offset: 0x2B96AFC VA: 0x2B96AFC
	private int FindNextSeperator(int startPos) { }

	// RVA: 0x2B96CC0 Offset: 0x2B96CC0 VA: 0x2B96CC0
	private int FindPrevSeperator(int startPos) { }

	// RVA: 0x2B96D60 Offset: 0x2B96D60 VA: 0x2B96D60
	public void MoveWordRight() { }

	// RVA: 0x2B96DC8 Offset: 0x2B96DC8 VA: 0x2B96DC8
	public void MoveToStartOfNextWord() { }

	// RVA: 0x2B96E2C Offset: 0x2B96E2C VA: 0x2B96E2C
	public void MoveToEndOfPreviousWord() { }

	// RVA: 0x2B96E90 Offset: 0x2B96E90 VA: 0x2B96E90
	public void SelectToStartOfNextWord() { }

	// RVA: 0x2B96EC8 Offset: 0x2B96EC8 VA: 0x2B96EC8
	public void SelectToEndOfPreviousWord() { }

	// RVA: 0x2B96BA4 Offset: 0x2B96BA4 VA: 0x2B96BA4
	private TextEditor.CharacterType ClassifyChar(int index) { }

	// RVA: 0x2B95408 Offset: 0x2B95408 VA: 0x2B95408
	public int FindStartOfNextWord(int p) { }

	// RVA: 0x2B95278 Offset: 0x2B95278 VA: 0x2B95278
	private int FindEndOfPreviousWord(int p) { }

	// RVA: 0x2B96F00 Offset: 0x2B96F00 VA: 0x2B96F00
	public void MoveWordLeft() { }

	// RVA: 0x2B96F54 Offset: 0x2B96F54 VA: 0x2B96F54
	public void SelectWordRight() { }

	// RVA: 0x2B96FCC Offset: 0x2B96FCC VA: 0x2B96FCC
	public void SelectWordLeft() { }

	// RVA: 0x2B97044 Offset: 0x2B97044 VA: 0x2B97044
	public void ExpandSelectGraphicalLineStart() { }

	// RVA: 0x2B970AC Offset: 0x2B970AC VA: 0x2B970AC
	public void ExpandSelectGraphicalLineEnd() { }

	// RVA: 0x2B97114 Offset: 0x2B97114 VA: 0x2B97114
	public void SelectGraphicalLineStart() { }

	// RVA: 0x2B9714C Offset: 0x2B9714C VA: 0x2B9714C
	public void SelectGraphicalLineEnd() { }

	// RVA: 0x2B97184 Offset: 0x2B97184 VA: 0x2B97184
	public void SelectParagraphForward() { }

	// RVA: 0x2B97220 Offset: 0x2B97220 VA: 0x2B97220
	public void SelectParagraphBackward() { }

	// RVA: 0x2B972E4 Offset: 0x2B972E4 VA: 0x2B972E4
	public void SelectCurrentWord() { }

	// RVA: 0x2B967A0 Offset: 0x2B967A0 VA: 0x2B967A0
	private int FindEndOfClassification(int p, TextEditor.Direction dir) { }

	// RVA: 0x2B97384 Offset: 0x2B97384 VA: 0x2B97384
	public void SelectCurrentParagraph() { }

	// RVA: 0x2B9742C Offset: 0x2B9742C VA: 0x2B9742C
	public void UpdateScrollOffsetIfNeeded(Event evt) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC5B4 Offset: 0xDCC5B4 VA: 0xDCC5B4
	// RVA: 0x2B93C8C Offset: 0x2B93C8C VA: 0x2B93C8C
	internal void UpdateScrollOffset() { }

	// RVA: 0x2B9748C Offset: 0x2B9748C VA: 0x2B9748C
	public void DrawCursor(string newText) { }

	// RVA: 0x2B94B68 Offset: 0x2B94B68 VA: 0x2B94B68
	private bool PerformOperation(TextEditor.TextEditOp operation, bool textIsReadOnly) { }

	// RVA: 0x2B979C0 Offset: 0x2B979C0 VA: 0x2B979C0
	public void SaveBackup() { }

	// RVA: 0x2B9788C Offset: 0x2B9788C VA: 0x2B9788C
	public bool Cut() { }

	// RVA: 0x2B978C0 Offset: 0x2B978C0 VA: 0x2B978C0
	public void Copy() { }

	// RVA: 0x2B979F8 Offset: 0x2B979F8 VA: 0x2B979F8
	private static string ReplaceNewlinesWithSpaces(string value) { }

	// RVA: 0x2B97930 Offset: 0x2B97930 VA: 0x2B97930
	public bool Paste() { }

	// RVA: 0x2B97A88 Offset: 0x2B97A88 VA: 0x2B97A88
	private static void MapKey(string key, TextEditor.TextEditOp action) { }

	// RVA: 0x2B94508 Offset: 0x2B94508 VA: 0x2B94508
	private void InitKeyActions() { }

	// RVA: 0x2B95AA8 Offset: 0x2B95AA8 VA: 0x2B95AA8
	public void DetectFocusChange() { }

	// RVA: 0x2B97B14 Offset: 0x2B97B14 VA: 0x2B97B14 Slot: 5
	internal virtual void OnDetectFocusChange() { }

	// RVA: 0x2B97B80 Offset: 0x2B97B80 VA: 0x2B97B80 Slot: 6
	internal virtual void OnCursorIndexChange() { }

	// RVA: 0x2B97B84 Offset: 0x2B97B84 VA: 0x2B97B84 Slot: 7
	internal virtual void OnSelectIndexChange() { }

	// RVA: 0x2B97B88 Offset: 0x2B97B88 VA: 0x2B97B88
	private void ClampTextIndex(ref int index) { }

	// RVA: 0x2B93B54 Offset: 0x2B93B54 VA: 0x2B93B54
	private void EnsureValidCodePointIndex(ref int index) { }

	// RVA: 0x2B97C30 Offset: 0x2B97C30 VA: 0x2B97C30
	private bool IsValidCodePointIndex(int index) { }

	// RVA: 0x2B95854 Offset: 0x2B95854 VA: 0x2B95854
	private int PreviousCodePointIndex(int index) { }

	// RVA: 0x2B95698 Offset: 0x2B95698 VA: 0x2B95698
	private int NextCodePointIndex(int index) { }
}

// Namespace: 
