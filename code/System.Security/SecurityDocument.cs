// namespace: System.Security
// kind: class
// source: dump.cs lines 81455-81496

internal sealed class SecurityDocument // TypeDefIndex: 910
{
	// Fields
	internal byte[] m_data; // 0x10

	// Methods

	// RVA: 0x207738C Offset: 0x207738C VA: 0x207738C
	public void .ctor(int numData) { }

	// RVA: 0x20773FC Offset: 0x20773FC VA: 0x20773FC
	public void GuaranteeSize(int size) { }

	// RVA: 0x20774B0 Offset: 0x20774B0 VA: 0x20774B0
	public void AddString(string str, ref int position) { }

	// RVA: 0x207769C Offset: 0x207769C VA: 0x207769C
	public void AppendString(string str, ref int position) { }

	// RVA: 0x2077780 Offset: 0x2077780 VA: 0x2077780
	public static int EncodedStringSize(string str) { }

	// RVA: 0x20777A0 Offset: 0x20777A0 VA: 0x20777A0
	public string GetString(ref int position, bool bCreate) { }

	// RVA: 0x2077F88 Offset: 0x2077F88 VA: 0x2077F88
	public void AddToken(byte b, ref int position) { }

	// RVA: 0x2077FF8 Offset: 0x2077FF8 VA: 0x2077FF8
	public SecurityElement GetRootElement() { }

	// RVA: 0x2078020 Offset: 0x2078020 VA: 0x2078020
	public SecurityElement GetElement(int position, bool bCreate) { }

	// RVA: 0x2078048 Offset: 0x2078048 VA: 0x2078048
	internal SecurityElement InternalGetElement(ref int position, bool bCreate) { }
}

// Namespace: System.Security
[ComVisibleAttribute] // RVA: 0xD90C70 Offset: 0xD90C70 VA: 0xD90C70
[MonoTODOAttribute] // RVA: 0xD90C70 Offset: 0xD90C70 VA: 0xD90C70
[Serializable]
