// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217547-217574

internal class X509ChainImplMono : X509ChainImpl // TypeDefIndex: 2784
{
	// Fields
	private StoreLocation location; // 0x10
	private X509ChainElementCollection elements; // 0x18
	private X509ChainPolicy policy; // 0x20
	private static X509ChainStatus[] Empty; // 0x0

	// Properties
	public override bool IsValid { get; }
	public override X509ChainPolicy ChainPolicy { set; }

	// Methods

	// RVA: 0x1FBC100 Offset: 0x1FBC100 VA: 0x1FBC100
	public void .ctor(bool useMachineContext) { }

	// RVA: 0x1FBC1DC Offset: 0x1FBC1DC VA: 0x1FBC1DC Slot: 5
	public override bool get_IsValid() { }

	// RVA: 0x1FBC1E4 Offset: 0x1FBC1E4 VA: 0x1FBC1E4 Slot: 6
	public override void set_ChainPolicy(X509ChainPolicy value) { }

	// RVA: 0x1FBC1EC Offset: 0x1FBC1EC VA: 0x1FBC1EC
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
