// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 279197-279490

public class CommandBuffer : IDisposable // TypeDefIndex: 4258
{
	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public string name { set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDBAA64 Offset: 0xDBAA64 VA: 0xDBAA64
	// RVA: 0x22F5F04 Offset: 0x22F5F04 VA: 0x22F5F04
	private static IntPtr InitBuffer() { }

	[FreeFunctionAttribute] // RVA: 0xDBAA9C Offset: 0xDBAA9C VA: 0xDBAA9C
	// RVA: 0x22F5F38 Offset: 0x22F5F38 VA: 0x22F5F38
	private void ReleaseBuffer() { }

	[FreeFunctionAttribute] // RVA: 0xDBAAE4 Offset: 0xDBAAE4 VA: 0xDBAAE4
	// RVA: 0x22F5F78 Offset: 0x22F5F78 VA: 0x22F5F78
	private void Internal_SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, ref RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	[FreeFunctionAttribute] // RVA: 0xDBAB28 Offset: 0xDBAB28 VA: 0xDBAB28
	// RVA: 0x22F6000 Offset: 0x22F6000 VA: 0x22F6000
	private void Internal_DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	// RVA: 0x22F6080 Offset: 0x22F6080 VA: 0x22F6080
	public void set_name(string value) { }

	[NativeMethodAttribute] // RVA: 0xDBAB6C Offset: 0xDBAB6C VA: 0xDBAB6C
	// RVA: 0x22F60D0 Offset: 0x22F60D0 VA: 0x22F60D0
	public void Clear() { }

	[FreeFunctionAttribute] // RVA: 0xDBABA4 Offset: 0xDBABA4 VA: 0xDBABA4
	// RVA: 0x22F6110 Offset: 0x22F6110 VA: 0x22F6110
	private void Internal_DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	[NativeMethodAttribute] // RVA: 0xDBABE8 Offset: 0xDBABE8 VA: 0xDBABE8
	// RVA: 0x22F6220 Offset: 0x22F6220 VA: 0x22F6220
	private void Internal_DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	[NativeMethodAttribute] // RVA: 0xDBAC20 Offset: 0xDBAC20 VA: 0xDBAC20
	// RVA: 0x22F6290 Offset: 0x22F6290 VA: 0x22F6290
	private void Internal_DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[FreeFunctionAttribute] // RVA: 0xDBAC58 Offset: 0xDBAC58 VA: 0xDBAC58
	// RVA: 0x22F63C0 Offset: 0x22F63C0 VA: 0x22F63C0
	private void Internal_DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	[FreeFunctionAttribute] // RVA: 0xDBAC9C Offset: 0xDBAC9C VA: 0xDBAC9C
	// RVA: 0x22F6464 Offset: 0x22F6464 VA: 0x22F6464
	public void SetViewport(Rect pixelRect) { }

	[FreeFunctionAttribute] // RVA: 0xDBACE0 Offset: 0xDBACE0 VA: 0xDBACE0
	// RVA: 0x22F650C Offset: 0x22F650C VA: 0x22F650C
	public void EnableScissorRect(Rect scissor) { }

	[FreeFunctionAttribute] // RVA: 0xDBAD24 Offset: 0xDBAD24 VA: 0xDBAD24
	// RVA: 0x22F65B4 Offset: 0x22F65B4 VA: 0x22F65B4
	public void DisableScissorRect() { }

	[FreeFunctionAttribute] // RVA: 0xDBAD68 Offset: 0xDBAD68 VA: 0xDBAD68
	// RVA: 0x22F65F4 Offset: 0x22F65F4 VA: 0x22F65F4
	private void Blit_Identifier(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	[FreeFunctionAttribute] // RVA: 0xDBADAC Offset: 0xDBADAC VA: 0xDBADAC
	// RVA: 0x22F6738 Offset: 0x22F6738 VA: 0x22F6738
	private void GetTemporaryRTWithDescriptor(int nameID, RenderTextureDescriptor desc, FilterMode filter) { }

	// RVA: 0x22F6808 Offset: 0x22F6808 VA: 0x22F6808
	public void GetTemporaryRT(int nameID, RenderTextureDescriptor desc, FilterMode filter) { }

	[FreeFunctionAttribute] // RVA: 0xDBADF0 Offset: 0xDBADF0 VA: 0xDBADF0
	// RVA: 0x22F6888 Offset: 0x22F6888 VA: 0x22F6888
	public void ReleaseTemporaryRT(int nameID) { }

	[FreeFunctionAttribute] // RVA: 0xDBAE34 Offset: 0xDBAE34 VA: 0xDBAE34
	// RVA: 0x22F68D8 Offset: 0x22F68D8 VA: 0x22F68D8
	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	// RVA: 0x22F69D0 Offset: 0x22F69D0 VA: 0x22F69D0
	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor) { }

	[FreeFunctionAttribute] // RVA: 0xDBAE78 Offset: 0xDBAE78 VA: 0xDBAE78
	// RVA: 0x22F6AC4 Offset: 0x22F6AC4 VA: 0x22F6AC4
	public void SetGlobalFloat(int nameID, float value) { }

	[FreeFunctionAttribute] // RVA: 0xDBAEBC Offset: 0xDBAEBC VA: 0xDBAEBC
	// RVA: 0x22F6B24 Offset: 0x22F6B24 VA: 0x22F6B24
	public void SetGlobalVector(int nameID, Vector4 value) { }

	[FreeFunctionAttribute] // RVA: 0xDBAF00 Offset: 0xDBAF00 VA: 0xDBAF00
	// RVA: 0x22F6BE4 Offset: 0x22F6BE4 VA: 0x22F6BE4
	public void SetGlobalColor(int nameID, Color value) { }

	[FreeFunctionAttribute] // RVA: 0xDBAF44 Offset: 0xDBAF44 VA: 0xDBAF44
	// RVA: 0x22F6CA4 Offset: 0x22F6CA4 VA: 0x22F6CA4
	public void SetGlobalMatrix(int nameID, Matrix4x4 value) { }

	[FreeFunctionAttribute] // RVA: 0xDBAF88 Offset: 0xDBAF88 VA: 0xDBAF88
	// RVA: 0x22F6D54 Offset: 0x22F6D54 VA: 0x22F6D54
	public void EnableShaderKeyword(string keyword) { }

	[FreeFunctionAttribute] // RVA: 0xDBAFCC Offset: 0xDBAFCC VA: 0xDBAFCC
	// RVA: 0x22F6DA4 Offset: 0x22F6DA4 VA: 0x22F6DA4
	public void DisableShaderKeyword(string keyword) { }

	[FreeFunctionAttribute] // RVA: 0xDBB010 Offset: 0xDBB010 VA: 0xDBB010
	// RVA: 0x22F6DF4 Offset: 0x22F6DF4 VA: 0x22F6DF4
	public void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 proj) { }

