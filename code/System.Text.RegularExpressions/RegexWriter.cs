// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 213262-213325

internal sealed class RegexWriter // TypeDefIndex: 2621
{
	// Fields
	internal int[] _intStack; // 0x10
	internal int _depth; // 0x18
	internal int[] _emitted; // 0x20
	internal int _curpos; // 0x28
	internal Dictionary<string, int> _stringhash; // 0x30
	internal List<string> _stringtable; // 0x38
	internal bool _counting; // 0x40
	internal int _count; // 0x44
	internal int _trackcount; // 0x48
	internal Hashtable _caps; // 0x50

	// Methods

	// RVA: 0x261E5E4 Offset: 0x261E5E4 VA: 0x261E5E4
	internal static RegexCode Write(RegexTree t) { }

	// RVA: 0x261E64C Offset: 0x261E64C VA: 0x261E64C
	private void .ctor() { }

	// RVA: 0x261EAB4 Offset: 0x261EAB4 VA: 0x261EAB4
	internal void PushInt(int I) { }

	// RVA: 0x261EB94 Offset: 0x261EB94 VA: 0x261EB94
	internal bool EmptyStack() { }

	// RVA: 0x261EBA4 Offset: 0x261EBA4 VA: 0x261EBA4
	internal int PopInt() { }

	// RVA: 0x261EBEC Offset: 0x261EBEC VA: 0x261EBEC
	internal int CurPos() { }

	// RVA: 0x261EBF4 Offset: 0x261EBF4 VA: 0x261EBF4
	internal void PatchJump(int Offset, int jumpDest) { }

	// RVA: 0x261EC34 Offset: 0x261EC34 VA: 0x261EC34
	internal void Emit(int op) { }

	// RVA: 0x261ECBC Offset: 0x261ECBC VA: 0x261ECBC
	internal void Emit(int op, int opd1) { }

	// RVA: 0x261ED6C Offset: 0x261ED6C VA: 0x261ED6C
	internal void Emit(int op, int opd1, int opd2) { }

	// RVA: 0x261EE44 Offset: 0x261EE44 VA: 0x261EE44
	internal int StringCode(string str) { }

	// RVA: 0x261EF50 Offset: 0x261EF50 VA: 0x261EF50
	internal ArgumentException MakeException(string message) { }

	// RVA: 0x261EFB4 Offset: 0x261EFB4 VA: 0x261EFB4
	internal int MapCapnum(int capnum) { }

	// RVA: 0x261E710 Offset: 0x261E710 VA: 0x261E710
	internal RegexCode RegexCodeFromRegexTree(RegexTree tree) { }

	// RVA: 0x261F070 Offset: 0x261F070 VA: 0x261F070
	internal void EmitFragment(int nodetype, RegexNode node, int CurIndex) { }
}

// Namespace: System.Diagnostics
[SwitchLevelAttribute] // RVA: 0xDA2F20 Offset: 0xDA2F20 VA: 0xDA2F20
