// namespace: System.Runtime.Remoting.Contexts
// kind: interface
// source: dump.cs lines 92272-92290

public interface IContextProperty // TypeDefIndex: 1220
{
	// Properties
	public abstract string Name { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract string get_Name();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Freeze(Context newContext);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool IsNewContextOK(Context newCtx);
}

// Namespace: System.Runtime.Remoting.Contexts
[ComVisibleAttribute] // RVA: 0xD91E38 Offset: 0xD91E38 VA: 0xD91E38
