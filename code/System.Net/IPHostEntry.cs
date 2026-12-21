// namespace: System.Net
// kind: class
// source: dump.cs lines 218616-218650

public class IPHostEntry // TypeDefIndex: 2820
{
	// Fields
	private string hostName; // 0x10
	private string[] aliases; // 0x18
	private IPAddress[] addressList; // 0x20
	internal bool isTrustedHost; // 0x28

	// Properties
	public string HostName { get; set; }
	public string[] Aliases { set; }
	public IPAddress[] AddressList { get; set; }

	// Methods

	// RVA: 0x1DE19AC Offset: 0x1DE19AC VA: 0x1DE19AC
	public string get_HostName() { }

	// RVA: 0x1DE19B4 Offset: 0x1DE19B4 VA: 0x1DE19B4
	public void set_HostName(string value) { }

	// RVA: 0x1DE19BC Offset: 0x1DE19BC VA: 0x1DE19BC
	public void set_Aliases(string[] value) { }

	// RVA: 0x1DE19C4 Offset: 0x1DE19C4 VA: 0x1DE19C4
	public IPAddress[] get_AddressList() { }

	// RVA: 0x1DE19CC Offset: 0x1DE19CC VA: 0x1DE19CC
	public void set_AddressList(IPAddress[] value) { }

	// RVA: 0x1DE19D4 Offset: 0x1DE19D4 VA: 0x1DE19D4
	public void .ctor() { }
}

// Namespace: System.Net
