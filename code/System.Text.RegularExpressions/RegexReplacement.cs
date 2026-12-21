// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 213099-213131

internal sealed class RegexReplacement // TypeDefIndex: 2617
{
	// Fields
	internal string _rep; // 0x10
	internal List<string> _strings; // 0x18
	internal List<int> _rules; // 0x20

	// Properties
	internal string Pattern { get; }

	// Methods

	// RVA: 0x261C950 Offset: 0x261C950 VA: 0x261C950
	internal void .ctor(string rep, RegexNode concat, Hashtable _caps) { }

	// RVA: 0x261CC8C Offset: 0x261CC8C VA: 0x261CC8C
	private void ReplacementImpl(StringBuilder sb, Match match) { }

	// RVA: 0x261CE18 Offset: 0x261CE18 VA: 0x261CE18
	private void ReplacementImplRTL(List<string> al, Match match) { }

	// RVA: 0x261CFB8 Offset: 0x261CFB8 VA: 0x261CFB8
	internal string get_Pattern() { }

	// RVA: 0x261CFC0 Offset: 0x261CFC0 VA: 0x261CFC0
	internal string Replace(Regex regex, string input, int count, int startat) { }

	// RVA: 0x261D338 Offset: 0x261D338 VA: 0x261D338
	internal static string Replace(MatchEvaluator evaluator, Regex regex, string input, int count, int startat) { }
}

// Namespace: System.Text.RegularExpressions
[EditorBrowsableAttribute] // RVA: 0xDA2EF8 Offset: 0xDA2EF8 VA: 0xDA2EF8
