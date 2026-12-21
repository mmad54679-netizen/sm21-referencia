// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 363415-363445

internal class PhoneAuthProviderInternal : IDisposable // TypeDefIndex: 6361
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Methods

	// RVA: 0x256195C Offset: 0x256195C VA: 0x256195C
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x25619C0 Offset: 0x25619C0 VA: 0x25619C0 Slot: 5
	public virtual void Dispose() { }

	// RVA: 0x25601A0 Offset: 0x25601A0 VA: 0x25601A0
	public Credential GetCredential(string verificationId, string verificationCode) { }

	// RVA: 0x255F7AC Offset: 0x255F7AC VA: 0x255F7AC
	internal static PhoneAuthProviderInternal GetInstance(FirebaseAuth auth) { }

	// RVA: 0x255FC44 Offset: 0x255FC44 VA: 0x255FC44
	internal IntPtr VerifyPhoneNumberInternal(string phone_number, uint auto_verify_time_out_ms, ForceResendingToken token, int callback_id) { }

	// RVA: 0x255FF54 Offset: 0x255FF54 VA: 0x255FF54
	internal void DestroyListenerImplInternal(IntPtr listener) { }

	// RVA: 0x255FA28 Offset: 0x255FA28 VA: 0x255FA28
	public static void SetCallbacks(PhoneAuthProviderInternal.VerificationCompletedDelegate completedCallback, PhoneAuthProviderInternal.VerificationFailedDelegate failedCallback, PhoneAuthProviderInternal.CodeSentDelegate sentCallback, PhoneAuthProviderInternal.TimeOutDelegate timeOutCallback) { }
}

// Namespace: 
