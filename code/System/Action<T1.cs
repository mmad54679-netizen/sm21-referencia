// namespace: System
// kind: class
// source: dump.cs lines 37934-38288

public sealed class Action<T1, T2> : MulticastDelegate // TypeDefIndex: 144
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F302C Offset: 0x23F302C VA: 0x23F302C
	|-Action<IInternalUse, bool>..ctor
	|-Action<Invitation, bool>..ctor
	|-Action<TurnBasedMatch, bool>..ctor
	|-Action<object, bool>..ctor
	|
	|-RVA: 0x23F267C Offset: 0x23F267C VA: 0x23F267C
	|-Action<CommonStatusCodes, PlayerStats>..ctor
	|-Action<ResponseStatus, List<Player>>..ctor
	|-Action<SavedGameRequestStatus, ISavedGameMetadata>..ctor
	|-Action<UIStatus, TurnBasedMatch>..ctor
	|-Action<Int32Enum, object>..ctor
	|
	|-RVA: 0x23F4354 Offset: 0x23F4354 VA: 0x23F4354
	|-Action<MultiplayerParticipant, NativeTurnBasedMatch>..ctor
	|-Action<NativeRealTimeRoom, MultiplayerParticipant>..ctor
	|-Action<byte[], byte[]>..ctor
	|-Action<LightCompiler, Expression>..ctor
	|-Action<object, object>..ctor
	|-Action<string, IDataItem>..ctor
	|-Action<string, IronSourceError>..ctor
	|-Action<Task, object>..ctor
	|-Action<AndroidJavaObject, AndroidJavaObject>..ctor
	|-Action<GooglePurchase, string>..ctor
	|
	|-RVA: 0x23F12AC Offset: 0x23F12AC VA: 0x23F12AC
	|-Action<bool, int>..ctor
	|
	|-RVA: 0x23F1604 Offset: 0x23F1604 VA: 0x23F1604
	|-Action<bool, Int32Enum>..ctor
	|-Action<bool, InitializationFailureReason>..ctor
	|-Action<bool, PurchaseFailureReason>..ctor
	|
	|-RVA: 0x23F195C Offset: 0x23F195C VA: 0x23F195C
	|-Action<bool, object>..ctor
	|-Action<bool, string>..ctor
	|
	|-RVA: 0x23F1FEC Offset: 0x23F1FEC VA: 0x23F1FEC
	|-Action<int, PlayerStats>..ctor
	|-Action<int, object>..ctor
	|-Action<int, string>..ctor
	|
	|-RVA: 0x23F1CA0 Offset: 0x23F1CA0 VA: 0x23F1CA0
	|-Action<int, bool>..ctor
	|
	|-RVA: 0x23F231C Offset: 0x23F231C VA: 0x23F231C
	|-Action<Int32Enum, bool>..ctor
	|
	|-RVA: 0x23F2D00 Offset: 0x23F2D00 VA: 0x23F2D00
	|-Action<long, NativeConnectionRequest>..ctor
	|-Action<long, NativeConnectionResponse>..ctor
	|-Action<long, NativeEndpointDetails>..ctor
	|-Action<long, NativeStartAdvertisingResult>..ctor
	|-Action<long, object>..ctor
	|-Action<long, string>..ctor
	|
	|-RVA: 0x23F29C0 Offset: 0x23F29C0 VA: 0x23F29C0
	|-Action<long, IntPtr>..ctor
	|
	|-RVA: 0x23F3510 Offset: 0x23F3510 VA: 0x23F3510
	|-Action<object, int>..ctor
	|
	|-RVA: 0x23F39D4 Offset: 0x23F39D4 VA: 0x23F39D4
	|-Action<object, Int32Enum>..ctor
	|
	|-RVA: 0x23F3E98 Offset: 0x23F3E98 VA: 0x23F3E98
	|-Action<object, IntPtr>..ctor
	|
	|-RVA: 0x23F4788 Offset: 0x23F4788 VA: 0x23F4788
	|-Action<object, float>..ctor
	|
	|-RVA: 0x23F4C40 Offset: 0x23F4C40 VA: 0x23F4C40
	|-Action<object, uint>..ctor
	|
	|-RVA: 0x23F5104 Offset: 0x23F5104 VA: 0x23F5104
	|-Action<object, Color>..ctor
	|
	|-RVA: 0x23F5634 Offset: 0x23F5634 VA: 0x23F5634
	|-Action<object, Vector2>..ctor
	|
	|-RVA: 0x23F5AF4 Offset: 0x23F5AF4 VA: 0x23F5AF4
	|-Action<object, Vector3>..ctor
	|
	|-RVA: 0x23F5FF0 Offset: 0x23F5FF0 VA: 0x23F5FF0
	|-Action<object, Vector4>..ctor
	|
	|-RVA: 0x23F6520 Offset: 0x23F6520 VA: 0x23F6520
	|-Action<RenderTargetIdentifier, object>..ctor
	|
	|-RVA: 0x23F6908 Offset: 0x23F6908 VA: 0x23F6908
	|-Action<ScriptableRenderContext, object>..ctor
	|-Action<ScriptableRenderContext, Camera>..ctor
	|-Action<ScriptableRenderContext, Camera[]>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T1 arg1, T2 arg2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F303C Offset: 0x23F303C VA: 0x23F303C
	|-Action<IInternalUse, bool>.Invoke
	|-Action<Invitation, bool>.Invoke
	|-Action<TurnBasedMatch, bool>.Invoke
	|-Action<object, bool>.Invoke
	|-Action<string, bool>.Invoke
	|
	|-RVA: 0x23F268C Offset: 0x23F268C VA: 0x23F268C
	|-Action<CommonStatusCodes, PlayerStats>.Invoke
	|-Action<ResponseStatus, IEvent>.Invoke
	|-Action<ResponseStatus, VideoCapabilities>.Invoke
	|-Action<ResponseStatus, VideoCaptureState>.Invoke
	|-Action<ResponseStatus, List<IEvent>>.Invoke
	|-Action<ResponseStatus, List<Player>>.Invoke
	|-Action<SavedGameRequestStatus, ISavedGameMetadata>.Invoke
	|-Action<SavedGameRequestStatus, byte[]>.Invoke
	|-Action<SavedGameRequestStatus, List<ISavedGameMetadata>>.Invoke
	|-Action<SelectUIStatus, ISavedGameMetadata>.Invoke
	|-Action<UIStatus, TurnBasedMatch>.Invoke
	|-Action<Int32Enum, object>.Invoke
	|
	|-RVA: 0x23F232C Offset: 0x23F232C VA: 0x23F232C
	|-Action<ResponseStatus, bool>.Invoke
	|-Action<Int32Enum, bool>.Invoke
	|
	|-RVA: 0x23F4364 Offset: 0x23F4364 VA: 0x23F4364
	|-Action<MultiplayerParticipant, NativeTurnBasedMatch>.Invoke
	|-Action<NativeRealTimeRoom, MultiplayerParticipant>.Invoke
	|-Action<byte[], byte[]>.Invoke
	|-Action<object, object>.Invoke
	|-Action<string, IDataItem>.Invoke
	|-Action<string, IronSourceError>.Invoke
	|-Action<string, Action<SpriteAtlas>>.Invoke
	|-Action<Task, object>.Invoke
	|-Action<AndroidJavaObject, AndroidJavaObject>.Invoke
	|-Action<GooglePurchase, string>.Invoke
	|
	|-RVA: 0x23F196C Offset: 0x23F196C VA: 0x23F196C
	|-Action<bool, TurnBasedMatch>.Invoke
	|-Action<bool, object>.Invoke
	|-Action<bool, string>.Invoke
	|
	|-RVA: 0x23F12BC Offset: 0x23F12BC VA: 0x23F12BC
	|-Action<bool, int>.Invoke
	|
	|-RVA: 0x23F1614 Offset: 0x23F1614 VA: 0x23F1614
	|-Action<bool, Int32Enum>.Invoke
	|-Action<bool, InitializationFailureReason>.Invoke
	|-Action<bool, PurchaseFailureReason>.Invoke
	|
	|-RVA: 0x23F1FFC Offset: 0x23F1FFC VA: 0x23F1FFC
	|-Action<int, PlayerStats>.Invoke
	|-Action<int, object>.Invoke
	|-Action<int, string>.Invoke
	|
	|-RVA: 0x23F1CB0 Offset: 0x23F1CB0 VA: 0x23F1CB0
	|-Action<int, bool>.Invoke
	|
	|-RVA: 0x23F29D0 Offset: 0x23F29D0 VA: 0x23F29D0
	|-Action<long, IntPtr>.Invoke
	|
	|-RVA: 0x23F2D10 Offset: 0x23F2D10 VA: 0x23F2D10
	|-Action<long, object>.Invoke
	|-Action<long, string>.Invoke
	|
	|-RVA: 0x23F3520 Offset: 0x23F3520 VA: 0x23F3520
	|-Action<object, int>.Invoke
	|
	|-RVA: 0x23F39E4 Offset: 0x23F39E4 VA: 0x23F39E4
	|-Action<object, Int32Enum>.Invoke
	|-Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent>.Invoke
	|
	|-RVA: 0x23F3EA8 Offset: 0x23F3EA8 VA: 0x23F3EA8
	|-Action<object, IntPtr>.Invoke
	|
	|-RVA: 0x23F4798 Offset: 0x23F4798 VA: 0x23F4798
	|-Action<object, float>.Invoke
	|
	|-RVA: 0x23F4C50 Offset: 0x23F4C50 VA: 0x23F4C50
	|-Action<object, uint>.Invoke
	|
	|-RVA: 0x23F5114 Offset: 0x23F5114 VA: 0x23F5114
	|-Action<object, Color>.Invoke
	|
	|-RVA: 0x23F5644 Offset: 0x23F5644 VA: 0x23F5644
	|-Action<object, Vector2>.Invoke
	|
	|-RVA: 0x23F5B04 Offset: 0x23F5B04 VA: 0x23F5B04
	|-Action<object, Vector3>.Invoke
	|
	|-RVA: 0x23F6000 Offset: 0x23F6000 VA: 0x23F6000
	|-Action<object, Vector4>.Invoke
	|
	|-RVA: 0x23F6530 Offset: 0x23F6530 VA: 0x23F6530
	|-Action<RenderTargetIdentifier, object>.Invoke
	|-Action<RenderTargetIdentifier, CommandBuffer>.Invoke
	|
	|-RVA: 0x23F6918 Offset: 0x23F6918 VA: 0x23F6918
	|-Action<ScriptableRenderContext, object>.Invoke
	|-Action<ScriptableRenderContext, Camera>.Invoke
	|-Action<ScriptableRenderContext, Camera[]>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F1548 Offset: 0x23F1548 VA: 0x23F1548
	|-Action<bool, int>.BeginInvoke
	|
	|-RVA: 0x23F18A0 Offset: 0x23F18A0 VA: 0x23F18A0
	|-Action<bool, Int32Enum>.BeginInvoke
	|
	|-RVA: 0x23F1BF8 Offset: 0x23F1BF8 VA: 0x23F1BF8
	|-Action<bool, object>.BeginInvoke
	|
	|-RVA: 0x23F1F30 Offset: 0x23F1F30 VA: 0x23F1F30
	|-Action<int, bool>.BeginInvoke
	|
	|-RVA: 0x23F2278 Offset: 0x23F2278 VA: 0x23F2278
	|-Action<int, object>.BeginInvoke
	|
	|-RVA: 0x23F25C0 Offset: 0x23F25C0 VA: 0x23F25C0
	|-Action<Int32Enum, bool>.BeginInvoke
	|
	|-RVA: 0x23F291C Offset: 0x23F291C VA: 0x23F291C
	|-Action<Int32Enum, object>.BeginInvoke
	|
	|-RVA: 0x23F2C4C Offset: 0x23F2C4C VA: 0x23F2C4C
	|-Action<long, IntPtr>.BeginInvoke
	|
	|-RVA: 0x23F2F8C Offset: 0x23F2F8C VA: 0x23F2F8C
	|-Action<long, object>.BeginInvoke
	|
	|-RVA: 0x23F3464 Offset: 0x23F3464 VA: 0x23F3464
	|-Action<object, bool>.BeginInvoke
	|
	|-RVA: 0x23F392C Offset: 0x23F392C VA: 0x23F392C
	|-Action<object, int>.BeginInvoke
	|
	|-RVA: 0x23F3DF0 Offset: 0x23F3DF0 VA: 0x23F3DF0
	|-Action<object, Int32Enum>.BeginInvoke
	|
	|-RVA: 0x23F42B0 Offset: 0x23F42B0 VA: 0x23F42B0
	|-Action<object, IntPtr>.BeginInvoke
	|
	|-RVA: 0x23F474C Offset: 0x23F474C VA: 0x23F474C
	|-Action<object, object>.BeginInvoke
	|
	|-RVA: 0x23F4B98 Offset: 0x23F4B98 VA: 0x23F4B98
	|-Action<object, float>.BeginInvoke
	|
	|-RVA: 0x23F505C Offset: 0x23F505C VA: 0x23F505C
	|-Action<object, uint>.BeginInvoke
	|
	|-RVA: 0x23F5588 Offset: 0x23F5588 VA: 0x23F5588
	|-Action<object, Color>.BeginInvoke
	|
	|-RVA: 0x23F5A4C Offset: 0x23F5A4C VA: 0x23F5A4C
	|-Action<object, Vector2>.BeginInvoke
	|
	|-RVA: 0x23F5F44 Offset: 0x23F5F44 VA: 0x23F5F44
	|-Action<object, Vector3>.BeginInvoke
	|
	|-RVA: 0x23F6474 Offset: 0x23F6474 VA: 0x23F6474
	|-Action<object, Vector4>.BeginInvoke
	|
	|-RVA: 0x23F6864 Offset: 0x23F6864 VA: 0x23F6864
	|-Action<RenderTargetIdentifier, object>.BeginInvoke
	|
	|-RVA: 0x23F6B9C Offset: 0x23F6B9C VA: 0x23F6B9C
	|-Action<ScriptableRenderContext, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F15F8 Offset: 0x23F15F8 VA: 0x23F15F8
	|-Action<bool, int>.EndInvoke
	|
	|-RVA: 0x23F1950 Offset: 0x23F1950 VA: 0x23F1950
	|-Action<bool, Int32Enum>.EndInvoke
	|
	|-RVA: 0x23F1C94 Offset: 0x23F1C94 VA: 0x23F1C94
	|-Action<bool, object>.EndInvoke
	|
	|-RVA: 0x23F1FE0 Offset: 0x23F1FE0 VA: 0x23F1FE0
	|-Action<int, bool>.EndInvoke
	|
	|-RVA: 0x23F2310 Offset: 0x23F2310 VA: 0x23F2310
	|-Action<int, object>.EndInvoke
	|
	|-RVA: 0x23F2670 Offset: 0x23F2670 VA: 0x23F2670
	|-Action<Int32Enum, bool>.EndInvoke
	|
	|-RVA: 0x23F29B4 Offset: 0x23F29B4 VA: 0x23F29B4
	|-Action<Int32Enum, object>.EndInvoke
	|
	|-RVA: 0x23F2CF4 Offset: 0x23F2CF4 VA: 0x23F2CF4
	|-Action<long, IntPtr>.EndInvoke
	|
	|-RVA: 0x23F3020 Offset: 0x23F3020 VA: 0x23F3020
	|-Action<long, object>.EndInvoke
	|
	|-RVA: 0x23F3504 Offset: 0x23F3504 VA: 0x23F3504
	|-Action<object, bool>.EndInvoke
	|
	|-RVA: 0x23F39C8 Offset: 0x23F39C8 VA: 0x23F39C8
	|-Action<object, int>.EndInvoke
	|
	|-RVA: 0x23F3E8C Offset: 0x23F3E8C VA: 0x23F3E8C
	|-Action<object, Int32Enum>.EndInvoke
	|
	|-RVA: 0x23F4348 Offset: 0x23F4348 VA: 0x23F4348
	|-Action<object, IntPtr>.EndInvoke
	|
	|-RVA: 0x23F477C Offset: 0x23F477C VA: 0x23F477C
	|-Action<object, object>.EndInvoke
	|
	|-RVA: 0x23F4C34 Offset: 0x23F4C34 VA: 0x23F4C34
	|-Action<object, float>.EndInvoke
	|
	|-RVA: 0x23F50F8 Offset: 0x23F50F8 VA: 0x23F50F8
	|-Action<object, uint>.EndInvoke
	|
	|-RVA: 0x23F5628 Offset: 0x23F5628 VA: 0x23F5628
	|-Action<object, Color>.EndInvoke
	|
	|-RVA: 0x23F5AE8 Offset: 0x23F5AE8 VA: 0x23F5AE8
	|-Action<object, Vector2>.EndInvoke
	|
	|-RVA: 0x23F5FE4 Offset: 0x23F5FE4 VA: 0x23F5FE4
	|-Action<object, Vector3>.EndInvoke
	|
	|-RVA: 0x23F6514 Offset: 0x23F6514 VA: 0x23F6514
	|-Action<object, Vector4>.EndInvoke
	|
	|-RVA: 0x23F68FC Offset: 0x23F68FC VA: 0x23F68FC
	|-Action<RenderTargetIdentifier, object>.EndInvoke
	|
	|-RVA: 0x23F6C30 Offset: 0x23F6C30 VA: 0x23F6C30
	|-Action<ScriptableRenderContext, object>.EndInvoke
	*/
}

// Namespace: System
[TypeForwardedFromAttribute] // RVA: 0xD8D5A0 Offset: 0xD8D5A0 VA: 0xD8D5A0
