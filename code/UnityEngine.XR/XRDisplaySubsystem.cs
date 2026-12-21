// namespace: UnityEngine.XR
// kind: class
// source: dump.cs lines 292512-292540

public class XRDisplaySubsystem : IntegratedSubsystem<XRDisplaySubsystemDescriptor> // TypeDefIndex: 4603
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDD850C Offset: 0xDD850C VA: 0xDD850C
	[DebuggerBrowsableAttribute] // RVA: 0xDD850C Offset: 0xDD850C VA: 0xDD850C
	private static Action<bool> displayFocusChanged; // 0x0

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDD870C Offset: 0xDD870C VA: 0xDD870C
	// RVA: 0x2BABA60 Offset: 0x2BABA60 VA: 0x2BABA60
	private static void InvokeDisplayFocusChanged(bool focus) { }

	// RVA: 0x2BABAD4 Offset: 0x2BABAD4 VA: 0x2BABAD4
	public int GetRenderPassCount() { }

	// RVA: 0x2BABB14 Offset: 0x2BABB14 VA: 0x2BABB14
	public void GetRenderPass(int renderPassIndex, out XRDisplaySubsystem.XRRenderPass renderPass) { }

	[NativeMethodAttribute] // RVA: 0xDD871C Offset: 0xDD871C VA: 0xDD871C
	// RVA: 0x2BABBD4 Offset: 0x2BABBD4 VA: 0x2BABBD4
	private bool Internal_TryGetRenderPass(int renderPassIndex, out XRDisplaySubsystem.XRRenderPass renderPass) { }

	// RVA: 0x2BABC2C Offset: 0x2BABC2C VA: 0x2BABC2C
	public void .ctor() { }
}

// Namespace: 
[NativeHeaderAttribute] // RVA: 0xDD7E9C Offset: 0xDD7E9C VA: 0xDD7E9C
