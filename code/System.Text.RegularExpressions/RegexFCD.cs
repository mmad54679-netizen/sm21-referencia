// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212178-212237

internal sealed class RegexFCD // TypeDefIndex: 2602
{
	// Fields
	private int[] _intStack; // 0x10
	private int _intDepth; // 0x18
	private RegexFC[] _fcStack; // 0x20
	private int _fcDepth; // 0x28
	private bool _skipAllChildren; // 0x2C
	private bool _skipchild; // 0x2D
	private bool _failed; // 0x2E

	// Methods

	// RVA: 0x1FCC02C Offset: 0x1FCC02C VA: 0x1FCC02C
	internal static RegexPrefix FirstChars(RegexTree t) { }

	// RVA: 0x1FCC330 Offset: 0x1FCC330 VA: 0x1FCC330
	internal static RegexPrefix Prefix(RegexTree tree) { }

	// RVA: 0x1FCC668 Offset: 0x1FCC668 VA: 0x1FCC668
	internal static int Anchors(RegexTree tree) { }

	// RVA: 0x1FCC79C Offset: 0x1FCC79C VA: 0x1FCC79C
	private static int AnchorFromType(int type) { }

	// RVA: 0x1FCC148 Offset: 0x1FCC148 VA: 0x1FCC148
	private void .ctor() { }

	// RVA: 0x1FCC808 Offset: 0x1FCC808 VA: 0x1FCC808
	private void PushInt(int I) { }

	// RVA: 0x1FCC8E8 Offset: 0x1FCC8E8 VA: 0x1FCC8E8
	private bool IntIsEmpty() { }

	// RVA: 0x1FCC8F8 Offset: 0x1FCC8F8 VA: 0x1FCC8F8
	private int PopInt() { }

	// RVA: 0x1FCC940 Offset: 0x1FCC940 VA: 0x1FCC940
	private void PushFC(RegexFC fc) { }

	// RVA: 0x1FCCA48 Offset: 0x1FCCA48 VA: 0x1FCCA48
	private bool FCIsEmpty() { }

	// RVA: 0x1FCCA58 Offset: 0x1FCCA58 VA: 0x1FCCA58
	private RegexFC PopFC() { }

	// RVA: 0x1FCCAA0 Offset: 0x1FCCAA0 VA: 0x1FCCAA0
	private RegexFC TopFC() { }

	// RVA: 0x1FCC1C4 Offset: 0x1FCC1C4 VA: 0x1FCC1C4
	private RegexFC RegexFCFromRegexTree(RegexTree tree) { }

	// RVA: 0x1FCCF50 Offset: 0x1FCCF50 VA: 0x1FCCF50
	private void SkipChild() { }

	// RVA: 0x1FCCAE4 Offset: 0x1FCCAE4 VA: 0x1FCCAE4
	private void CalculateFC(int NodeType, RegexNode node, int CurIndex) { }
}

// Namespace: System.Text.RegularExpressions
