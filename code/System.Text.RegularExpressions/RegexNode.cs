// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212746-212822

internal sealed class RegexNode // TypeDefIndex: 2614
{
	// Fields
	internal int _type; // 0x10
	internal List<RegexNode> _children; // 0x18
	internal string _str; // 0x20
	internal char _ch; // 0x28
	internal int _m; // 0x2C
	internal int _n; // 0x30
	internal RegexOptions _options; // 0x34
	internal RegexNode _next; // 0x38

	// Methods

	// RVA: 0x1FCF4A8 Offset: 0x1FCF4A8 VA: 0x1FCF4A8
	internal void .ctor(int type, RegexOptions options) { }

	// RVA: 0x1FCF4E4 Offset: 0x1FCF4E4 VA: 0x1FCF4E4
	internal void .ctor(int type, RegexOptions options, char ch) { }

	// RVA: 0x1FCF528 Offset: 0x1FCF528 VA: 0x1FCF528
	internal void .ctor(int type, RegexOptions options, string str) { }

	// RVA: 0x1FCF56C Offset: 0x1FCF56C VA: 0x1FCF56C
	internal void .ctor(int type, RegexOptions options, int m) { }

	// RVA: 0x1FCF5B0 Offset: 0x1FCF5B0 VA: 0x1FCF5B0
	internal void .ctor(int type, RegexOptions options, int m, int n) { }

	// RVA: 0x1FCF600 Offset: 0x1FCF600 VA: 0x1FCF600
	internal bool UseOptionR() { }

	// RVA: 0x1FCF60C Offset: 0x1FCF60C VA: 0x1FCF60C
	internal RegexNode ReverseLeft() { }

	// RVA: 0x1FCF684 Offset: 0x1FCF684 VA: 0x1FCF684
	internal void MakeRep(int type, int min, int max) { }

	// RVA: 0x1FCF69C Offset: 0x1FCF69C VA: 0x1FCF69C
	internal RegexNode Reduce() { }

	// RVA: 0x1FD00F0 Offset: 0x1FD00F0 VA: 0x1FD00F0
	internal RegexNode StripEnation(int emptyType) { }

	// RVA: 0x1FCFF5C Offset: 0x1FCFF5C VA: 0x1FCFF5C
	internal RegexNode ReduceGroup() { }

	// RVA: 0x1FCFDC8 Offset: 0x1FCFDC8 VA: 0x1FCFDC8
	internal RegexNode ReduceRep() { }

	// RVA: 0x1FCFF8C Offset: 0x1FCFF8C VA: 0x1FCFF8C
	internal RegexNode ReduceSet() { }

	// RVA: 0x1FCF6E8 Offset: 0x1FCF6E8 VA: 0x1FCF6E8
	internal RegexNode ReduceAlternation() { }

	// RVA: 0x1FCFA80 Offset: 0x1FCFA80 VA: 0x1FCFA80
	internal RegexNode ReduceConcatenation() { }

	// RVA: 0x1FD01BC Offset: 0x1FD01BC VA: 0x1FD01BC
	internal RegexNode MakeQuantifier(bool lazy, int min, int max) { }

	// RVA: 0x1FD02E4 Offset: 0x1FD02E4 VA: 0x1FD02E4
	internal void AddChild(RegexNode newChild) { }

	// RVA: 0x1FCC5F0 Offset: 0x1FCC5F0 VA: 0x1FCC5F0
	internal RegexNode Child(int i) { }

	// RVA: 0x1FCC59C Offset: 0x1FCC59C VA: 0x1FCC59C
	internal int ChildCount() { }

	// RVA: 0x1FD03A0 Offset: 0x1FD03A0 VA: 0x1FD03A0
	internal int Type() { }
}

// Namespace: System.Text.RegularExpressions
[FlagsAttribute] // RVA: 0xDA2EE8 Offset: 0xDA2EE8 VA: 0xDA2EE8
