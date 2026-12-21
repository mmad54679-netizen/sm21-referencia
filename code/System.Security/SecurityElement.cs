// namespace: System.Security
// kind: class
// source: dump.cs lines 81724-81819

public sealed class SecurityElement // TypeDefIndex: 918
{
	// Fields
	private string text; // 0x10
	private string tag; // 0x18
	private ArrayList attributes; // 0x20
	private ArrayList children; // 0x28
	private static readonly char[] invalid_tag_chars; // 0x0
	private static readonly char[] invalid_text_chars; // 0x8
	private static readonly char[] invalid_attr_name_chars; // 0x10
	private static readonly char[] invalid_attr_value_chars; // 0x18
	private static readonly char[] invalid_chars; // 0x20

	// Properties
	public Hashtable Attributes { get; }
	public ArrayList Children { get; }
	public string Tag { get; }
	public string Text { get; set; }
	internal string m_strText { set; }

	// Methods

	// RVA: 0x2075DEC Offset: 0x2075DEC VA: 0x2075DEC
	public void .ctor(string tag) { }

	// RVA: 0x2078254 Offset: 0x2078254 VA: 0x2078254
	public void .ctor(string tag, string text) { }

	// RVA: 0x2078638 Offset: 0x2078638 VA: 0x2078638
	public Hashtable get_Attributes() { }

	// RVA: 0x20788EC Offset: 0x20788EC VA: 0x20788EC
	public ArrayList get_Children() { }

	// RVA: 0x20788F4 Offset: 0x20788F4 VA: 0x20788F4
	public string get_Tag() { }

	// RVA: 0x20788FC Offset: 0x20788FC VA: 0x20788FC
	public string get_Text() { }

	// RVA: 0x207852C Offset: 0x207852C VA: 0x207852C
	public void set_Text(string value) { }

	// RVA: 0x2075164 Offset: 0x2075164 VA: 0x2075164
	public void AddAttribute(string name, string value) { }

	// RVA: 0x2075DF4 Offset: 0x2075DF4 VA: 0x2075DF4
	public void AddChild(SecurityElement child) { }

	// RVA: 0x2078FC8 Offset: 0x2078FC8 VA: 0x2078FC8
	public static string Escape(string str) { }

	// RVA: 0x2078994 Offset: 0x2078994 VA: 0x2078994
	private static string Unescape(string str) { }

	// RVA: 0x20791B0 Offset: 0x20791B0 VA: 0x20791B0
	public static SecurityElement FromString(string xml) { }

	// RVA: 0x207938C Offset: 0x207938C VA: 0x207938C
	public static bool IsValidAttributeName(string name) { }

	// RVA: 0x207941C Offset: 0x207941C VA: 0x207941C
	public static bool IsValidAttributeValue(string value) { }

	// RVA: 0x207838C Offset: 0x207838C VA: 0x207838C
	public static bool IsValidTag(string tag) { }

	// RVA: 0x2078904 Offset: 0x2078904 VA: 0x2078904
	public static bool IsValidText(string text) { }

	// RVA: 0x20794AC Offset: 0x20794AC VA: 0x20794AC
	public SecurityElement SearchForChildByTag(string tag) { }

	// RVA: 0x20795D0 Offset: 0x20795D0 VA: 0x20795D0
	public string SearchForTextOfTag(string tag) { }

	// RVA: 0x20796F4 Offset: 0x20796F4 VA: 0x20796F4 Slot: 3
	public override string ToString() { }

	// RVA: 0x2079784 Offset: 0x2079784 VA: 0x2079784
	private void ToXml(ref StringBuilder s, int level) { }

	// RVA: 0x2078AD0 Offset: 0x2078AD0 VA: 0x2078AD0
	internal SecurityElement.SecurityAttribute GetAttribute(string name) { }

	// RVA: 0x2079CC0 Offset: 0x2079CC0 VA: 0x2079CC0
	internal void set_m_strText(string value) { }

	// RVA: 0x2079CC8 Offset: 0x2079CC8 VA: 0x2079CC8
	internal string SearchForTextOfLocalName(string strLocalName) { }

	// RVA: 0x207A258 Offset: 0x207A258 VA: 0x207A258
	private static void .cctor() { }
}

// Namespace: 
