// namespace: (global)
// kind: struct
// source: dump.cs lines 292555-292585

public struct XRDisplaySubsystem.XRRenderPass // TypeDefIndex: 4605
{
	// Fields
	private IntPtr displaySubsystemInstance; // 0x0
	public int renderPassIndex; // 0x8
	public RenderTargetIdentifier renderTarget; // 0x10
	public RenderTextureDescriptor renderTargetDesc; // 0x38
	public bool shouldFillOutDepth; // 0x6C
	public int cullingPassIndex; // 0x70

	// Methods

	[NativeConditionalAttribute] // RVA: 0xDD8754 Offset: 0xDD8754 VA: 0xDD8754
	[NativeMethodAttribute] // RVA: 0xDD8754 Offset: 0xDD8754 VA: 0xDD8754
	// RVA: 0xF6AF70 Offset: 0xF6AF70 VA: 0xF6AF70
	public void GetRenderParameter(Camera camera, int renderParameterIndex, out XRDisplaySubsystem.XRRenderParameter renderParameter) { }

	[NativeConditionalAttribute] // RVA: 0xDD87C8 Offset: 0xDD87C8 VA: 0xDD87C8
	[NativeMethodAttribute] // RVA: 0xDD87C8 Offset: 0xDD87C8 VA: 0xDD87C8
	// RVA: 0xF6AFD8 Offset: 0xF6AFD8 VA: 0xF6AFD8
	public int GetRenderParameterCount() { }

	// RVA: 0x2BABCE4 Offset: 0x2BABCE4 VA: 0x2BABCE4
	private static void GetRenderParameter_Injected(ref XRDisplaySubsystem.XRRenderPass _unity_self, Camera camera, int renderParameterIndex, out XRDisplaySubsystem.XRRenderParameter renderParameter) { }

	// RVA: 0x2BABD8C Offset: 0x2BABD8C VA: 0x2BABD8C
	private static int GetRenderParameterCount_Injected(ref XRDisplaySubsystem.XRRenderPass _unity_self) { }
}

// Namespace: 
[NativeHeaderAttribute] // RVA: 0xDD7F58 Offset: 0xDD7F58 VA: 0xDD7F58
