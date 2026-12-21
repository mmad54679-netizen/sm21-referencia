// namespace: System.Net.Mail
// kind: class
// source: dump.cs lines 223532-223580

public class MailAddress // TypeDefIndex: 2944
{
	// Fields
	private string address; // 0x10
	private string displayName; // 0x18
	private string host; // 0x20
	private string user; // 0x28
	private string to_string; // 0x30

	// Properties
	public string Address { get; }
	public string DisplayName { get; }

	// Methods

	// RVA: 0x1DE29B4 Offset: 0x1DE29B4 VA: 0x1DE29B4
	public void .ctor(string address) { }

	// RVA: 0x1DE29E8 Offset: 0x1DE29E8 VA: 0x1DE29E8
	public void .ctor(string address, string displayName) { }

	[MonoTODOAttribute] // RVA: 0xDA4E64 Offset: 0xDA4E64 VA: 0xDA4E64
	// RVA: 0x1DE2A28 Offset: 0x1DE2A28 VA: 0x1DE2A28
	public void .ctor(string address, string displayName, Encoding displayNameEncoding) { }

	// RVA: 0x1DE2B14 Offset: 0x1DE2B14 VA: 0x1DE2B14
	private void ParseAddress(string address) { }

	// RVA: 0x1DE2DC0 Offset: 0x1DE2DC0 VA: 0x1DE2DC0
	public string get_Address() { }

	// RVA: 0x1DE2DC8 Offset: 0x1DE2DC8 VA: 0x1DE2DC8
	public string get_DisplayName() { }

	// RVA: 0x1DE2E24 Offset: 0x1DE2E24 VA: 0x1DE2E24 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x1DE2E88 Offset: 0x1DE2E88 VA: 0x1DE2E88 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1DE2EB4 Offset: 0x1DE2EB4 VA: 0x1DE2EB4 Slot: 3
	public override string ToString() { }

	// RVA: 0x1DE2D58 Offset: 0x1DE2D58 VA: 0x1DE2D58
	private static FormatException CreateFormatException() { }
}

// Namespace: System.Net.Sockets
[Serializable]
