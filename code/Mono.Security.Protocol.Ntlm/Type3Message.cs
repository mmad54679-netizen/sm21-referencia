// namespace: Mono.Security.Protocol.Ntlm
// kind: class
// source: dump.cs lines 171310-171358

public class Type3Message : MessageBase // TypeDefIndex: 1642
{
	// Fields
	private NtlmAuthLevel _level; // 0x18
	private byte[] _challenge; // 0x20
	private string _host; // 0x28
	private string _domain; // 0x30
	private string _username; // 0x38
	private string _password; // 0x40
	private Type2Message _type2; // 0x48
	private byte[] _lm; // 0x50
	private byte[] _nt; // 0x58

	// Properties
	public string Domain { set; }
	public string Password { set; }
	public string Username { set; }

	// Methods

	// RVA: 0x2573EE0 Offset: 0x2573EE0 VA: 0x2573EE0
	public void .ctor(Type2Message type2) { }

	// RVA: 0x25740E8 Offset: 0x25740E8 VA: 0x25740E8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x257419C Offset: 0x257419C VA: 0x257419C
	public void set_Domain(string value) { }

	// RVA: 0x2574224 Offset: 0x2574224 VA: 0x2574224
	public void set_Password(string value) { }

	// RVA: 0x257422C Offset: 0x257422C VA: 0x257422C
	public void set_Username(string value) { }

	// RVA: 0x2574234 Offset: 0x2574234 VA: 0x2574234 Slot: 4
	protected override void Decode(byte[] message) { }

	// RVA: 0x257445C Offset: 0x257445C VA: 0x257445C
	private string DecodeString(byte[] buffer, int offset, int len) { }

	// RVA: 0x25744C0 Offset: 0x25744C0 VA: 0x25744C0
	private byte[] EncodeString(string text) { }

	// RVA: 0x2574564 Offset: 0x2574564 VA: 0x2574564 Slot: 5
	public override byte[] GetBytes() { }
}

// Namespace: Mono.Security.Interface