	[FreeFunctionAttribute] // RVA: 0xDBB054 Offset: 0xDBB054 VA: 0xDBB054
	// RVA: 0x22F6A6C Offset: 0x22F6A6C VA: 0x22F6A6C
	private bool ValidateAgainstExecutionFlags(CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags) { }

	[FreeFunctionAttribute] // RVA: 0xDBB098 Offset: 0xDBB098 VA: 0xDBB098
	// RVA: 0x22F6EA4 Offset: 0x22F6EA4 VA: 0x22F6EA4
	public void SetGlobalVectorArray(int nameID, Vector4[] values) { }

	[FreeFunctionAttribute] // RVA: 0xDBB0DC Offset: 0xDBB0DC VA: 0xDBB0DC
	// RVA: 0x22F6EFC Offset: 0x22F6EFC VA: 0x22F6EFC
	public void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }

	[FreeFunctionAttribute] // RVA: 0xDBB120 Offset: 0xDBB120 VA: 0xDBB120
	// RVA: 0x22F6F54 Offset: 0x22F6F54 VA: 0x22F6F54
	private void SetGlobalTexture_Impl(int nameID, ref RenderTargetIdentifier rt, RenderTextureSubElement element) { }

	[FreeFunctionAttribute] // RVA: 0xDBB164 Offset: 0xDBB164 VA: 0xDBB164
	// RVA: 0x22F6FBC Offset: 0x22F6FBC VA: 0x22F6FBC
	public void SetGlobalBuffer(int nameID, ComputeBuffer value) { }

	[FreeFunctionAttribute] // RVA: 0xDBB1A8 Offset: 0xDBB1A8 VA: 0xDBB1A8
	// RVA: 0x22F7014 Offset: 0x22F7014 VA: 0x22F7014
	public void BeginSample(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDBB1EC Offset: 0xDBB1EC VA: 0xDBB1EC
	// RVA: 0x22F7064 Offset: 0x22F7064 VA: 0x22F7064
	public void EndSample(string name) { }

	// RVA: 0x22F70B4 Offset: 0x22F70B4 VA: 0x22F70B4
	public void SetRenderTarget(RenderTargetIdentifier rt) { }

	// RVA: 0x22F71E0 Offset: 0x22F71E0 VA: 0x22F71E0
	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction) { }

	// RVA: 0x22F7304 Offset: 0x22F7304 VA: 0x22F7304
	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x22F7440 Offset: 0x22F7440 VA: 0x22F7440
	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	// RVA: 0x22F7600 Offset: 0x22F7600 VA: 0x22F7600
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth) { }

	// RVA: 0x22F774C Offset: 0x22F774C VA: 0x22F774C
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	// RVA: 0x22F78FC Offset: 0x22F78FC VA: 0x22F78FC
	public void SetRenderTarget(RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x22F7A50 Offset: 0x22F7A50 VA: 0x22F7A50
	public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	// RVA: 0x22F7160 Offset: 0x22F7160 VA: 0x22F7160
	private void SetRenderTargetSingle_Internal(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x22F76C4 Offset: 0x22F76C4 VA: 0x22F76C4
	private void SetRenderTargetColorDepth_Internal(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x22F7C50 Offset: 0x22F7C50 VA: 0x22F7C50
	private void SetRenderTargetMultiSubtarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	// RVA: 0x22F7EB0 Offset: 0x22F7EB0 VA: 0x22F7EB0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x22F7F88 Offset: 0x22F7F88 VA: 0x22F7F88 Slot: 4
	public void Dispose() { }

	// RVA: 0x22F7F1C Offset: 0x22F7F1C VA: 0x22F7F1C
	private void Dispose(bool disposing) { }

	// RVA: 0x22F7FFC Offset: 0x22F7FFC VA: 0x22F7FFC
	public void .ctor() { }

	// RVA: 0x22F8048 Offset: 0x22F8048 VA: 0x22F8048
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt) { }

	// RVA: 0x22F812C Offset: 0x22F812C VA: 0x22F812C
	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	// RVA: 0x22F81AC Offset: 0x22F81AC VA: 0x22F81AC
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	// RVA: 0x22F8444 Offset: 0x22F8444 VA: 0x22F8444
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass) { }

	// RVA: 0x22F8478 Offset: 0x22F8478 VA: 0x22F8478
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex) { }

	// RVA: 0x22F84B0 Offset: 0x22F84B0 VA: 0x22F84B0
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material) { }

	// RVA: 0x22F84EC Offset: 0x22F84EC VA: 0x22F84EC
	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	// RVA: 0x22F8718 Offset: 0x22F8718 VA: 0x22F8718
	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex) { }

	// RVA: 0x22F8720 Offset: 0x22F8720 VA: 0x22F8720
	public void DrawRenderer(Renderer renderer, Material material) { }

	// RVA: 0x22F872C Offset: 0x22F872C VA: 0x22F872C
	public void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	// RVA: 0x22F88A4 Offset: 0x22F88A4 VA: 0x22F88A4
	public void DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	// RVA: 0x22F88A8 Offset: 0x22F88A8 VA: 0x22F88A8
	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat) { }

	// RVA: 0x22F8978 Offset: 0x22F8978 VA: 0x22F8978
	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass) { }

	// RVA: 0x22F8A4C Offset: 0x22F8A4C VA: 0x22F8A4C
	public void SetGlobalFloat(string name, float value) { }

	// RVA: 0x22F8AD8 Offset: 0x22F8AD8 VA: 0x22F8AD8
	public void SetGlobalVector(string name, Vector4 value) { }

	// RVA: 0x22F8B60 Offset: 0x22F8B60 VA: 0x22F8B60
	public void SetGlobalColor(string name, Color value) { }

	// RVA: 0x22F8BE8 Offset: 0x22F8BE8 VA: 0x22F8BE8
	public void SetGlobalMatrix(string name, Matrix4x4 value) { }

	// RVA: 0x22F8C88 Offset: 0x22F8C88 VA: 0x22F8C88
	public void SetGlobalTexture(string name, RenderTargetIdentifier value) { }

	// RVA: 0x22F8D94 Offset: 0x22F8D94 VA: 0x22F8D94
	public void SetGlobalTexture(int nameID, RenderTargetIdentifier value) { }

	// RVA: 0x22F8D2C Offset: 0x22F8D2C VA: 0x22F8D2C
	public void SetGlobalTexture(int nameID, RenderTargetIdentifier value, RenderTextureSubElement element) { }

	// RVA: 0x22F6198 Offset: 0x22F6198 VA: 0x22F6198
	private void Internal_DrawMesh_Injected(Mesh mesh, ref Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	// RVA: 0x22F6328 Offset: 0x22F6328 VA: 0x22F6328
	private void Internal_DrawProcedural_Injected(ref Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	// RVA: 0x22F6414 Offset: 0x22F6414 VA: 0x22F6414
	private void Internal_DrawOcclusionMesh_Injected(ref RectInt normalizedCamViewport) { }

	// RVA: 0x22F64BC Offset: 0x22F64BC VA: 0x22F64BC
	private void SetViewport_Injected(ref Rect pixelRect) { }

	// RVA: 0x22F6564 Offset: 0x22F6564 VA: 0x22F6564
	private void EnableScissorRect_Injected(ref Rect scissor) { }

	// RVA: 0x22F6698 Offset: 0x22F6698 VA: 0x22F6698
	private void Blit_Identifier_Injected(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	// RVA: 0x22F67A0 Offset: 0x22F67A0 VA: 0x22F67A0
	private void GetTemporaryRTWithDescriptor_Injected(int nameID, ref RenderTextureDescriptor desc, FilterMode filter) { }

	// RVA: 0x22F6958 Offset: 0x22F6958 VA: 0x22F6958
	private void ClearRenderTarget_Injected(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth) { }

	// RVA: 0x22F6B8C Offset: 0x22F6B8C VA: 0x22F6B8C
	private void SetGlobalVector_Injected(int nameID, ref Vector4 value) { }

	// RVA: 0x22F6C4C Offset: 0x22F6C4C VA: 0x22F6C4C
	private void SetGlobalColor_Injected(int nameID, ref Color value) { }

	// RVA: 0x22F6CFC Offset: 0x22F6CFC VA: 0x22F6CFC
	private void SetGlobalMatrix_Injected(int nameID, ref Matrix4x4 value) { }

	// RVA: 0x22F6E4C Offset: 0x22F6E4C VA: 0x22F6E4C
	private void SetViewProjectionMatrices_Injected(ref Matrix4x4 view, ref Matrix4x4 proj) { }

	// RVA: 0x22F7CFC Offset: 0x22F7CFC VA: 0x22F7CFC
	private void SetRenderTargetSingle_Internal_Injected(ref RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x22F7D7C Offset: 0x22F7D7C VA: 0x22F7D7C
	private void SetRenderTargetColorDepth_Internal_Injected(ref RenderTargetIdentifier color, ref RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x22F7E04 Offset: 0x22F7E04 VA: 0x22F7E04
	private void SetRenderTargetMultiSubtarget_Injected(RenderTargetIdentifier[] colors, ref RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }
}

// Namespace: UnityEngine.Rendering
[NativeHeaderAttribute] // RVA: 0xDB1214 Offset: 0xDB1214 VA: 0xDB1214
[DefaultMemberAttribute] // RVA: 0xDB1214 Offset: 0xDB1214 VA: 0xDB1214
[UsedByNativeCodeAttribute] // RVA: 0xDB1214 Offset: 0xDB1214 VA: 0xDB1214
