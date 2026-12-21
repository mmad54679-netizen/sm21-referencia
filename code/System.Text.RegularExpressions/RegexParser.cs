// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212840-213098

internal sealed class RegexParser // TypeDefIndex: 2616
{
	// Fields
	internal RegexNode _stack; // 0x10
	internal RegexNode _group; // 0x18
	internal RegexNode _alternation; // 0x20
	internal RegexNode _concatenation; // 0x28
	internal RegexNode _unit; // 0x30
	internal string _pattern; // 0x38
	internal int _currentPos; // 0x40
	internal CultureInfo _culture; // 0x48
	internal int _autocap; // 0x50
	internal int _capcount; // 0x54
	internal int _captop; // 0x58
	internal int _capsize; // 0x5C
	internal Hashtable _caps; // 0x60
	internal Hashtable _capnames; // 0x68
	internal int[] _capnumlist; // 0x70
	internal List<string> _capnamelist; // 0x78
	internal RegexOptions _options; // 0x80
	internal List<RegexOptions> _optionsStack; // 0x88
	internal bool _ignoreNextParen; // 0x90
	internal static readonly byte[] _category; // 0x0

	// Methods

	// RVA: 0x1FC2904 Offset: 0x1FC2904 VA: 0x1FC2904
	internal static RegexTree Parse(string re, RegexOptions op) { }

	// RVA: 0x1FC428C Offset: 0x1FC428C VA: 0x1FC428C
	internal static RegexReplacement ParseReplacement(string rep, Hashtable caps, int capsize, Hashtable capnames, RegexOptions op) { }

	// RVA: 0x1FC3454 Offset: 0x1FC3454 VA: 0x1FC3454
	internal static string Unescape(string input) { }

	// RVA: 0x1FD03A8 Offset: 0x1FD03A8 VA: 0x1FD03A8
	private void .ctor(CultureInfo culture) { }

	// RVA: 0x1FD044C Offset: 0x1FD044C VA: 0x1FD044C
	internal void SetPattern(string Re) { }

	// RVA: 0x1FD0808 Offset: 0x1FD0808 VA: 0x1FD0808
	internal void Reset(RegexOptions topopts) { }

	// RVA: 0x1FD0898 Offset: 0x1FD0898 VA: 0x1FD0898
	internal RegexNode ScanRegex() { }

	// RVA: 0x1FD1048 Offset: 0x1FD1048 VA: 0x1FD1048
	internal RegexNode ScanReplacement() { }

	// RVA: 0x1FD1E3C Offset: 0x1FD1E3C VA: 0x1FD1E3C
	internal RegexCharClass ScanCharClass(bool caseInsensitive) { }

