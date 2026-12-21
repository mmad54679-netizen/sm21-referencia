// namespace: System
// kind: class
// source: dump.cs lines 47824-47882

public sealed class EventHandler<TEventArgs> : MulticastDelegate // TypeDefIndex: 217
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4AAC Offset: 0x28A4AAC VA: 0x28A4AAC
	|-EventHandler<ChartDataSourceBase.DataValueChangedEventArgs>..ctor
	|-EventHandler<ReceivedDynamicLinkEventArgs>..ctor
	|-EventHandler<MessageReceivedEventArgs>..ctor
	|-EventHandler<TokenReceivedEventArgs>..ctor
	|-EventHandler<FirebaseHandler.ApplicationFocusChangedEventArgs>..ctor
	|-EventHandler<ErrorEventArgs>..ctor
	|-EventHandler<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(object sender, TEventArgs e) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4ABC Offset: 0x28A4ABC VA: 0x28A4ABC
	|-EventHandler<ChartDataSourceBase.DataValueChangedEventArgs>.Invoke
	|-EventHandler<ReceivedDynamicLinkEventArgs>.Invoke
	|-EventHandler<MessageReceivedEventArgs>.Invoke
	|-EventHandler<TokenReceivedEventArgs>.Invoke
	|-EventHandler<FirebaseHandler.ApplicationFocusChangedEventArgs>.Invoke
	|-EventHandler<ErrorEventArgs>.Invoke
	|-EventHandler<EventArgs>.Invoke
	|-EventHandler<SocketAsyncEventArgs>.Invoke
	|-EventHandler<object>.Invoke
	|-EventHandler<SafeSerializationEventArgs>.Invoke
	|-EventHandler<UnobservedTaskExceptionEventArgs>.Invoke
	|-EventHandler<XObjectChangeEventArgs>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, TEventArgs e, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4EA4 Offset: 0x28A4EA4 VA: 0x28A4EA4
	|-EventHandler<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4ED4 Offset: 0x28A4ED4 VA: 0x28A4ED4
	|-EventHandler<object>.EndInvoke
	*/
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DB58 Offset: 0xD8DB58 VA: 0xD8DB58
[ComDefaultInterfaceAttribute] // RVA: 0xD8DB58 Offset: 0xD8DB58 VA: 0xD8DB58
[ClassInterfaceAttribute] // RVA: 0xD8DB58 Offset: 0xD8DB58 VA: 0xD8DB58
[Serializable]
