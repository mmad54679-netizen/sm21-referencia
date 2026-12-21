// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91245-91298

internal abstract class ServerIdentity : Identity // TypeDefIndex: 1186
{
	// Fields
	protected Type _objectType; // 0x48
	protected MarshalByRefObject _serverObject; // 0x50
	protected IMessageSink _serverSink; // 0x58
	protected Context _context; // 0x60
	protected Lease _lease; // 0x68

	// Properties
	public Type ObjectType { get; }
	public Lease Lease { get; }
	public Context Context { get; set; }

	// Methods

	// RVA: 0x1EE95AC Offset: 0x1EE95AC VA: 0x1EE95AC
	public void .ctor(string objectUri, Context context, Type objectType) { }

	// RVA: 0x1EE95E8 Offset: 0x1EE95E8 VA: 0x1EE95E8
	public Type get_ObjectType() { }

	// RVA: 0x1EE7C98 Offset: 0x1EE7C98 VA: 0x1EE7C98
	public void StartTrackingLifetime(ILease lease) { }

	// RVA: 0x1EE95F0 Offset: 0x1EE95F0 VA: 0x1EE95F0 Slot: 5
	public virtual void OnLifetimeExpired() { }

	// RVA: 0x1EE9680 Offset: 0x1EE9680 VA: 0x1EE9680 Slot: 4
	public override ObjRef CreateObjRef(Type requestedType) { }

	// RVA: 0x1EE9024 Offset: 0x1EE9024 VA: 0x1EE9024
	public void AttachServerObject(MarshalByRefObject serverObject, Context context) { }

	// RVA: 0x1EE9808 Offset: 0x1EE9808 VA: 0x1EE9808
	public Lease get_Lease() { }

	// RVA: 0x1EE9810 Offset: 0x1EE9810 VA: 0x1EE9810
	public Context get_Context() { }

	// RVA: 0x1EE9818 Offset: 0x1EE9818 VA: 0x1EE9818
	public void set_Context(Context value) { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract IMessage SyncObjectProcessMessage(IMessage msg);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink);

	// RVA: 0x1EE95F4 Offset: 0x1EE95F4 VA: 0x1EE95F4
	protected void DisposeServerObject() { }
}

// Namespace: System.Runtime.Remoting
