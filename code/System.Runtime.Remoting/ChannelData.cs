// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91002-91036

internal class ChannelData // TypeDefIndex: 1180
{
	// Fields
	internal string Ref; // 0x10
	internal string Type; // 0x18
	internal string Id; // 0x20
	internal string DelayLoadAsClientChannel; // 0x28
	private ArrayList _serverProviders; // 0x30
	private ArrayList _clientProviders; // 0x38
	private Hashtable _customProperties; // 0x40

	// Properties
	internal ArrayList ServerProviders { get; }
	public ArrayList ClientProviders { get; }
	public Hashtable CustomProperties { get; }

	// Methods

	// RVA: 0x19F8EFC Offset: 0x19F8EFC VA: 0x19F8EFC
	internal ArrayList get_ServerProviders() { }

	// RVA: 0x19F8F68 Offset: 0x19F8F68 VA: 0x19F8F68
	public ArrayList get_ClientProviders() { }

	// RVA: 0x19F8FD4 Offset: 0x19F8FD4 VA: 0x19F8FD4
	public Hashtable get_CustomProperties() { }

	// RVA: 0x19F9040 Offset: 0x19F9040 VA: 0x19F9040
	public void CopyFrom(ChannelData other) { }

	// RVA: 0x19F9894 Offset: 0x19F9894 VA: 0x19F9894
	public void .ctor() { }
}

// Namespace: System.Runtime.Remoting
