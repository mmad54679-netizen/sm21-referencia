// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 363066-363099

public sealed class SignInResult : IDisposable // TypeDefIndex: 6351
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	private bool swigCMemOwn; // 0x20
	internal FirebaseAuth authProxy; // 0x28

	// Properties
	public FirebaseUser User { get; }
	public AdditionalUserInfo Info { get; }
	public UserMetadata Meta { get; }

	// Methods

	// RVA: 0x255D9CC Offset: 0x255D9CC VA: 0x255D9CC
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x25629A4 Offset: 0x25629A4 VA: 0x25629A4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2562A0C Offset: 0x2562A0C VA: 0x2562A0C Slot: 4
	public void Dispose() { }

	// RVA: 0x2562B7C Offset: 0x2562B7C VA: 0x2562B7C
	public FirebaseUser get_User() { }

	// RVA: 0x2562B94 Offset: 0x2562B94 VA: 0x2562B94
	public AdditionalUserInfo get_Info() { }

	// RVA: 0x2562C64 Offset: 0x2562C64 VA: 0x2562C64
	public UserMetadata get_Meta() { }
}

// Namespace: Firebase.Auth
