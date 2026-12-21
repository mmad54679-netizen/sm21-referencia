// namespace: System.Security.Permissions
// kind: enum
// source: dump.cs lines 82002-82025

public enum SecurityAction // TypeDefIndex: 927
{
	// Fields
	public int value__; // 0x0
	public const SecurityAction Demand = 2;
	public const SecurityAction Assert = 3;
	[ObsoleteAttribute] // RVA: 0xD96D28 Offset: 0xD96D28 VA: 0xD96D28
	public const SecurityAction Deny = 4;
	public const SecurityAction PermitOnly = 5;
	public const SecurityAction LinkDemand = 6;
	public const SecurityAction InheritanceDemand = 7;
	[ObsoleteAttribute] // RVA: 0xD96D60 Offset: 0xD96D60 VA: 0xD96D60
	public const SecurityAction RequestMinimum = 8;
	[ObsoleteAttribute] // RVA: 0xD96D98 Offset: 0xD96D98 VA: 0xD96D98
	public const SecurityAction RequestOptional = 9;
	[ObsoleteAttribute] // RVA: 0xD96DD0 Offset: 0xD96DD0 VA: 0xD96DD0
	public const SecurityAction RequestRefuse = 10;
}

// Namespace: System.Security.Permissions
[ComVisibleAttribute] // RVA: 0xD90EF8 Offset: 0xD90EF8 VA: 0xD90EF8
[AttributeUsageAttribute] // RVA: 0xD90EF8 Offset: 0xD90EF8 VA: 0xD90EF8
[ObsoleteAttribute] // RVA: 0xD90EF8 Offset: 0xD90EF8 VA: 0xD90EF8
[Serializable]
