// namespace: System.Runtime.InteropServices
// kind: class
// source: dump.cs lines 97699-97720

public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid // TypeDefIndex: 1395
{
	// Fields
	private bool inited; // 0x1E

	// Methods

	[ReliabilityContractAttribute] // RVA: 0xD9AE54 Offset: 0xD9AE54 VA: 0xD9AE54
	[CLSCompliantAttribute] // RVA: 0xD9AE54 Offset: 0xD9AE54 VA: 0xD9AE54
	// RVA: 0x19F5D18 Offset: 0x19F5D18 VA: 0x19F5D18
	public void AcquirePointer(ref byte* pointer) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AE98 Offset: 0xD9AE98 VA: 0xD9AE98
	// RVA: 0x19F5EAC Offset: 0x19F5EAC VA: 0x19F5EAC
	public void ReleasePointer() { }
}

// Namespace: System.Runtime.InteropServices
[ComVisibleAttribute] // RVA: 0xD92F64 Offset: 0xD92F64 VA: 0xD92F64
[CLSCompliantAttribute] // RVA: 0xD92F64 Offset: 0xD92F64 VA: 0xD92F64
[GuidAttribute] // RVA: 0xD92F64 Offset: 0xD92F64 VA: 0xD92F64
[InterfaceTypeAttribute] // RVA: 0xD92F64 Offset: 0xD92F64 VA: 0xD92F64