	// RVA: 0x1FD3AC0 Offset: 0x1FD3AC0 VA: 0x1FD3AC0
	internal RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly) { }

	// RVA: 0x1FD1F24 Offset: 0x1FD1F24 VA: 0x1FD1F24
	internal RegexNode ScanGroupOpen() { }

	// RVA: 0x1FD13DC Offset: 0x1FD13DC VA: 0x1FD13DC
	internal void ScanBlank() { }

	// RVA: 0x1FD2ED8 Offset: 0x1FD2ED8 VA: 0x1FD2ED8
	internal RegexNode ScanBackslash() { }

	// RVA: 0x1FD4738 Offset: 0x1FD4738 VA: 0x1FD4738
	internal RegexNode ScanBasicBackslash() { }

	// RVA: 0x1FD36C0 Offset: 0x1FD36C0 VA: 0x1FD36C0
	internal RegexNode ScanDollar() { }

	// RVA: 0x1FD4278 Offset: 0x1FD4278 VA: 0x1FD4278
	internal string ScanCapname() { }

	// RVA: 0x1FD4D64 Offset: 0x1FD4D64 VA: 0x1FD4D64
	internal char ScanOctal() { }

	// RVA: 0x1FD3588 Offset: 0x1FD3588 VA: 0x1FD3588
	internal int ScanDecimal() { }

	// RVA: 0x1FD4E24 Offset: 0x1FD4E24 VA: 0x1FD4E24
	internal char ScanHex(int c) { }

	// RVA: 0x1FD4F70 Offset: 0x1FD4F70 VA: 0x1FD4F70
	internal static int HexDigit(char ch) { }

	// RVA: 0x1FD4FA8 Offset: 0x1FD4FA8 VA: 0x1FD4FA8
	internal char ScanControl() { }

	// RVA: 0x1FD5070 Offset: 0x1FD5070 VA: 0x1FD5070
	internal bool IsOnlyTopOption(RegexOptions option) { }

	// RVA: 0x1FD44E0 Offset: 0x1FD44E0 VA: 0x1FD44E0
	internal void ScanOptions() { }

	// RVA: 0x1FD117C Offset: 0x1FD117C VA: 0x1FD117C
	internal char ScanCharEscape() { }

	// RVA: 0x1FD4100 Offset: 0x1FD4100 VA: 0x1FD4100
	internal string ParseProperty() { }

	// RVA: 0x1FD46A4 Offset: 0x1FD46A4 VA: 0x1FD46A4
	internal int TypeFromCode(char ch) { }

	// RVA: 0x1FD5098 Offset: 0x1FD5098 VA: 0x1FD5098
	internal static RegexOptions OptionFromCode(char ch) { }

	// RVA: 0x1FD04B8 Offset: 0x1FD04B8 VA: 0x1FD04B8
	internal void CountCaptures() { }

	// RVA: 0x1FD50F8 Offset: 0x1FD50F8 VA: 0x1FD50F8
	internal void NoteCaptureSlot(int i, int pos) { }

	// RVA: 0x1FD5260 Offset: 0x1FD5260 VA: 0x1FD5260
	internal void NoteCaptureName(string name, int pos) { }

	// RVA: 0x1FD103C Offset: 0x1FD103C VA: 0x1FD103C
	internal void NoteCaptures(Hashtable caps, int capsize, Hashtable capnames) { }

	// RVA: 0x1FD5384 Offset: 0x1FD5384 VA: 0x1FD5384
	internal void AssignNameSlots() { }

	// RVA: 0x1FD4444 Offset: 0x1FD4444 VA: 0x1FD4444
	internal int CaptureSlotFromName(string capname) { }

	// RVA: 0x1FD4384 Offset: 0x1FD4384 VA: 0x1FD4384
	internal bool IsCaptureSlot(int i) { }

	// RVA: 0x1FD4428 Offset: 0x1FD4428 VA: 0x1FD4428
	internal bool IsCaptureName(string capname) { }

	// RVA: 0x1FD4378 Offset: 0x1FD4378 VA: 0x1FD4378
	internal bool UseOptionN() { }

	// RVA: 0x1FD1E30 Offset: 0x1FD1E30 VA: 0x1FD1E30
	internal bool UseOptionI() { }

	// RVA: 0x1FD33C8 Offset: 0x1FD33C8 VA: 0x1FD33C8
	internal bool UseOptionM() { }

	// RVA: 0x1FD344C Offset: 0x1FD344C VA: 0x1FD344C
	internal bool UseOptionS() { }

	// RVA: 0x1FD16D8 Offset: 0x1FD16D8 VA: 0x1FD16D8
	internal bool UseOptionX() { }

	// RVA: 0x1FD40F4 Offset: 0x1FD40F4 VA: 0x1FD40F4
	internal bool UseOptionE() { }

	// RVA: 0x1FD19B4 Offset: 0x1FD19B4 VA: 0x1FD19B4
	internal static bool IsSpecial(char ch) { }

	// RVA: 0x1FD173C Offset: 0x1FD173C VA: 0x1FD173C
	internal static bool IsStopperX(char ch) { }

	// RVA: 0x1FD1A68 Offset: 0x1FD1A68 VA: 0x1FD1A68
	internal static bool IsQuantifier(char ch) { }

	// RVA: 0x1FD17F0 Offset: 0x1FD17F0 VA: 0x1FD17F0
	internal bool IsTrueQuantifier() { }

	// RVA: 0x1FD45F0 Offset: 0x1FD45F0 VA: 0x1FD45F0
	internal static bool IsSpace(char ch) { }

	// RVA: 0x1FD1B1C Offset: 0x1FD1B1C VA: 0x1FD1B1C
	internal void AddConcatenate(int pos, int cch, bool isReplacement) { }

	// RVA: 0x1FD2980 Offset: 0x1FD2980 VA: 0x1FD2980
	internal void PushGroup() { }

	// RVA: 0x1FD2D44 Offset: 0x1FD2D44 VA: 0x1FD2D44
	internal void PopGroup() { }

	// RVA: 0x1FD2AA4 Offset: 0x1FD2AA4 VA: 0x1FD2AA4
	internal bool EmptyStack() { }

	// RVA: 0x1FD1334 Offset: 0x1FD1334 VA: 0x1FD1334
	internal void StartGroup(RegexNode openGroup) { }

	// RVA: 0x1FD29CC Offset: 0x1FD29CC VA: 0x1FD29CC
	internal void AddAlternate() { }

	// RVA: 0x1FD3528 Offset: 0x1FD3528 VA: 0x1FD3528
	internal void AddConcatenate() { }

	// RVA: 0x1FD3678 Offset: 0x1FD3678 VA: 0x1FD3678
	internal void AddConcatenate(bool lazy, int min, int max) { }

	// RVA: 0x1FD5938 Offset: 0x1FD5938 VA: 0x1FD5938
	internal RegexNode Unit() { }

	// RVA: 0x1FD1D70 Offset: 0x1FD1D70 VA: 0x1FD1D70
	internal void AddUnitOne(char ch) { }

	// RVA: 0x1FD3458 Offset: 0x1FD3458 VA: 0x1FD3458
	internal void AddUnitNotone(char ch) { }

	// RVA: 0x1FD1E48 Offset: 0x1FD1E48 VA: 0x1FD1E48
	internal void AddUnitSet(string cc) { }

	// RVA: 0x1FD5940 Offset: 0x1FD5940 VA: 0x1FD5940
	internal void AddUnitNode(RegexNode node) { }

	// RVA: 0x1FD33D4 Offset: 0x1FD33D4 VA: 0x1FD33D4
	internal void AddUnitType(int type) { }

	// RVA: 0x1FD2BCC Offset: 0x1FD2BCC VA: 0x1FD2BCC
	internal void AddGroup() { }

	// RVA: 0x1FD1EC8 Offset: 0x1FD1EC8 VA: 0x1FD1EC8
	internal void PushOptions() { }

	// RVA: 0x1FD2E40 Offset: 0x1FD2E40 VA: 0x1FD2E40
	internal void PopOptions() { }

	// RVA: 0x1FD5208 Offset: 0x1FD5208 VA: 0x1FD5208
	internal bool EmptyOptionsStack() { }

	// RVA: 0x1FD2920 Offset: 0x1FD2920 VA: 0x1FD2920
	internal void PopKeepOptions() { }

	// RVA: 0x1FD2AB4 Offset: 0x1FD2AB4 VA: 0x1FD2AB4
	internal ArgumentException MakeException(string message) { }

	// RVA: 0x1FD5948 Offset: 0x1FD5948 VA: 0x1FD5948
	internal int Textpos() { }

	// RVA: 0x1FD5950 Offset: 0x1FD5950 VA: 0x1FD5950
	internal void Textto(int pos) { }

	// RVA: 0x1FD355C Offset: 0x1FD355C VA: 0x1FD355C
	internal char MoveRightGetChar() { }

	// RVA: 0x1FD16E4 Offset: 0x1FD16E4 VA: 0x1FD16E4
	internal void MoveRight() { }

	// RVA: 0x1FD4368 Offset: 0x1FD4368 VA: 0x1FD4368
	internal void MoveRight(int i) { }

	// RVA: 0x1FD3518 Offset: 0x1FD3518 VA: 0x1FD3518
	internal void MoveLeft() { }

	// RVA: 0x1FD1D54 Offset: 0x1FD1D54 VA: 0x1FD1D54
	internal char CharAt(int i) { }

	// RVA: 0x1FD1718 Offset: 0x1FD1718 VA: 0x1FD1718
	internal char RightChar() { }

	// RVA: 0x1FD4340 Offset: 0x1FD4340 VA: 0x1FD4340
	internal char RightChar(int i) { }

	// RVA: 0x1FD16F4 Offset: 0x1FD16F4 VA: 0x1FD16F4
	internal int CharsRight() { }

	// RVA: 0x1FD5958 Offset: 0x1FD5958 VA: 0x1FD5958
	private static void .cctor() { }
}

// Namespace: System.Text.RegularExpressions
