// namespace: Mono.Security.Protocol.Ntlm
// kind: class
// source: dump.cs lines 171273-171309

public class Type2Message : MessageBase // TypeDefIndex: 1641
{
	// Fields
	private byte[] _nonce; // 0x18
	private string _targetName; // 0x20
	private byte[] _targetInfo; // 0x28

	// Properties
	public byte[] Nonce { get; }
	public string TargetName { get; }
	public byte[] TargetInfo { get; }

	// Methods

	// RVA: 0x2573B68 Offset: 0x2573B68 VA: 0x2573B68
	public void .ctor(byte[] message) { }

	// RVA: 0x2573C10 Offset: 0x2573C10 VA: 0x2573C10 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2572BAC Offset: 0x2572BAC VA: 0x2572BAC
	public byte[] get_Nonce() { }

	// RVA: 0x2573C8C Offset: 0x2573C8C VA: 0x2573C8C
	public string get_TargetName() { }

	// RVA: 0x2572B2C Offset: 0x2572B2C VA: 0x2572B2C
	public byte[] get_TargetInfo() { }

	// RVA: 0x2573C94 Offset: 0x2573C94 VA: 0x2573C94 Slot: 4
	protected override void Decode(byte[] message) { }

	// RVA: 0x2573E1C Offset: 0x2573E1C VA: 0x2573E1C Slot: 5
	public override byte[] GetBytes() { }
}

// Namespace: Mono.Security.Protocol.Ntlm
