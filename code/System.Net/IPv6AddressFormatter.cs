// namespace: System.Net
// kind: struct
// source: dump.cs lines 222342-222369

internal struct IPv6AddressFormatter // TypeDefIndex: 2919
{
	// Fields
	private ushort[] address; // 0x0
	private long scopeId; // 0x8

	// Methods

	// RVA: 0xF463D8 Offset: 0xF463D8 VA: 0xF463D8
	public void .ctor(ushort[] addr, long scopeId) { }

	// RVA: 0x1DE19E4 Offset: 0x1DE19E4 VA: 0x1DE19E4
	private static ushort SwapUShort(ushort number) { }

	// RVA: 0xF463E0 Offset: 0xF463E0 VA: 0xF463E0
	private uint AsIPv4Int() { }

	// RVA: 0xF463E8 Offset: 0xF463E8 VA: 0xF463E8
	private bool IsIPv4Compatible() { }

	// RVA: 0xF463F0 Offset: 0xF463F0 VA: 0xF463F0
	private bool IsIPv4Mapped() { }

	// RVA: 0xF463F8 Offset: 0xF463F8 VA: 0xF463F8 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net
