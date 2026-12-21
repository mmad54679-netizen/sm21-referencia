// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212406-212548

internal sealed class RegexInterpreter : RegexRunner // TypeDefIndex: 2608
{
	// Fields
	internal int runoperator; // 0x80
	internal int[] runcodes; // 0x88
	internal int runcodepos; // 0x90
	internal string[] runstrings; // 0x98
	internal RegexCode runcode; // 0xA0
	internal RegexPrefix runfcPrefix; // 0xA8
	internal RegexBoyerMoore runbmPrefix; // 0xB0
	internal int runanchors; // 0xB8
	internal bool runrtl; // 0xBC
	internal bool runci; // 0xBD
	internal CultureInfo runculture; // 0xC0

	// Methods

	// RVA: 0x1FC4694 Offset: 0x1FC4694 VA: 0x1FC4694
	internal void .ctor(RegexCode code, CultureInfo culture) { }

	// RVA: 0x1FCCF5C Offset: 0x1FCCF5C VA: 0x1FCCF5C Slot: 6
	protected override void InitTrackCount() { }

	// RVA: 0x1FCCF7C Offset: 0x1FCCF7C VA: 0x1FCCF7C
	private void Advance() { }

	// RVA: 0x1FCCF84 Offset: 0x1FCCF84 VA: 0x1FCCF84
	private void Advance(int i) { }

	// RVA: 0x1FCD00C Offset: 0x1FCD00C VA: 0x1FCD00C
	private void Goto(int newpos) { }

	// RVA: 0x1FCD090 Offset: 0x1FCD090 VA: 0x1FCD090
	private void Textto(int newpos) { }

	// RVA: 0x1FCD098 Offset: 0x1FCD098 VA: 0x1FCD098
	private void Trackto(int newpos) { }

	// RVA: 0x1FCD0BC Offset: 0x1FCD0BC VA: 0x1FCD0BC
	private int Textstart() { }

	// RVA: 0x1FCD0C4 Offset: 0x1FCD0C4 VA: 0x1FCD0C4
	private int Textpos() { }

	// RVA: 0x1FCD0CC Offset: 0x1FCD0CC VA: 0x1FCD0CC
	private int Trackpos() { }

	// RVA: 0x1FCD0F0 Offset: 0x1FCD0F0 VA: 0x1FCD0F0
	private void TrackPush() { }

	// RVA: 0x1FCD13C Offset: 0x1FCD13C VA: 0x1FCD13C
	private void TrackPush(int I1) { }

	// RVA: 0x1FCD1B0 Offset: 0x1FCD1B0 VA: 0x1FCD1B0
	private void TrackPush(int I1, int I2) { }

	// RVA: 0x1FCD24C Offset: 0x1FCD24C VA: 0x1FCD24C
	private void TrackPush(int I1, int I2, int I3) { }

	// RVA: 0x1FCD310 Offset: 0x1FCD310 VA: 0x1FCD310
	private void TrackPush2(int I1) { }

	// RVA: 0x1FCD388 Offset: 0x1FCD388 VA: 0x1FCD388
	private void TrackPush2(int I1, int I2) { }

	// RVA: 0x1FCD428 Offset: 0x1FCD428 VA: 0x1FCD428
	private void Backtrack() { }

	// RVA: 0x1FCCFEC Offset: 0x1FCCFEC VA: 0x1FCCFEC
	private void SetOperator(int op) { }

	// RVA: 0x1FCD520 Offset: 0x1FCD520 VA: 0x1FCD520
	private void TrackPop() { }

	// RVA: 0x1FCD530 Offset: 0x1FCD530 VA: 0x1FCD530
	private void TrackPop(int framesize) { }

	// RVA: 0x1FCD540 Offset: 0x1FCD540 VA: 0x1FCD540
	private int TrackPeek() { }

	// RVA: 0x1FCD584 Offset: 0x1FCD584 VA: 0x1FCD584
	private int TrackPeek(int i) { }

	// RVA: 0x1FCD5CC Offset: 0x1FCD5CC VA: 0x1FCD5CC
	private void StackPush(int I1) { }

	// RVA: 0x1FCD614 Offset: 0x1FCD614 VA: 0x1FCD614
	private void StackPush(int I1, int I2) { }

	// RVA: 0x1FCD684 Offset: 0x1FCD684 VA: 0x1FCD684
	private void StackPop() { }

	// RVA: 0x1FCD694 Offset: 0x1FCD694 VA: 0x1FCD694
	private void StackPop(int framesize) { }

	// RVA: 0x1FCD6A4 Offset: 0x1FCD6A4 VA: 0x1FCD6A4
	private int StackPeek() { }

	// RVA: 0x1FCD6E8 Offset: 0x1FCD6E8 VA: 0x1FCD6E8
	private int StackPeek(int i) { }

	// RVA: 0x1FCD730 Offset: 0x1FCD730 VA: 0x1FCD730
	private int Operator() { }

	// RVA: 0x1FCD738 Offset: 0x1FCD738 VA: 0x1FCD738
	private int Operand(int i) { }

	// RVA: 0x1FCD780 Offset: 0x1FCD780 VA: 0x1FCD780
	private int Leftchars() { }

	// RVA: 0x1FCD790 Offset: 0x1FCD790 VA: 0x1FCD790
	private int Rightchars() { }

	// RVA: 0x1FCD7A0 Offset: 0x1FCD7A0 VA: 0x1FCD7A0
	private int Bump() { }

	// RVA: 0x1FCD7B4 Offset: 0x1FCD7B4 VA: 0x1FCD7B4
	private int Forwardchars() { }

	// RVA: 0x1FCD7E0 Offset: 0x1FCD7E0 VA: 0x1FCD7E0
	private char Forwardcharnext() { }

	// RVA: 0x1FCD8A0 Offset: 0x1FCD8A0 VA: 0x1FCD8A0
	private bool Stringmatch(string str) { }

	// RVA: 0x1FCDA44 Offset: 0x1FCDA44 VA: 0x1FCDA44
	private bool Refmatch(int index, int len) { }

	// RVA: 0x1FCDBF4 Offset: 0x1FCDBF4 VA: 0x1FCDBF4
	private void Backwardnext() { }

	// RVA: 0x1FCDC24 Offset: 0x1FCDC24 VA: 0x1FCDC24
	private char CharAt(int j) { }

	// RVA: 0x1FCDC40 Offset: 0x1FCDC40 VA: 0x1FCDC40 Slot: 5
	protected override bool FindFirstChar() { }

	// RVA: 0x1FCDFB0 Offset: 0x1FCDFB0 VA: 0x1FCDFB0 Slot: 4
	protected override void Go() { }
}

// Namespace: System.Text.RegularExpressions
[Serializable]
