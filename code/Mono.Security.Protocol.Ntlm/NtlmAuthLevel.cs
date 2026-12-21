// namespace: Mono.Security.Protocol.Ntlm
// kind: enum
// source: dump.cs lines 171197-171208

public enum NtlmAuthLevel // TypeDefIndex: 1637
{
	// Fields
	public int value__; // 0x0
	public const NtlmAuthLevel LM_and_NTLM = 0;
	public const NtlmAuthLevel LM_and_NTLM_and_try_NTLMv2_Session = 1;
	public const NtlmAuthLevel NTLM_only = 2;
	public const NtlmAuthLevel NTLMv2_only = 3;
}

// Namespace: Mono.Security.Protocol.Ntlm
[FlagsAttribute] // RVA: 0xD9D158 Offset: 0xD9D158 VA: 0xD9D158
