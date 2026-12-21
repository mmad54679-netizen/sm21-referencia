// namespace: System.Globalization
// kind: class
// source: dump.cs lines 74620-74665

internal class CodePageDataItem // TypeDefIndex: 756
{
	// Fields
	internal int m_dataIndex; // 0x10
	internal int m_uiFamilyCodePage; // 0x14
	internal string m_webName; // 0x18
	internal string m_headerName; // 0x20
	internal string m_bodyName; // 0x28
	internal uint m_flags; // 0x30
	private static readonly char[] sep; // 0x0

	// Properties
	public string WebName { get; }
	public virtual int UIFamilyCodePage { get; }
	public string HeaderName { get; }
	public string BodyName { get; }
	public uint Flags { get; }

	// Methods

	// RVA: 0x212EF08 Offset: 0x212EF08 VA: 0x212EF08
	internal void .ctor(int dataIndex) { }

	// RVA: 0x212EFE4 Offset: 0x212EFE4 VA: 0x212EFE4
	internal static string CreateString(string pStrings, uint index) { }

	// RVA: 0x212F0B8 Offset: 0x212F0B8 VA: 0x212F0B8
	public string get_WebName() { }

	// RVA: 0x212F188 Offset: 0x212F188 VA: 0x212F188 Slot: 4
	public virtual int get_UIFamilyCodePage() { }

	// RVA: 0x212F190 Offset: 0x212F190 VA: 0x212F190
	public string get_HeaderName() { }

	// RVA: 0x212F260 Offset: 0x212F260 VA: 0x212F260
	public string get_BodyName() { }

	// RVA: 0x212F330 Offset: 0x212F330 VA: 0x212F330
	public uint get_Flags() { }

	// RVA: 0x212F338 Offset: 0x212F338 VA: 0x212F338
	private static void .cctor() { }
}

// Namespace: System.Globalization
