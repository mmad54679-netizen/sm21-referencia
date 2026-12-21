// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 364120-364177

public sealed class PhoneAuthProvider : IDisposable // TypeDefIndex: 6388
{
	// Fields
	private static int uidGenerator; // 0x0
	private static Dictionary<int, PhoneAuthProvider.PhoneAuthDelegates> authCallbacks; // 0x8
	private Dictionary<int, IntPtr> cppListeners; // 0x10
	private static PhoneAuthProviderInternal.VerificationCompletedDelegate verificationCompletedDelegate; // 0x10
	private static PhoneAuthProviderInternal.VerificationFailedDelegate verificationFailedDelegate; // 0x18
	private static PhoneAuthProviderInternal.CodeSentDelegate codeSentDelegate; // 0x20
	private static PhoneAuthProviderInternal.TimeOutDelegate timeOutDelegate; // 0x28
	private static bool callbacksInitialized; // 0x30
	private PhoneAuthProviderInternal InternalProvider; // 0x18
	private static Dictionary<FirebaseAuth, PhoneAuthProvider> CachedProviders; // 0x38

	// Methods

	// RVA: 0x255F64C Offset: 0x255F64C VA: 0x255F64C
	internal void .ctor(FirebaseAuth auth) { }

	// RVA: 0x255F898 Offset: 0x255F898 VA: 0x255F898
	private static int SaveCallbacks(PhoneAuthProvider.VerificationCompleted verificationCompleted, PhoneAuthProvider.VerificationFailed verificationFailed, PhoneAuthProvider.CodeSent codeSent, PhoneAuthProvider.CodeAutoRetrievalTimeOut timeOut) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E658 Offset: 0xE0E658 VA: 0xE0E658
	// RVA: 0x255F394 Offset: 0x255F394 VA: 0x255F394
	private static void VerificationCompletedHandler(int callbackId, IntPtr credential) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E6BC Offset: 0xE0E6BC VA: 0xE0E6BC
	// RVA: 0x255F440 Offset: 0x255F440 VA: 0x255F440
	private static void VerificationFailedHandler(int callbackId, string error) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E720 Offset: 0xE0E720 VA: 0xE0E720
	// RVA: 0x255F4EC Offset: 0x255F4EC VA: 0x255F4EC
	private static void CodeSentHandler(int callbackId, string verificationId, IntPtr token) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E784 Offset: 0xE0E784 VA: 0xE0E784
	// RVA: 0x255F5A0 Offset: 0x255F5A0 VA: 0x255F5A0
	private static void TimeOutHandler(int callbackId, string verificationId) { }

	// RVA: 0x255F6FC Offset: 0x255F6FC VA: 0x255F6FC
	private static void InitializeCallbacks() { }

	// RVA: 0x255FADC Offset: 0x255FADC VA: 0x255FADC
	public void VerifyPhoneNumber(string phoneNumber, uint autoVerifyTimeOutMs, ForceResendingToken forceResendingToken, PhoneAuthProvider.VerificationCompleted verificationCompleted, PhoneAuthProvider.VerificationFailed verificationFailed, PhoneAuthProvider.CodeSent codeSent, PhoneAuthProvider.CodeAutoRetrievalTimeOut codeAutoRetrievalTimeOut) { }

	// RVA: 0x255FD2C Offset: 0x255FD2C VA: 0x255FD2C Slot: 4
	public void Dispose() { }

	// RVA: 0x255FFF8 Offset: 0x255FFF8 VA: 0x255FFF8
	public static PhoneAuthProvider GetInstance(FirebaseAuth auth) { }

	// RVA: 0x2560188 Offset: 0x2560188 VA: 0x2560188
	public Credential GetCredential(string verificationId, string verificationCode) { }

	// RVA: 0x2560278 Offset: 0x2560278 VA: 0x2560278
	private static void .cctor() { }
}

// Namespace: 
