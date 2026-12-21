// namespace: (global)
// kind: class
// source: dump.cs lines 364214-364231

public sealed class PhoneAuthProvider.CodeSent : MulticastDelegate // TypeDefIndex: 6391
{
	// Methods

	// RVA: 0x2561890 Offset: 0x2561890 VA: 0x2561890
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x25605C0 Offset: 0x25605C0 VA: 0x25605C0 Slot: 12
	public virtual void Invoke(string verificationId, ForceResendingToken forceResendingToken) { }

	// RVA: 0x25618A0 Offset: 0x25618A0 VA: 0x25618A0 Slot: 13
	public virtual IAsyncResult BeginInvoke(string verificationId, ForceResendingToken forceResendingToken, AsyncCallback callback, object object) { }

	// RVA: 0x25618D0 Offset: 0x25618D0 VA: 0x25618D0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
