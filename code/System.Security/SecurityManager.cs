// namespace: System.Security
// kind: class
// source: dump.cs lines 81873-81893

public static class SecurityManager // TypeDefIndex: 921
{
	// Properties
	[ObsoleteAttribute] // RVA: 0xD9C910 Offset: 0xD9C910 VA: 0xD9C910
	public static bool SecurityEnabled { get; }

	// Methods

	// RVA: 0x2075D14 Offset: 0x2075D14 VA: 0x2075D14
	public static bool get_SecurityEnabled() { }

	// RVA: 0x207A81C Offset: 0x207A81C VA: 0x207A81C
	internal static bool CheckElevatedPermissions() { }

	// RVA: 0x207A824 Offset: 0x207A824 VA: 0x207A824
	internal static void EnsureElevatedPermissions() { }
}

// Namespace: System.Security
[ComVisibleAttribute] // RVA: 0xD90DC0 Offset: 0xD90DC0 VA: 0xD90DC0
[Serializable]
