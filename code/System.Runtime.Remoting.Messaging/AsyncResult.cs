// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93195-93302

public class AsyncResult : IAsyncResult, IMessageSink, IThreadPoolWorkItem // TypeDefIndex: 1264
{
	// Fields
	private object async_state; // 0x10
	private WaitHandle handle; // 0x18
	private object async_delegate; // 0x20
	private IntPtr data; // 0x28
	private object object_data; // 0x30
	private bool sync_completed; // 0x38
	private bool completed; // 0x39
	private bool endinvoke_called; // 0x3A
	private object async_callback; // 0x40
	private ExecutionContext current; // 0x48
	private ExecutionContext original; // 0x50
	private long add_time; // 0x58
	private MonoMethodMessage call_message; // 0x60
	private IMessageCtrl message_ctrl; // 0x68
	private IMessage reply_message; // 0x70
	private WaitCallback orig_cb; // 0x78
	internal static ContextCallback ccb; // 0x0

	// Properties
	public virtual object AsyncState { get; }
	public virtual WaitHandle AsyncWaitHandle { get; }
	public virtual bool CompletedSynchronously { get; }
	public virtual bool IsCompleted { get; }
	public bool EndInvokeCalled { get; set; }
	public virtual object AsyncDelegate { get; }
	public IMessageSink NextSink { get; }
	internal MonoMethodMessage CallMessage { get; set; }

	// Methods

	// RVA: 0x1A06AC4 Offset: 0x1A06AC4 VA: 0x1A06AC4
	internal void .ctor() { }

	// RVA: 0x1A06ACC Offset: 0x1A06ACC VA: 0x1A06ACC
	internal void .ctor(WaitCallback cb, object state, bool capture_context) { }

	// RVA: 0x1A06BAC Offset: 0x1A06BAC VA: 0x1A06BAC
	private static void WaitCallback_Context(object state) { }

	// RVA: 0x1A06C40 Offset: 0x1A06C40 VA: 0x1A06C40 Slot: 12
	public virtual object get_AsyncState() { }

	// RVA: 0x1A06C48 Offset: 0x1A06C48 VA: 0x1A06C48 Slot: 13
	public virtual WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x1A06D30 Offset: 0x1A06D30 VA: 0x1A06D30 Slot: 14
	public virtual bool get_CompletedSynchronously() { }

	// RVA: 0x1A06D38 Offset: 0x1A06D38 VA: 0x1A06D38 Slot: 15
	public virtual bool get_IsCompleted() { }

	// RVA: 0x1A06D40 Offset: 0x1A06D40 VA: 0x1A06D40
	public bool get_EndInvokeCalled() { }

	// RVA: 0x1A06D48 Offset: 0x1A06D48 VA: 0x1A06D48
	public void set_EndInvokeCalled(bool value) { }

	// RVA: 0x1A06D54 Offset: 0x1A06D54 VA: 0x1A06D54 Slot: 16
	public virtual object get_AsyncDelegate() { }

	// RVA: 0x1A06D5C Offset: 0x1A06D5C VA: 0x1A06D5C Slot: 17
	public IMessageSink get_NextSink() { }

	// RVA: 0x1A06D64 Offset: 0x1A06D64 VA: 0x1A06D64 Slot: 18
	public virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x1A06DC4 Offset: 0x1A06DC4 VA: 0x1A06DC4 Slot: 19
	public virtual IMessage GetReplyMessage() { }

	// RVA: 0x1A06DCC Offset: 0x1A06DCC VA: 0x1A06DCC Slot: 20
	public virtual void SetMessageCtrl(IMessageCtrl mc) { }

	// RVA: 0x1A06DD4 Offset: 0x1A06DD4 VA: 0x1A06DD4
	internal void SetCompletedSynchronously(bool completed) { }

	// RVA: 0x1A06DE0 Offset: 0x1A06DE0 VA: 0x1A06DE0
	internal IMessage EndInvoke() { }

	// RVA: 0x1A06EDC Offset: 0x1A06EDC VA: 0x1A06EDC Slot: 21
	public virtual IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1A07014 Offset: 0x1A07014 VA: 0x1A07014
	internal MonoMethodMessage get_CallMessage() { }

	// RVA: 0x1A0701C Offset: 0x1A0701C VA: 0x1A0701C
	internal void set_CallMessage(MonoMethodMessage value) { }

	// RVA: 0x1A07024 Offset: 0x1A07024 VA: 0x1A07024 Slot: 10
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x1A0702C Offset: 0x1A0702C VA: 0x1A0702C Slot: 11
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x1A07028 Offset: 0x1A07028 VA: 0x1A07028
	internal object Invoke() { }

	// RVA: 0x1A07030 Offset: 0x1A07030 VA: 0x1A07030
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9AAF8 Offset: 0xD9AAF8 VA: 0xD9AAF8
	// RVA: 0x1A070AC Offset: 0x1A070AC VA: 0x1A070AC
	private void <.ctor>b__17_0(object <p0>) { }
}

// Namespace: System.Runtime.Remoting.Messaging
