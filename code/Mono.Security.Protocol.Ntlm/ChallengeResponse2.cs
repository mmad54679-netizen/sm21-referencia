// namespace: Mono.Security.Protocol.Ntlm
// kind: class
// source: dump.cs lines 171115-171154

public static class ChallengeResponse2 // TypeDefIndex: 1635
{
	// Fields
	private static byte[] magic; // 0x0
	private static byte[] nullEncMagic; // 0x8

	// Methods

	// RVA: 0x2571BB0 Offset: 0x2571BB0 VA: 0x2571BB0
	private static byte[] Compute_LM(string password, byte[] challenge) { }

	// RVA: 0x25723A0 Offset: 0x25723A0 VA: 0x25723A0
	private static byte[] Compute_NTLM_Password(string password) { }

	// RVA: 0x25724A8 Offset: 0x25724A8 VA: 0x25724A8
	private static byte[] Compute_NTLM(string password, byte[] challenge) { }

	// RVA: 0x2572524 Offset: 0x2572524 VA: 0x2572524
	private static void Compute_NTLMv2_Session(string password, byte[] challenge, out byte[] lm, out byte[] ntlm) { }

	// RVA: 0x25726F4 Offset: 0x25726F4 VA: 0x25726F4
	private static byte[] Compute_NTLMv2(Type2Message type2, string username, string password, string domain) { }

	// RVA: 0x2572C2C Offset: 0x2572C2C VA: 0x2572C2C
	public static void Compute(Type2Message type2, NtlmAuthLevel level, string username, string password, string domain, out byte[] lm, out byte[] ntlm) { }

	// RVA: 0x2572094 Offset: 0x2572094 VA: 0x2572094
	private static byte[] GetResponse(byte[] challenge, byte[] pwd) { }

	// RVA: 0x2572E40 Offset: 0x2572E40 VA: 0x2572E40
	private static byte[] PrepareDESKey(byte[] key56bits, int position) { }

	// RVA: 0x2571F28 Offset: 0x2571F28 VA: 0x2571F28
	private static byte[] PasswordToKey(string password, int position) { }

	// RVA: 0x2573048 Offset: 0x2573048 VA: 0x2573048
	private static void .cctor() { }
}

// Namespace: Mono.Security.Protocol.Ntlm
