// namespace: System.Runtime.Remoting.Activation
// kind: class
// source: dump.cs lines 92720-92742

internal class AppDomainLevelActivator : IActivator // TypeDefIndex: 1244
{
	// Fields
	private string _activationUrl; // 0x10
	private IActivator _next; // 0x18

	// Properties
	public IActivator NextActivator { get; }

	// Methods

	// RVA: 0x19F76A8 Offset: 0x19F76A8 VA: 0x19F76A8
	public void .ctor(string activationUrl, IActivator next) { }

	// RVA: 0x19F7C88 Offset: 0x19F7C88 VA: 0x19F7C88 Slot: 4
	public IActivator get_NextActivator() { }

	// RVA: 0x19F7C90 Offset: 0x19F7C90 VA: 0x19F7C90 Slot: 5
	public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }
}

// Namespace: System.Runtime.Remoting.Activation
[Serializable]
