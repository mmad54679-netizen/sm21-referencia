// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63983-64007

internal abstract class RuntimeAssembly : Assembly // TypeDefIndex: 569
{
	// Methods

	// RVA: 0x23E4258 Offset: 0x23E4258 VA: 0x23E4258 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23E4308 Offset: 0x23E4308 VA: 0x23E4308
	internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	// RVA: 0x23E43A0 Offset: 0x23E43A0 VA: 0x23E43A0
	internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	// RVA: 0x23E43D4 Offset: 0x23E43D4 VA: 0x23E43D4 Slot: 20
	public override AssemblyName GetName(bool copiedName) { }

	// RVA: 0x23DE790 Offset: 0x23DE790 VA: 0x23DE790
	protected void .ctor() { }
}

// Namespace: System.Reflection
[ComDefaultInterfaceAttribute] // RVA: 0xD8FA38 Offset: 0xD8FA38 VA: 0xD8FA38
[ClassInterfaceAttribute] // RVA: 0xD8FA38 Offset: 0xD8FA38 VA: 0xD8FA38
[ComVisibleAttribute] // RVA: 0xD8FA38 Offset: 0xD8FA38 VA: 0xD8FA38
[Serializable]
