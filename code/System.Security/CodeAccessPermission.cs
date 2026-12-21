// namespace: System.Security
// kind: class
// source: dump.cs lines 81497-81533

public abstract class CodeAccessPermission : IPermission, ISecurityEncodable // TypeDefIndex: 911
{
	// Methods

	// RVA: 0x1ED02EC Offset: 0x1ED02EC VA: 0x1ED02EC
	protected void .ctor() { }

	[ConditionalAttribute] // RVA: 0xD9A57C Offset: 0xD9A57C VA: 0xD9A57C
	// RVA: 0x1ED02F4 Offset: 0x1ED02F4 VA: 0x1ED02F4 Slot: 7
	public void Demand() { }

	[ComVisibleAttribute] // RVA: 0xD9A5B4 Offset: 0xD9A5B4 VA: 0xD9A5B4
	// RVA: 0x1ED0380 Offset: 0x1ED0380 VA: 0x1ED0380 Slot: 0
	public override bool Equals(object obj) { }

	[ComVisibleAttribute] // RVA: 0xD9A5C8 Offset: 0xD9A5C8 VA: 0xD9A5C8
	// RVA: 0x1ED04A8 Offset: 0x1ED04A8 VA: 0x1ED04A8 Slot: 2
	public override int GetHashCode() { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract bool IsSubsetOf(IPermission target);

	// RVA: 0x1ED04B0 Offset: 0x1ED04B0 VA: 0x1ED04B0 Slot: 3
	public override string ToString() { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract SecurityElement ToXml();

	// RVA: 0x1ED04DC Offset: 0x1ED04DC VA: 0x1ED04DC
	internal static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted) { }

	// RVA: 0x1ED05B8 Offset: 0x1ED05B8 VA: 0x1ED05B8 Slot: 4
	private void System.Security.IPermission.Demand() { }
}

// Namespace: System.Security
[ComVisibleAttribute] // RVA: 0xD90CC0 Offset: 0xD90CC0 VA: 0xD90CC0
