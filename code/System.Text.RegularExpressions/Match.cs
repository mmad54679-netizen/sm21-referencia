// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212549-212618

public class Match : Group // TypeDefIndex: 2609
{
	// Fields
	internal static Match _empty; // 0x0
	internal GroupCollection _groupcoll; // 0x40
	internal Regex _regex; // 0x48
	internal int _textbeg; // 0x50
	internal int _textpos; // 0x54
	internal int _textend; // 0x58
	internal int _textstart; // 0x5C
	internal int[][] _matches; // 0x60
	internal int[] _matchcount; // 0x68
	internal bool _balancing; // 0x70

	// Properties
	public static Match Empty { get; }
	public virtual GroupCollection Groups { get; }

	// Methods

	// RVA: 0x1FC0500 Offset: 0x1FC0500 VA: 0x1FC0500
	public static Match get_Empty() { }

	// RVA: 0x1FC0568 Offset: 0x1FC0568 VA: 0x1FC0568
	internal void .ctor(Regex regex, int capcount, string text, int begpos, int len, int startpos) { }

	// RVA: 0x1FC06C4 Offset: 0x1FC06C4 VA: 0x1FC06C4 Slot: 4
	internal virtual void Reset(Regex regex, string text, int textbeg, int textend, int textstart) { }

	// RVA: 0x1FC072C Offset: 0x1FC072C VA: 0x1FC072C Slot: 5
	public virtual GroupCollection get_Groups() { }

	// RVA: 0x1FC079C Offset: 0x1FC079C VA: 0x1FC079C
	public Match NextMatch() { }

	// RVA: 0x1FC0A90 Offset: 0x1FC0A90 VA: 0x1FC0A90 Slot: 6
	internal virtual string GroupToStringImpl(int groupnum) { }

	// RVA: 0x1FC0B90 Offset: 0x1FC0B90 VA: 0x1FC0B90
	internal string LastGroupToStringImpl() { }

	// RVA: 0x1FC0BB8 Offset: 0x1FC0BB8 VA: 0x1FC0BB8 Slot: 7
	internal virtual void AddMatch(int cap, int start, int len) { }

	// RVA: 0x1FC0E18 Offset: 0x1FC0E18 VA: 0x1FC0E18 Slot: 8
	internal virtual void BalanceMatch(int cap) { }

	// RVA: 0x1FC0EFC Offset: 0x1FC0EFC VA: 0x1FC0EFC Slot: 9
	internal virtual void RemoveMatch(int cap) { }

	// RVA: 0x1FC0F40 Offset: 0x1FC0F40 VA: 0x1FC0F40 Slot: 10
	internal virtual bool IsMatched(int cap) { }

	// RVA: 0x1FC0FDC Offset: 0x1FC0FDC VA: 0x1FC0FDC Slot: 11
	internal virtual int MatchIndex(int cap) { }

	// RVA: 0x1FC1074 Offset: 0x1FC1074 VA: 0x1FC1074 Slot: 12
	internal virtual int MatchLength(int cap) { }

	// RVA: 0x1FC110C Offset: 0x1FC110C VA: 0x1FC110C Slot: 13
	internal virtual void Tidy(int textpos) { }

	// RVA: 0x1FC12A0 Offset: 0x1FC12A0 VA: 0x1FC12A0
	private static void .cctor() { }

	// RVA: 0x1FC1334 Offset: 0x1FC1334 VA: 0x1FC1334
	internal void .ctor() { }
}

// Namespace: System.Text.RegularExpressions
