// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93507-93582

public class ConstructionCall : MethodCall, IConstructionCallMessage, IMessage, IMethodCallMessage, IMethodMessage // TypeDefIndex: 1273
{
	// Fields
	private IActivator _activator; // 0x68
	private object[] _activationAttributes; // 0x70
	private IList _contextProperties; // 0x78
	private Type _activationType; // 0x80
	private string _activationTypeName; // 0x88
	private bool _isContextOk; // 0x90
	private RemotingProxy _sourceProxy; // 0x98

	// Properties
	internal bool IsContextOk { get; set; }
	public Type ActivationType { get; }
	public string ActivationTypeName { get; }
	public IActivator Activator { get; set; }
	public object[] CallSiteActivationAttributes { get; }
	public IList ContextProperties { get; }
	public override IDictionary Properties { get; }
	internal RemotingProxy SourceProxy { get; set; }

	// Methods

	// RVA: 0x19F7654 Offset: 0x19F7654 VA: 0x19F7654
	internal void .ctor(Type type) { }

	// RVA: 0x1A0A270 Offset: 0x1A0A270 VA: 0x1A0A270
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1A0A278 Offset: 0x1A0A278 VA: 0x1A0A278 Slot: 22
	internal override void InitDictionary() { }

	// RVA: 0x1A0A2F4 Offset: 0x1A0A2F4 VA: 0x1A0A2F4
	internal bool get_IsContextOk() { }

	// RVA: 0x1A0A2FC Offset: 0x1A0A2FC VA: 0x1A0A2FC
	internal void set_IsContextOk(bool value) { }

	// RVA: 0x1A0A308 Offset: 0x1A0A308 VA: 0x1A0A308 Slot: 24
	public Type get_ActivationType() { }

	// RVA: 0x1A0A3D8 Offset: 0x1A0A3D8 VA: 0x1A0A3D8 Slot: 25
	public string get_ActivationTypeName() { }

	// RVA: 0x1A0A3E0 Offset: 0x1A0A3E0 VA: 0x1A0A3E0 Slot: 26
	public IActivator get_Activator() { }

	// RVA: 0x1A0A3E8 Offset: 0x1A0A3E8 VA: 0x1A0A3E8 Slot: 27
	public void set_Activator(IActivator value) { }

	// RVA: 0x1A0A3F0 Offset: 0x1A0A3F0 VA: 0x1A0A3F0 Slot: 28
	public object[] get_CallSiteActivationAttributes() { }

	// RVA: 0x1A0A3F8 Offset: 0x1A0A3F8 VA: 0x1A0A3F8
	internal void SetActivationAttributes(object[] attributes) { }

	// RVA: 0x1A0A400 Offset: 0x1A0A400 VA: 0x1A0A400 Slot: 29
	public IList get_ContextProperties() { }

	// RVA: 0x1A0A46C Offset: 0x1A0A46C VA: 0x1A0A46C Slot: 19
	internal override void InitMethodProperty(string key, object value) { }

	// RVA: 0x1A0A668 Offset: 0x1A0A668 VA: 0x1A0A668 Slot: 20
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1A0A7E8 Offset: 0x1A0A7E8 VA: 0x1A0A7E8 Slot: 21
	public override IDictionary get_Properties() { }

	// RVA: 0x1A0A7F0 Offset: 0x1A0A7F0 VA: 0x1A0A7F0
	internal RemotingProxy get_SourceProxy() { }

	// RVA: 0x1A0A7F8 Offset: 0x1A0A7F8 VA: 0x1A0A7F8
	internal void set_SourceProxy(RemotingProxy value) { }
}

// Namespace: System.Runtime.Remoting.Messaging
