// namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
// kind: class
// source: dump.cs lines 309870-309978

public class RenderGraphResourceRegistry // TypeDefIndex: 5036
{
	// Fields
	private static readonly ShaderTagId s_EmptyName; // 0x0
	private DynamicArray<RenderGraphResourceRegistry.TextureResource> m_TextureResources; // 0x10
	private Dictionary<int, Stack<RTHandle>> m_TexturePool; // 0x18
	private DynamicArray<RenderGraphResourceRegistry.RendererListResource> m_RendererListResources; // 0x20
	private RTHandleSystem m_RTHandleSystem; // 0x28
	private RenderGraphDebugParams m_RenderGraphDebug; // 0x30
	private RenderGraphLogger m_Logger; // 0x38
	private List<ValueTuple<int, RTHandle>> m_AllocatedTextures; // 0x40

	// Methods

	// RVA: 0x1BDF014 Offset: 0x1BDF014 VA: 0x1BDF014
	public RTHandle GetTexture(in RenderGraphResource handle) { }

	// RVA: 0x1BE1494 Offset: 0x1BE1494 VA: 0x1BE1494
	public RendererList GetRendererList(in RenderGraphResource handle) { }

	// RVA: 0x1BE1510 Offset: 0x1BE1510 VA: 0x1BE1510
	private void .ctor() { }

	// RVA: 0x1BDD434 Offset: 0x1BDD434 VA: 0x1BDD434
	internal void .ctor(bool supportMSAA, MSAASamples initialSampleCount, RenderGraphDebugParams renderGraphDebug, RenderGraphLogger logger) { }

	// RVA: 0x1BDE340 Offset: 0x1BDE340 VA: 0x1BDE340
	internal void SetRTHandleReferenceSize(int width, int height, MSAASamples msaaSamples) { }

	// RVA: 0x1BDD1A0 Offset: 0x1BDD1A0 VA: 0x1BDD1A0
	internal RTHandleProperties GetRTHandleProperties() { }

	// RVA: 0x1BDD814 Offset: 0x1BDD814 VA: 0x1BDD814
	internal RenderGraphMutableResource ImportTexture(RTHandle rt, int shaderProperty = 0) { }

	// RVA: 0x1BDD98C Offset: 0x1BDD98C VA: 0x1BDD98C
	internal RenderGraphMutableResource CreateTexture(in TextureDesc desc, int shaderProperty = 0) { }

	// RVA: 0x1BE0344 Offset: 0x1BE0344 VA: 0x1BE0344
	internal void UpdateTextureFirstWrite(RenderGraphResource tex, int passIndex) { }

	// RVA: 0x1BE04CC Offset: 0x1BE04CC VA: 0x1BE04CC
	internal void UpdateTextureLastRead(RenderGraphResource tex, int passIndex) { }

	// RVA: 0x1BE16DC Offset: 0x1BE16DC VA: 0x1BE16DC
	private ref RenderGraphResourceRegistry.TextureResource GetTextureResource(RenderGraphResource res) { }

	// RVA: 0x1BDDB30 Offset: 0x1BDDB30 VA: 0x1BDDB30
	internal TextureDesc GetTextureResourceDesc(RenderGraphResource res) { }

	// RVA: 0x1BDDC70 Offset: 0x1BDDC70 VA: 0x1BDDC70
	internal RenderGraphResource CreateRendererList(in RendererListDesc desc) { }

	// RVA: 0x1BDF398 Offset: 0x1BDF398 VA: 0x1BDF398
	internal void CreateAndClearTexturesForPass(RenderGraphContext rgContext, int passIndex, List<RenderGraphMutableResource> textures) { }

	// RVA: 0x1BE1778 Offset: 0x1BE1778 VA: 0x1BE1778
	private void CreateTextureForPass(ref RenderGraphResourceRegistry.TextureResource resource) { }

	// RVA: 0x1BE1EF8 Offset: 0x1BE1EF8 VA: 0x1BE1EF8
	private void SetGlobalTextures(RenderGraphContext rgContext, List<RenderGraphResource> textures, bool bindDummyTexture) { }

	// RVA: 0x1BDF6FC Offset: 0x1BDF6FC VA: 0x1BDF6FC
	internal void PreRenderPassSetGlobalTextures(RenderGraphContext rgContext, List<RenderGraphResource> textures) { }

	// RVA: 0x1BDF728 Offset: 0x1BDF728 VA: 0x1BDF728
	internal void PostRenderPassUnbindGlobalTextures(RenderGraphContext rgContext, List<RenderGraphResource> textures) { }

	// RVA: 0x1BDF9C4 Offset: 0x1BDF9C4 VA: 0x1BDF9C4
	internal void ReleaseTexturesForPass(RenderGraphContext rgContext, int passIndex, List<RenderGraphResource> readTextures, List<RenderGraphMutableResource> writtenTextures) { }

	// RVA: 0x1BE2108 Offset: 0x1BE2108 VA: 0x1BE2108
	private void ReleaseTextureForPass(RenderGraphResource res) { }

	// RVA: 0x1BE22A8 Offset: 0x1BE22A8 VA: 0x1BE22A8
	private void ReleaseTextureResource(int hash, RTHandle rt) { }

	// RVA: 0x1BE1674 Offset: 0x1BE1674 VA: 0x1BE1674
	private void ValidateTextureDesc(in TextureDesc desc) { }

	// RVA: 0x1BE1744 Offset: 0x1BE1744 VA: 0x1BE1744
	private void ValidateRendererListDesc(in RendererListDesc desc) { }

	// RVA: 0x1BE1E38 Offset: 0x1BE1E38 VA: 0x1BE1E38
	private bool TryGetRenderTarget(int hashCode, out RTHandle rt) { }

	// RVA: 0x1BDE520 Offset: 0x1BDE520 VA: 0x1BDE520
	internal void CreateRendererLists(List<RenderGraphResource> rendererLists) { }

	// RVA: 0x1BDEAE0 Offset: 0x1BDEAE0 VA: 0x1BDEAE0
	internal void Clear() { }

	// RVA: 0x1BDD5A0 Offset: 0x1BDD5A0 VA: 0x1BDD5A0
	internal void Cleanup() { }

	// RVA: 0x1BE1BBC Offset: 0x1BE1BBC VA: 0x1BE1BBC
	private void LogTextureCreation(RTHandle rt, bool cleared) { }

	// RVA: 0x1BE21AC Offset: 0x1BE21AC VA: 0x1BE21AC
	private void LogTextureRelease(RTHandle rt) { }

	// RVA: 0x1BE27DC Offset: 0x1BE27DC VA: 0x1BE27DC
	private void LogResources() { }

	// RVA: 0x1BE2D5C Offset: 0x1BE2D5C VA: 0x1BE2D5C
	private static void .cctor() { }
}

// Namespace: 
