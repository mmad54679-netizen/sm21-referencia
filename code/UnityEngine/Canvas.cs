// namespace: UnityEngine
// kind: class
// source: dump.cs lines 291376-291502

public sealed class Canvas : Behaviour // TypeDefIndex: 4572
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDD4998 Offset: 0xDD4998 VA: 0xDD4998
	[DebuggerBrowsableAttribute] // RVA: 0xDD4998 Offset: 0xDD4998 VA: 0xDD4998
	private static Canvas.WillRenderCanvases willRenderCanvases; // 0x0

	// Properties
	public RenderMode renderMode { get; set; }
	public bool isRootCanvas { get; }
	public float scaleFactor { get; set; }
	public float referencePixelsPerUnit { get; set; }
	public bool pixelPerfect { get; }
	public float planeDistance { get; set; }
	public int renderOrder { get; }
	public bool overrideSorting { get; set; }
	public int sortingOrder { get; set; }
	public int targetDisplay { get; }
	public int sortingLayerID { get; set; }
	public AdditionalCanvasShaderChannels additionalShaderChannels { get; set; }
	public string sortingLayerName { set; }
	public Canvas rootCanvas { get; }
	[NativePropertyAttribute] // RVA: 0xDD4C68 Offset: 0xDD4C68 VA: 0xDD4C68
	public Camera worldCamera { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDD4A88 Offset: 0xDD4A88 VA: 0xDD4A88
	// RVA: 0x2BBAB58 Offset: 0x2BBAB58 VA: 0x2BBAB58
	public static void add_willRenderCanvases(Canvas.WillRenderCanvases value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDD4A98 Offset: 0xDD4A98 VA: 0xDD4A98
	// RVA: 0x2BBAC0C Offset: 0x2BBAC0C VA: 0x2BBAC0C
	public static void remove_willRenderCanvases(Canvas.WillRenderCanvases value) { }

	// RVA: 0x2BBACC0 Offset: 0x2BBACC0 VA: 0x2BBACC0
	public RenderMode get_renderMode() { }

	// RVA: 0x2BBAD00 Offset: 0x2BBAD00 VA: 0x2BBAD00
	public void set_renderMode(RenderMode value) { }

	// RVA: 0x2BBAD50 Offset: 0x2BBAD50 VA: 0x2BBAD50
	public bool get_isRootCanvas() { }

	// RVA: 0x2BBAD90 Offset: 0x2BBAD90 VA: 0x2BBAD90
	public float get_scaleFactor() { }

	// RVA: 0x2BBADD0 Offset: 0x2BBADD0 VA: 0x2BBADD0
	public void set_scaleFactor(float value) { }

	// RVA: 0x2BBAE20 Offset: 0x2BBAE20 VA: 0x2BBAE20
	public float get_referencePixelsPerUnit() { }

	// RVA: 0x2BBAE60 Offset: 0x2BBAE60 VA: 0x2BBAE60
	public void set_referencePixelsPerUnit(float value) { }

	// RVA: 0x2BBAEB0 Offset: 0x2BBAEB0 VA: 0x2BBAEB0
	public bool get_pixelPerfect() { }

	// RVA: 0x2BBAEF0 Offset: 0x2BBAEF0 VA: 0x2BBAEF0
	public float get_planeDistance() { }

	// RVA: 0x2BBAF30 Offset: 0x2BBAF30 VA: 0x2BBAF30
	public void set_planeDistance(float value) { }

	// RVA: 0x2BBAF80 Offset: 0x2BBAF80 VA: 0x2BBAF80
	public int get_renderOrder() { }

	// RVA: 0x2BBAFC0 Offset: 0x2BBAFC0 VA: 0x2BBAFC0
	public bool get_overrideSorting() { }

	// RVA: 0x2BBB000 Offset: 0x2BBB000 VA: 0x2BBB000
	public void set_overrideSorting(bool value) { }

	// RVA: 0x2BBB050 Offset: 0x2BBB050 VA: 0x2BBB050
	public int get_sortingOrder() { }

	// RVA: 0x2BBB090 Offset: 0x2BBB090 VA: 0x2BBB090
	public void set_sortingOrder(int value) { }

	// RVA: 0x2BBB0E0 Offset: 0x2BBB0E0 VA: 0x2BBB0E0
	public int get_targetDisplay() { }

	// RVA: 0x2BBB120 Offset: 0x2BBB120 VA: 0x2BBB120
	public int get_sortingLayerID() { }

	// RVA: 0x2BBB160 Offset: 0x2BBB160 VA: 0x2BBB160
	public void set_sortingLayerID(int value) { }

	// RVA: 0x2BBB1B0 Offset: 0x2BBB1B0 VA: 0x2BBB1B0
	public AdditionalCanvasShaderChannels get_additionalShaderChannels() { }

	// RVA: 0x2BBB1F0 Offset: 0x2BBB1F0 VA: 0x2BBB1F0
	public void set_additionalShaderChannels(AdditionalCanvasShaderChannels value) { }

	// RVA: 0x2BBB240 Offset: 0x2BBB240 VA: 0x2BBB240
	public void set_sortingLayerName(string value) { }

	// RVA: 0x2BBB290 Offset: 0x2BBB290 VA: 0x2BBB290
	public Canvas get_rootCanvas() { }

	// RVA: 0x2BBB2D0 Offset: 0x2BBB2D0 VA: 0x2BBB2D0
	public Camera get_worldCamera() { }

	// RVA: 0x2BBB310 Offset: 0x2BBB310 VA: 0x2BBB310
	public void set_worldCamera(Camera value) { }

	[FreeFunctionAttribute] // RVA: 0xDD4AA8 Offset: 0xDD4AA8 VA: 0xDD4AA8
	// RVA: 0x2BBB360 Offset: 0x2BBB360 VA: 0x2BBB360
	public static Material GetDefaultCanvasMaterial() { }

	[FreeFunctionAttribute] // RVA: 0xDD4AE0 Offset: 0xDD4AE0 VA: 0xDD4AE0
	// RVA: 0x2BBB394 Offset: 0x2BBB394 VA: 0x2BBB394
	public static Material GetETC1SupportedCanvasMaterial() { }

	// RVA: 0x2BBB3C8 Offset: 0x2BBB3C8 VA: 0x2BBB3C8
	public static void ForceUpdateCanvases() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDD4B18 Offset: 0xDD4B18 VA: 0xDD4B18
	// RVA: 0x2BBB3CC Offset: 0x2BBB3CC VA: 0x2BBB3CC
	private static void SendWillRenderCanvases() { }

	// RVA: 0x2BBB638 Offset: 0x2BBB638 VA: 0x2BBB638
	public void .ctor() { }
}

// Namespace: 
