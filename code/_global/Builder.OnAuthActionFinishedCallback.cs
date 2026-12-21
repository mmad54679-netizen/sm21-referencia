// namespace: (global)
// kind: class
// source: dump.cs lines 565184-565201

internal sealed class Builder.OnAuthActionFinishedCallback : MulticastDelegate // TypeDefIndex: 11314
{
	// Methods

	// RVA: 0x287C720 Offset: 0x287C720 VA: 0x287C720
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287C730 Offset: 0x287C730 VA: 0x287C730 Slot: 12
	public virtual void Invoke(Types.AuthOperation arg0, CommonErrorStatus.AuthStatus arg1, IntPtr arg2) { }

	// RVA: 0x287C9E0 Offset: 0x287C9E0 VA: 0x287C9E0 Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.AuthOperation arg0, CommonErrorStatus.AuthStatus arg1, IntPtr arg2, AsyncCallback callback, object object) { }

	// RVA: 0x287CAAC Offset: 0x287CAAC VA: 0x287CAAC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
