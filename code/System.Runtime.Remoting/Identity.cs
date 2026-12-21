// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 90640-90705

internal abstract class Identity // TypeDefIndex: 1174
{
	// Fields
	protected string _objectUri; // 0x10
	protected IMessageSink _channelSink; // 0x18
	protected IMessageSink _envoySink; // 0x20
	private DynamicPropertyCollection _clientDynamicProperties; // 0x28
	private DynamicPropertyCollection _serverDynamicProperties; // 0x30
	protected ObjRef _objRef; // 0x38
	private bool _disposed; // 0x40

	// Properties
	public IMessageSink ChannelSink { get; set; }
	public IMessageSink EnvoySink { get; }
	public string ObjectUri { get; set; }
	public bool IsConnected { get; }
	public bool Disposed { get; set; }
	public DynamicPropertyCollection ClientDynamicProperties { get; }
	public bool HasServerDynamicSinks { get; }

	// Methods

	// RVA: 0x19FE380 Offset: 0x19FE380 VA: 0x19FE380
	public void .ctor(string objectUri) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract ObjRef CreateObjRef(Type requestedType);

	// RVA: 0x1A04594 Offset: 0x1A04594 VA: 0x1A04594
	public IMessageSink get_ChannelSink() { }

	// RVA: 0x1A0459C Offset: 0x1A0459C VA: 0x1A0459C
	public void set_ChannelSink(IMessageSink value) { }

	// RVA: 0x1A045A4 Offset: 0x1A045A4 VA: 0x1A045A4
	public IMessageSink get_EnvoySink() { }

	// RVA: 0x1A045AC Offset: 0x1A045AC VA: 0x1A045AC
	public string get_ObjectUri() { }

	// RVA: 0x1A045B4 Offset: 0x1A045B4 VA: 0x1A045B4
	public void set_ObjectUri(string value) { }

	// RVA: 0x1A045BC Offset: 0x1A045BC VA: 0x1A045BC
	public bool get_IsConnected() { }

	// RVA: 0x1A045CC Offset: 0x1A045CC VA: 0x1A045CC
	public bool get_Disposed() { }

	// RVA: 0x1A045D4 Offset: 0x1A045D4 VA: 0x1A045D4
	public void set_Disposed(bool value) { }

	// RVA: 0x1A02374 Offset: 0x1A02374 VA: 0x1A02374
	public DynamicPropertyCollection get_ClientDynamicProperties() { }

	// RVA: 0x1A045E0 Offset: 0x1A045E0 VA: 0x1A045E0
	public bool get_HasServerDynamicSinks() { }

	// RVA: 0x1A04624 Offset: 0x1A04624 VA: 0x1A04624
	public void NotifyClientDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	// RVA: 0x1A046B8 Offset: 0x1A046B8 VA: 0x1A046B8
	public void NotifyServerDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }
}

// Namespace: System.Runtime.Remoting
