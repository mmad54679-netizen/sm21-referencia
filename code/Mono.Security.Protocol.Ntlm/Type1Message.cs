// namespace: Mono.Security.Protocol.Ntlm
// kind: class
// source: dump.cs lines 171244-171272

public class Type1Message : MessageBase // TypeDefIndex: 1640
{
	// Fields
	private string _host; // 0x18
	private string _domain; // 0x20

	// Properties
	public string Domain { set; }
	public string Host { set; }

	// Methods

	// RVA: 0x2573664 Offset: 0x2573664 VA: 0x2573664
	public void .ctor() { }

	// RVA: 0x25736F8 Offset: 0x25736F8 VA: 0x25736F8
	public void set_Domain(string value) { }

	// RVA: 0x2573780 Offset: 0x2573780 VA: 0x2573780
	public void set_Host(string value) { }

	// RVA: 0x2573808 Offset: 0x2573808 VA: 0x2573808 Slot: 4
	protected override void Decode(byte[] message) { }

	// RVA: 0x25738FC Offset: 0x25738FC VA: 0x25738FC Slot: 5
	public override byte[] GetBytes() { }
}

// Namespace: Mono.Security.Protocol.Ntlm
