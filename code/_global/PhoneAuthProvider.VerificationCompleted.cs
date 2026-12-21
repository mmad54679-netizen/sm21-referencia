// namespace: (global)
// kind: class
// source: dump.cs lines 364178-364195

public sealed class PhoneAuthProvider.VerificationCompleted : MulticastDelegate // TypeDefIndex: 6389
{
	// Methods

	// RVA: 0x25618DC Offset: 0x25618DC VA: 0x25618DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2560FF0 Offset: 0x2560FF0 VA: 0x2560FF0 Slot: 12
	public virtual void Invoke(Credential credential) { }

	// RVA: 0x25618EC Offset: 0x25618EC VA: 0x25618EC Slot: 13
	public virtual IAsyncResult BeginInvoke(Credential credential, AsyncCallback callback, object object) { }

	// RVA: 0x2561910 Offset: 0x2561910 VA: 0x2561910 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
