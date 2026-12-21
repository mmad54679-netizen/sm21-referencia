// namespace: System.Net
// kind: class
// source: dump.cs lines 218488-218568

public class IPAddress // TypeDefIndex: 2818
{
	// Fields
	public static readonly IPAddress Any; // 0x0
	public static readonly IPAddress Loopback; // 0x8
	public static readonly IPAddress Broadcast; // 0x10
	public static readonly IPAddress None; // 0x18
	internal const long LoopbackMask = 255;
	internal long m_Address; // 0x10
	internal string m_ToString; // 0x18
	public static readonly IPAddress IPv6Any; // 0x20
	public static readonly IPAddress IPv6Loopback; // 0x28
	public static readonly IPAddress IPv6None; // 0x30
	private AddressFamily m_Family; // 0x20
	private ushort[] m_Numbers; // 0x28
	private long m_ScopeId; // 0x30
	private int m_HashCode; // 0x38
	internal const int IPv4AddressBytes = 4;
	internal const int IPv6AddressBytes = 16;
	internal const int NumberOfLabels = 8;

	// Properties
	public AddressFamily AddressFamily { get; }
	public long ScopeId { get; }

	// Methods

	// RVA: 0x1DDFCA8 Offset: 0x1DDFCA8 VA: 0x1DDFCA8
	public void .ctor(long newAddress) { }

	// RVA: 0x1DDFD68 Offset: 0x1DDFD68 VA: 0x1DDFD68
	public void .ctor(byte[] address, long scopeid) { }

	// RVA: 0x1DDFF40 Offset: 0x1DDFF40 VA: 0x1DDFF40
	private void .ctor(ushort[] address, uint scopeid) { }

	// RVA: 0x1DDFFCC Offset: 0x1DDFFCC VA: 0x1DDFFCC
	internal void .ctor(int newAddress) { }

	// RVA: 0x1DE004C Offset: 0x1DE004C VA: 0x1DE004C
	public static bool TryParse(string ipString, out IPAddress address) { }

	// RVA: 0x1DE0428 Offset: 0x1DE0428 VA: 0x1DE0428
	public static IPAddress Parse(string ipString) { }

	// RVA: 0x1DE00D4 Offset: 0x1DE00D4 VA: 0x1DE00D4
	private static IPAddress InternalParse(string ipString, bool tryParse) { }

	// RVA: 0x1DE0490 Offset: 0x1DE0490 VA: 0x1DE0490
	public byte[] GetAddressBytes() { }

	// RVA: 0x1DE05D8 Offset: 0x1DE05D8 VA: 0x1DE05D8
	public AddressFamily get_AddressFamily() { }

	// RVA: 0x1DE05E0 Offset: 0x1DE05E0 VA: 0x1DE05E0
	public long get_ScopeId() { }

	// RVA: 0x1DE0664 Offset: 0x1DE0664 VA: 0x1DE0664 Slot: 3
	public override string ToString() { }

	// RVA: 0x1DE0B14 Offset: 0x1DE0B14 VA: 0x1DE0B14
	public static bool IsLoopback(IPAddress address) { }

	// RVA: 0x1DE0C24 Offset: 0x1DE0C24 VA: 0x1DE0C24
	internal bool Equals(object comparandObj, bool compareScopeId) { }

	// RVA: 0x1DE0D64 Offset: 0x1DE0D64 VA: 0x1DE0D64 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x1DE0D6C Offset: 0x1DE0D6C VA: 0x1DE0D6C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1DE0E68 Offset: 0x1DE0E68 VA: 0x1DE0E68
	public IPAddress MapToIPv6() { }

	// RVA: 0x1DE0F4C Offset: 0x1DE0F4C VA: 0x1DE0F4C
	private static void .cctor() { }
}

// Namespace: System.Net
[Serializable]
