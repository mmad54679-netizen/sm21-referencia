// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 364334-364362

public sealed class FirebaseAccountLinkException : Exception // TypeDefIndex: 6398
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0DD8C Offset: 0xE0DD8C VA: 0xE0DD8C
	[DebuggerBrowsableAttribute] // RVA: 0xE0DD8C Offset: 0xE0DD8C VA: 0xE0DD8C
	private int <ErrorCode>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE0DDC8 Offset: 0xE0DDC8 VA: 0xE0DDC8
	[DebuggerBrowsableAttribute] // RVA: 0xE0DDC8 Offset: 0xE0DDC8 VA: 0xE0DDC8
	private SignInResult <Result>k__BackingField; // 0x90

	// Properties
	private int ErrorCode { set; }
	private SignInResult Result { set; }

	// Methods

	// RVA: 0x2555874 Offset: 0x2555874 VA: 0x2555874
	public void .ctor(int errorCode, string message, SignInResult signInResult) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0E7E8 Offset: 0xE0E7E8 VA: 0xE0E7E8
	// RVA: 0x2555908 Offset: 0x2555908 VA: 0x2555908
	private void set_ErrorCode(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0E7F8 Offset: 0xE0E7F8 VA: 0xE0E7F8
	// RVA: 0x2555910 Offset: 0x2555910 VA: 0x2555910
	private void set_Result(SignInResult value) { }
}

// Namespace: Firebase.Auth
