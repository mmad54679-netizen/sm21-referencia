// namespace: Mono.Security.Protocol.Ntlm
// kind: class
// source: dump.cs lines 171056-171114

public class ChallengeResponse : IDisposable // TypeDefIndex: 1634
{
	// Fields
	private static byte[] magic; // 0x0
	private static byte[] nullEncMagic; // 0x8
	private bool _disposed; // 0x10
	private byte[] _challenge; // 0x18
	private byte[] _lmpwd; // 0x20
	private byte[] _ntpwd; // 0x28

	// Properties
	public string Password { set; }
	public byte[] Challenge { set; }
	public byte[] LM { get; }
	public byte[] NT { get; }

	// Methods

	// RVA: 0x2570C44 Offset: 0x2570C44 VA: 0x2570C44
	public void .ctor() { }

	// RVA: 0x2570CBC Offset: 0x2570CBC VA: 0x2570CBC
	public void .ctor(string password, byte[] challenge) { }

	// RVA: 0x2571230 Offset: 0x2571230 VA: 0x2571230 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2570D00 Offset: 0x2570D00 VA: 0x2570D00
	public void set_Password(string value) { }

	// RVA: 0x2571134 Offset: 0x2571134 VA: 0x2571134
	public void set_Challenge(byte[] value) { }

	// RVA: 0x2571464 Offset: 0x2571464 VA: 0x2571464
	public byte[] get_LM() { }

	// RVA: 0x25717F0 Offset: 0x25717F0 VA: 0x25717F0
	public byte[] get_NT() { }

	// RVA: 0x25712A4 Offset: 0x25712A4 VA: 0x25712A4 Slot: 4
	public void Dispose() { }

	// RVA: 0x257187C Offset: 0x257187C VA: 0x257187C
	private void Dispose(bool disposing) { }

	// RVA: 0x25714F0 Offset: 0x25714F0 VA: 0x25714F0
	private byte[] GetResponse(byte[] pwd) { }

	// RVA: 0x25718F4 Offset: 0x25718F4 VA: 0x25718F4
	private byte[] PrepareDESKey(byte[] key56bits, int position) { }

	// RVA: 0x2571318 Offset: 0x2571318 VA: 0x2571318
	private byte[] PasswordToKey(string password, int position) { }

	// RVA: 0x2571AFC Offset: 0x2571AFC VA: 0x2571AFC
	private static void .cctor() { }
}

// Namespace: Mono.Security.Protocol.Ntlm
