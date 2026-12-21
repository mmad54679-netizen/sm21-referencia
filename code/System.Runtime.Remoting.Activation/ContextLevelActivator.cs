// namespace: System.Runtime.Remoting.Activation
// kind: class
// source: dump.cs lines 92762-92783

internal class ContextLevelActivator : IActivator // TypeDefIndex: 1246
{
	// Fields
	private IActivator m_NextActivator; // 0x10

	// Properties
	public IActivator NextActivator { get; }

	// Methods

	// RVA: 0x19F76E0 Offset: 0x19F76E0 VA: 0x19F76E0
	public void .ctor(IActivator next) { }

	// RVA: 0x19F842C Offset: 0x19F842C VA: 0x19F842C Slot: 4
	public IActivator get_NextActivator() { }

	// RVA: 0x19F8434 Offset: 0x19F8434 VA: 0x19F8434 Slot: 5
	public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }
}

// Namespace: System.Runtime.Remoting.Activation
[ComVisibleAttribute] // RVA: 0xD91FD8 Offset: 0xD91FD8 VA: 0xD91FD8
