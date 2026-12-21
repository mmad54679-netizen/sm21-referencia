// namespace: System.Runtime.Remoting.Activation
// kind: interface
// source: dump.cs lines 92784-92799

public interface IActivator // TypeDefIndex: 1247
{
	// Properties
	public abstract IActivator NextActivator { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract IActivator get_NextActivator();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract IConstructionReturnMessage Activate(IConstructionCallMessage msg);
}

// Namespace: System.Runtime.Remoting.Activation
[ComVisibleAttribute] // RVA: 0xD91FEC Offset: 0xD91FEC VA: 0xD91FEC
