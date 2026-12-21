// namespace: Mono.Security.Interface
// kind: class
// source: dump.cs lines 171839-171885

public class MonoTlsConnectionInfo // TypeDefIndex: 1652
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xD9D1AC Offset: 0xD9D1AC VA: 0xD9D1AC
	private CipherSuiteCode <CipherSuiteCode>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xD9D1BC Offset: 0xD9D1BC VA: 0xD9D1BC
	private TlsProtocols <ProtocolVersion>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xD9D1CC Offset: 0xD9D1CC VA: 0xD9D1CC
	private string <PeerDomainName>k__BackingField; // 0x18

	// Properties
	[CLSCompliantAttribute] // RVA: 0xD9D514 Offset: 0xD9D514 VA: 0xD9D514
	public CipherSuiteCode CipherSuiteCode { get; set; }
	public TlsProtocols ProtocolVersion { get; set; }
	public string PeerDomainName { set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xD9D27C Offset: 0xD9D27C VA: 0xD9D27C
	// RVA: 0x256FF70 Offset: 0x256FF70 VA: 0x256FF70
	public CipherSuiteCode get_CipherSuiteCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D28C Offset: 0xD9D28C VA: 0xD9D28C
	// RVA: 0x256FF78 Offset: 0x256FF78 VA: 0x256FF78
	public void set_CipherSuiteCode(CipherSuiteCode value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D29C Offset: 0xD9D29C VA: 0xD9D29C
	// RVA: 0x256FF80 Offset: 0x256FF80 VA: 0x256FF80
	public TlsProtocols get_ProtocolVersion() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D2AC Offset: 0xD9D2AC VA: 0xD9D2AC
	// RVA: 0x256FF88 Offset: 0x256FF88 VA: 0x256FF88
	public void set_ProtocolVersion(TlsProtocols value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D2BC Offset: 0xD9D2BC VA: 0xD9D2BC
	// RVA: 0x256FF90 Offset: 0x256FF90 VA: 0x256FF90
	public void set_PeerDomainName(string value) { }

	// RVA: 0x256FF98 Offset: 0x256FF98 VA: 0x256FF98 Slot: 3
	public override string ToString() { }

	// RVA: 0x257003C Offset: 0x257003C VA: 0x257003C
	public void .ctor() { }
}

// Namespace: Mono.Security.Interface
[FlagsAttribute] // RVA: 0xD9D17C Offset: 0xD9D17C VA: 0xD9D17C
