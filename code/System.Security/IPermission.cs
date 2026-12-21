// namespace: System.Security
// kind: interface
// source: dump.cs lines 81534-81546

public interface IPermission : ISecurityEncodable // TypeDefIndex: 912
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Demand();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool IsSubsetOf(IPermission target);
}

// Namespace: System.Security
[ComVisibleAttribute] // RVA: 0xD90CD4 Offset: 0xD90CD4 VA: 0xD90CD4
