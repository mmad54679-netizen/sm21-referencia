// namespace: System.Net
// kind: class
// source: dump.cs lines 218888-218937

public class SocketAddress // TypeDefIndex: 2831
{
	// Fields
	internal int m_Size; // 0x10
	internal byte[] m_Buffer; // 0x18
	private bool m_changed; // 0x20
	private int m_hash; // 0x24

	// Properties
	public AddressFamily Family { get; }
	public int Size { get; }
	public byte Item { get; }

	// Methods

	// RVA: 0x1DE16C0 Offset: 0x1DE16C0 VA: 0x1DE16C0
	public AddressFamily get_Family() { }

	// RVA: 0x1DEABD8 Offset: 0x1DEABD8 VA: 0x1DEABD8
	public int get_Size() { }

	// RVA: 0x1DEABE0 Offset: 0x1DEABE0 VA: 0x1DEABE0
	public byte get_Item(int offset) { }

	// RVA: 0x1DEAC98 Offset: 0x1DEAC98 VA: 0x1DEAC98
	public void .ctor(AddressFamily family, int size) { }

	// RVA: 0x1DEADB8 Offset: 0x1DEADB8 VA: 0x1DEADB8
	internal void .ctor(IPAddress ipAddress) { }

	// RVA: 0x1DE1334 Offset: 0x1DE1334 VA: 0x1DE1334
	internal void .ctor(IPAddress ipaddress, int port) { }

	// RVA: 0x1DEB004 Offset: 0x1DEB004 VA: 0x1DEB004
	internal IPAddress GetIPAddress() { }

	// RVA: 0x1DE1704 Offset: 0x1DE1704 VA: 0x1DE1704
	internal IPEndPoint GetIPEndPoint() { }

	// RVA: 0x1DEB1EC Offset: 0x1DEB1EC VA: 0x1DEB1EC Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x1DEB2E0 Offset: 0x1DEB2E0 VA: 0x1DEB2E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1DEB42C Offset: 0x1DEB42C VA: 0x1DEB42C Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net
