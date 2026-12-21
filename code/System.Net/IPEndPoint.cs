// namespace: System.Net
// kind: class
// source: dump.cs lines 218569-218615

public class IPEndPoint : EndPoint // TypeDefIndex: 2819
{
	// Fields
	private IPAddress m_Address; // 0x10
	private int m_Port; // 0x18
	internal static IPEndPoint Any; // 0x0
	internal static IPEndPoint IPv6Any; // 0x8

	// Properties
	public override AddressFamily AddressFamily { get; }
	public IPAddress Address { get; }
	public int Port { get; }

	// Methods

	// RVA: 0x1DE10D8 Offset: 0x1DE10D8 VA: 0x1DE10D8 Slot: 4
	public override AddressFamily get_AddressFamily() { }

	// RVA: 0x1DE10F4 Offset: 0x1DE10F4 VA: 0x1DE10F4
	public void .ctor(IPAddress address, int port) { }

	// RVA: 0x1DE11F4 Offset: 0x1DE11F4 VA: 0x1DE11F4
	public IPAddress get_Address() { }

	// RVA: 0x1DE11FC Offset: 0x1DE11FC VA: 0x1DE11FC
	public int get_Port() { }

	// RVA: 0x1DE1204 Offset: 0x1DE1204 VA: 0x1DE1204 Slot: 3
	public override string ToString() { }

	// RVA: 0x1DE12C0 Offset: 0x1DE12C0 VA: 0x1DE12C0 Slot: 5
	public override SocketAddress Serialize() { }

	// RVA: 0x1DE139C Offset: 0x1DE139C VA: 0x1DE139C Slot: 6
	public override EndPoint Create(SocketAddress socketAddress) { }

	// RVA: 0x1DE17B4 Offset: 0x1DE17B4 VA: 0x1DE17B4 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x1DE18A4 Offset: 0x1DE18A4 VA: 0x1DE18A4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1DE18E0 Offset: 0x1DE18E0 VA: 0x1DE18E0
	private static void .cctor() { }
}

// Namespace: System.Net
