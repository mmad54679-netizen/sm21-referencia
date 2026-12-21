// namespace: System.Runtime.Remoting.Contexts
// kind: class
// source: dump.cs lines 92006-92148

public class Context // TypeDefIndex: 1212
{
	// Fields
	private int domain_id; // 0x10
	private int context_id; // 0x14
	private UIntPtr static_data; // 0x18
	private UIntPtr data; // 0x20
	[ContextStaticAttribute] // RVA: 0xD96FD8 Offset: 0xD96FD8 VA: 0xD96FD8
	private static object[] local_slots; // 0x0
	private static IMessageSink default_server_context_sink; // 0x8
	private IMessageSink server_context_sink_chain; // 0x28
	private IMessageSink client_context_sink_chain; // 0x30
	private List<IContextProperty> context_properties; // 0x38
	private static int global_count; // 0x10
	private LocalDataStoreHolder _localDataStore; // 0x40
	private static LocalDataStoreMgr _localDataStoreMgr; // 0x18
	private static DynamicPropertyCollection global_dynamic_properties; // 0x20
	private DynamicPropertyCollection context_dynamic_properties; // 0x48
	private ContextCallbackObject callback_object; // 0x50

	// Properties
	public static Context DefaultContext { get; }
	public virtual int ContextID { get; }
	public virtual IContextProperty[] ContextProperties { get; }
	internal bool IsDefaultContext { get; }
	internal bool NeedsContextSink { get; }
	internal static bool HasGlobalDynamicSinks { get; }
	internal bool HasDynamicSinks { get; }
	internal bool HasExitSinks { get; }
	private LocalDataStore MyLocalStore { get; }

	// Methods

	// RVA: 0x1A01990 Offset: 0x1A01990 VA: 0x1A01990
	private static void RegisterContext(Context ctx) { }

	// RVA: 0x1A01994 Offset: 0x1A01994 VA: 0x1A01994
	private static void ReleaseContext(Context ctx) { }

	// RVA: 0x1A01998 Offset: 0x1A01998 VA: 0x1A01998
	public void .ctor() { }

	// RVA: 0x1A01A2C Offset: 0x1A01A2C VA: 0x1A01A2C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1A01ADC Offset: 0x1A01ADC VA: 0x1A01ADC
	public static Context get_DefaultContext() { }

	// RVA: 0x1A01AE4 Offset: 0x1A01AE4 VA: 0x1A01AE4 Slot: 4
	public virtual int get_ContextID() { }

	// RVA: 0x1A01AEC Offset: 0x1A01AEC VA: 0x1A01AEC Slot: 5
	public virtual IContextProperty[] get_ContextProperties() { }

	// RVA: 0x1A01B5C Offset: 0x1A01B5C VA: 0x1A01B5C
	internal bool get_IsDefaultContext() { }

	// RVA: 0x1A01B6C Offset: 0x1A01B6C VA: 0x1A01B6C
	internal bool get_NeedsContextSink() { }

	// RVA: 0x1A01C98 Offset: 0x1A01C98 VA: 0x1A01C98
	public static bool RegisterDynamicProperty(IDynamicProperty prop, ContextBoundObject obj, Context ctx) { }

	// RVA: 0x1A0219C Offset: 0x1A0219C VA: 0x1A0219C
	public static bool UnregisterDynamicProperty(string name, ContextBoundObject obj, Context ctx) { }

	// RVA: 0x1A01D20 Offset: 0x1A01D20 VA: 0x1A01D20
	private static DynamicPropertyCollection GetDynamicPropertyCollection(ContextBoundObject obj, Context ctx) { }

	// RVA: 0x1A02444 Offset: 0x1A02444 VA: 0x1A02444
	internal static void NotifyGlobalDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	// RVA: 0x1A02B10 Offset: 0x1A02B10 VA: 0x1A02B10
	internal static bool get_HasGlobalDynamicSinks() { }

	// RVA: 0x1A02BCC Offset: 0x1A02BCC VA: 0x1A02BCC
	internal void NotifyDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	// RVA: 0x1A02C60 Offset: 0x1A02C60 VA: 0x1A02C60
	internal bool get_HasDynamicSinks() { }

	// RVA: 0x19F68FC Offset: 0x19F68FC VA: 0x19F68FC
	internal bool get_HasExitSinks() { }

	// RVA: 0x1A02CA4 Offset: 0x1A02CA4 VA: 0x1A02CA4 Slot: 6
	public virtual IContextProperty GetProperty(string name) { }

	// RVA: 0x1A02E28 Offset: 0x1A02E28 VA: 0x1A02E28 Slot: 7
	public virtual void SetProperty(IContextProperty prop) { }

	// RVA: 0x1A02F5C Offset: 0x1A02F5C VA: 0x1A02F5C Slot: 8
	public virtual void Freeze() { }

	// RVA: 0x1A030C0 Offset: 0x1A030C0 VA: 0x1A030C0 Slot: 3
	public override string ToString() { }

	// RVA: 0x19F8268 Offset: 0x19F8268 VA: 0x19F8268
	internal IMessageSink GetServerContextSinkChain() { }

	// RVA: 0x19F69B8 Offset: 0x19F69B8 VA: 0x19F69B8
	internal IMessageSink GetClientContextSinkChain() { }

	// RVA: 0x19FDFDC Offset: 0x19FDFDC VA: 0x19FDFDC
	internal IMessageSink CreateServerObjectSinkChain(MarshalByRefObject obj, bool forceInternalExecute) { }

	// RVA: 0x1A03198 Offset: 0x1A03198 VA: 0x1A03198
	internal IMessageSink CreateEnvoySink(MarshalByRefObject serverObject) { }

	// RVA: 0x19F8EF4 Offset: 0x19F8EF4 VA: 0x19F8EF4
	internal static Context SwitchToContext(Context newContext) { }

	// RVA: 0x19F8740 Offset: 0x19F8740 VA: 0x19F8740
	internal static Context CreateNewContext(IConstructionCallMessage msg) { }

	// RVA: 0x1A03348 Offset: 0x1A03348 VA: 0x1A03348
	public void DoCallBack(CrossContextDelegate deleg) { }

	// RVA: 0x1A03478 Offset: 0x1A03478 VA: 0x1A03478
	private LocalDataStore get_MyLocalStore() { }

	// RVA: 0x1A035D4 Offset: 0x1A035D4 VA: 0x1A035D4
	public static LocalDataStoreSlot AllocateDataSlot() { }

	// RVA: 0x1A03648 Offset: 0x1A03648 VA: 0x1A03648
	public static LocalDataStoreSlot AllocateNamedDataSlot(string name) { }

	// RVA: 0x1A036C4 Offset: 0x1A036C4 VA: 0x1A036C4
	public static void FreeNamedDataSlot(string name) { }

	// RVA: 0x1A03740 Offset: 0x1A03740 VA: 0x1A03740
	public static LocalDataStoreSlot GetNamedDataSlot(string name) { }

	// RVA: 0x1A037BC Offset: 0x1A037BC VA: 0x1A037BC
	public static object GetData(LocalDataStoreSlot slot) { }

	// RVA: 0x1A037F8 Offset: 0x1A037F8 VA: 0x1A037F8
	public static void SetData(LocalDataStoreSlot slot, object data) { }

	// RVA: 0x1A0383C Offset: 0x1A0383C VA: 0x1A0383C
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting.Contexts
