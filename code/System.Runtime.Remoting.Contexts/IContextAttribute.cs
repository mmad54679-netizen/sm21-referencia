// namespace: System.Runtime.Remoting.Contexts
// kind: interface
// source: dump.cs lines 92259-92271

public interface IContextAttribute // TypeDefIndex: 1219
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void GetPropertiesForNewContext(IConstructionCallMessage msg);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool IsContextOK(Context ctx, IConstructionCallMessage msg);
}

// Namespace: System.Runtime.Remoting.Contexts
[ComVisibleAttribute] // RVA: 0xD91E24 Offset: 0xD91E24 VA: 0xD91E24
