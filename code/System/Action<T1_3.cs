// namespace: System
// kind: class
// source: dump.cs lines 38385-38439

public sealed class Action<T1, T2, T3, T4> : MulticastDelegate // TypeDefIndex: 146
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F82C0 Offset: 0x23F82C0 VA: 0x23F82C0
	|-Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool>..ctor
	|-Action<object, object, object, bool>..ctor
	|
	|-RVA: 0x23F87C8 Offset: 0x23F87C8 VA: 0x23F87C8
	|-Action<object, object, object, object>..ctor
	|-Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F82D0 Offset: 0x23F82D0 VA: 0x23F82D0
	|-Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool>.Invoke
	|-Action<object, object, object, bool>.Invoke
	|
	|-RVA: 0x23F87D8 Offset: 0x23F87D8 VA: 0x23F87D8
	|-Action<object, object, object, object>.Invoke
	|-Action<ProductDefinition, GooglePurchase, GoogleBillingResult, string>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F8708 Offset: 0x23F8708 VA: 0x23F8708
	|-Action<object, object, object, bool>.BeginInvoke
	|
	|-RVA: 0x23F8C10 Offset: 0x23F8C10 VA: 0x23F8C10
	|-Action<object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F87BC Offset: 0x23F87BC VA: 0x23F87BC
	|-Action<object, object, object, bool>.EndInvoke
	|
	|-RVA: 0x23F8C44 Offset: 0x23F8C44 VA: 0x23F8C44
	|-Action<object, object, object, object>.EndInvoke
	*/
}

// Namespace: System
[TypeForwardedFromAttribute] // RVA: 0xD8D610 Offset: 0xD8D610 VA: 0xD8D610
