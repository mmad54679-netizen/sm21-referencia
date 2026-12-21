// namespace: System.Net
// kind: class
// source: dump.cs lines 218255-218275

public abstract class EndPoint // TypeDefIndex: 2809
{
	// Properties
	public virtual AddressFamily AddressFamily { get; }

	// Methods

	// RVA: 0x1A17350 Offset: 0x1A17350 VA: 0x1A17350 Slot: 4
	public virtual AddressFamily get_AddressFamily() { }

	// RVA: 0x1A17410 Offset: 0x1A17410 VA: 0x1A17410 Slot: 5
	public virtual SocketAddress Serialize() { }

	// RVA: 0x1A174D0 Offset: 0x1A174D0 VA: 0x1A174D0 Slot: 6
	public virtual EndPoint Create(SocketAddress socketAddress) { }

	// RVA: 0x1A17514 Offset: 0x1A17514 VA: 0x1A17514
	protected void .ctor() { }
}

// Namespace: System.Net
