// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 211773-211806

internal sealed class RegexBoyerMoore // TypeDefIndex: 2593
{
	// Fields
	internal int[] _positive; // 0x10
	internal int[] _negativeASCII; // 0x18
	internal int[][] _negativeUnicode; // 0x20
	internal string _pattern; // 0x28
	internal int _lowASCII; // 0x30
	internal int _highASCII; // 0x34
	internal bool _rightToLeft; // 0x38
	internal bool _caseInsensitive; // 0x39
	internal CultureInfo _culture; // 0x40
	internal const int infinite = 2147483647;

	// Methods

	// RVA: 0x1FC4810 Offset: 0x1FC4810 VA: 0x1FC4810
	internal void .ctor(string pattern, bool caseInsensitive, bool rightToLeft, CultureInfo culture) { }

	// RVA: 0x1FC4CE4 Offset: 0x1FC4CE4 VA: 0x1FC4CE4
	private bool MatchPattern(string text, int index) { }

	// RVA: 0x1FC4E14 Offset: 0x1FC4E14 VA: 0x1FC4E14
	internal bool IsMatch(string text, int index, int beglimit, int endlimit) { }

	// RVA: 0x1FC4E84 Offset: 0x1FC4E84 VA: 0x1FC4E84
	internal int Scan(string text, int index, int beglimit, int endlimit) { }

	// RVA: 0x1FC51C8 Offset: 0x1FC51C8 VA: 0x1FC51C8 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Text.RegularExpressions
[Serializable]
