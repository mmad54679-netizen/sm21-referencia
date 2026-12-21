// namespace: System
// kind: class
// source: dump.cs lines 38289-38384

public sealed class Action<T1, T2, T3> : MulticastDelegate // TypeDefIndex: 145
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F6FD0 Offset: 0x23F6FD0 VA: 0x23F6FD0
	|-Action<Types.MultiplayerEvent, string, MultiplayerInvitation>..ctor
	|-Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch>..ctor
	|-Action<Int32Enum, object, object>..ctor
	|
	|-RVA: 0x23F6C3C Offset: 0x23F6C3C VA: 0x23F6C3C
	|-Action<bool, bool, int>..ctor
	|
	|-RVA: 0x23F733C Offset: 0x23F733C VA: 0x23F733C
	|-Action<object, bool, DebugScreenCapture>..ctor
	|
	|-RVA: 0x23F7970 Offset: 0x23F7970 VA: 0x23F7970
	|-Action<object, object, object>..ctor
	|-Action<ProductDefinition, GooglePurchase, GoogleBillingResult>..ctor
	|
	|-RVA: 0x23F7DCC Offset: 0x23F7DCC VA: 0x23F7DCC
	|-Action<object, object, Playable>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F6FE0 Offset: 0x23F6FE0 VA: 0x23F6FE0
	|-Action<Types.MultiplayerEvent, string, MultiplayerInvitation>.Invoke
	|-Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch>.Invoke
	|-Action<Int32Enum, object, object>.Invoke
	|
	|-RVA: 0x23F6C4C Offset: 0x23F6C4C VA: 0x23F6C4C
	|-Action<bool, bool, int>.Invoke
	|
	|-RVA: 0x23F734C Offset: 0x23F734C VA: 0x23F734C
	|-Action<object, bool, DebugScreenCapture>.Invoke
	|-Action<string, bool, DebugScreenCapture>.Invoke
	|
	|-RVA: 0x23F7980 Offset: 0x23F7980 VA: 0x23F7980
	|-Action<object, object, object>.Invoke
	|-Action<ProductDefinition, GooglePurchase, GoogleBillingResult>.Invoke
	|
	|-RVA: 0x23F7DDC Offset: 0x23F7DDC VA: 0x23F7DDC
	|-Action<object, object, Playable>.Invoke
	|-Action<TimelineClip, GameObject, Playable>.Invoke
	|-Action<TrackAsset, GameObject, Playable>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F6EF8 Offset: 0x23F6EF8 VA: 0x23F6EF8
	|-Action<bool, bool, int>.BeginInvoke
	|
	|-RVA: 0x23F7290 Offset: 0x23F7290 VA: 0x23F7290
	|-Action<Int32Enum, object, object>.BeginInvoke
	|
	|-RVA: 0x23F78A4 Offset: 0x23F78A4 VA: 0x23F78A4
	|-Action<object, bool, DebugScreenCapture>.BeginInvoke
	|
	|-RVA: 0x23F7D90 Offset: 0x23F7D90 VA: 0x23F7D90
	|-Action<object, object, object>.BeginInvoke
	|
	|-RVA: 0x23F8214 Offset: 0x23F8214 VA: 0x23F8214
	|-Action<object, object, Playable>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F6FC4 Offset: 0x23F6FC4 VA: 0x23F6FC4
	|-Action<bool, bool, int>.EndInvoke
	|
	|-RVA: 0x23F7330 Offset: 0x23F7330 VA: 0x23F7330
	|-Action<Int32Enum, object, object>.EndInvoke
	|
	|-RVA: 0x23F7964 Offset: 0x23F7964 VA: 0x23F7964
	|-Action<object, bool, DebugScreenCapture>.EndInvoke
	|
	|-RVA: 0x23F7DC0 Offset: 0x23F7DC0 VA: 0x23F7DC0
	|-Action<object, object, object>.EndInvoke
	|
	|-RVA: 0x23F82B4 Offset: 0x23F82B4 VA: 0x23F82B4
	|-Action<object, object, Playable>.EndInvoke
	*/
}

// Namespace: System
[TypeForwardedFromAttribute] // RVA: 0xD8D5D8 Offset: 0xD8D5D8 VA: 0xD8D5D8
