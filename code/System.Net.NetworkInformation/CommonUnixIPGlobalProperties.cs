// namespace: System.Net.NetworkInformation
// kind: class
// source: dump.cs lines 224983-225000

internal abstract class CommonUnixIPGlobalProperties : IPGlobalProperties // TypeDefIndex: 2980
{
	// Properties
	public override string DomainName { get; }

	// Methods

	// RVA: 0x1DE4934 Offset: 0x1DE4934 VA: 0x1DE4934
	private static extern int getdomainname(byte[] name, int len) { }

	// RVA: 0x1DE49CC Offset: 0x1DE49CC VA: 0x1DE49CC Slot: 4
	public override string get_DomainName() { }

	// RVA: 0x1DE4BD0 Offset: 0x1DE4BD0 VA: 0x1DE4BD0
	protected void .ctor() { }
}

// Namespace: System.Net.NetworkInformation
