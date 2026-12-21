// namespace: Mono.Security.Protocol.Ntlm
// kind: class
// source: dump.cs lines 171155-171196

public abstract class MessageBase // TypeDefIndex: 1636
{
	// Fields
	private static byte[] header; // 0x0
	private int _type; // 0x10
	private NtlmFlags _flags; // 0x14

	// Properties
	public NtlmFlags Flags { get; set; }
	public int Type { get; }

	// Methods

	// RVA: 0x25730FC Offset: 0x25730FC VA: 0x25730FC
	protected void .ctor(int messageType) { }

	// RVA: 0x2573128 Offset: 0x2573128 VA: 0x2573128
	public NtlmFlags get_Flags() { }

	// RVA: 0x2573130 Offset: 0x2573130 VA: 0x2573130
	public void set_Flags(NtlmFlags value) { }

	// RVA: 0x2573138 Offset: 0x2573138 VA: 0x2573138
	public int get_Type() { }

	// RVA: 0x2573140 Offset: 0x2573140 VA: 0x2573140
	protected byte[] PrepareMessage(int messageSize) { }

	// RVA: 0x257324C Offset: 0x257324C VA: 0x257324C Slot: 4
	protected virtual void Decode(byte[] message) { }

	// RVA: 0x25733F0 Offset: 0x25733F0 VA: 0x25733F0
	protected bool CheckHeader(byte[] message) { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract byte[] GetBytes();

	// RVA: 0x257352C Offset: 0x257352C VA: 0x257352C
	private static void .cctor() { }
}

// Namespace: Mono.Security.Protocol.Ntlm
