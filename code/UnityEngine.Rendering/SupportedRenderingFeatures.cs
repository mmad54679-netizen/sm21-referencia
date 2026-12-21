// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 281011-281144

public class SupportedRenderingFeatures // TypeDefIndex: 4299
{
	// Fields
	private static SupportedRenderingFeatures s_Active; // 0x0
	[DebuggerBrowsableAttribute] // RVA: 0xDB423C Offset: 0xDB423C VA: 0xDB423C
	[CompilerGeneratedAttribute] // RVA: 0xDB423C Offset: 0xDB423C VA: 0xDB423C
	private SupportedRenderingFeatures.ReflectionProbeModes <reflectionProbeModes>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDB4278 Offset: 0xDB4278 VA: 0xDB4278
	[DebuggerBrowsableAttribute] // RVA: 0xDB4278 Offset: 0xDB4278 VA: 0xDB4278
	private SupportedRenderingFeatures.LightmapMixedBakeModes <defaultMixedLightingModes>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xDB42B4 Offset: 0xDB42B4 VA: 0xDB42B4
	[DebuggerBrowsableAttribute] // RVA: 0xDB42B4 Offset: 0xDB42B4 VA: 0xDB42B4
	private SupportedRenderingFeatures.LightmapMixedBakeModes <mixedLightingModes>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDB42F0 Offset: 0xDB42F0 VA: 0xDB42F0
	[DebuggerBrowsableAttribute] // RVA: 0xDB42F0 Offset: 0xDB42F0 VA: 0xDB42F0
	private LightmapBakeType <lightmapBakeTypes>k__BackingField; // 0x1C
	[DebuggerBrowsableAttribute] // RVA: 0xDB432C Offset: 0xDB432C VA: 0xDB432C
	[CompilerGeneratedAttribute] // RVA: 0xDB432C Offset: 0xDB432C VA: 0xDB432C
	private LightmapsMode <lightmapsModes>k__BackingField; // 0x20
	[DebuggerBrowsableAttribute] // RVA: 0xDB4368 Offset: 0xDB4368 VA: 0xDB4368
	[CompilerGeneratedAttribute] // RVA: 0xDB4368 Offset: 0xDB4368 VA: 0xDB4368
	private bool <enlighten>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xDB43A4 Offset: 0xDB43A4 VA: 0xDB43A4
	[DebuggerBrowsableAttribute] // RVA: 0xDB43A4 Offset: 0xDB43A4 VA: 0xDB43A4
	private bool <lightProbeProxyVolumes>k__BackingField; // 0x25
	[CompilerGeneratedAttribute] // RVA: 0xDB43E0 Offset: 0xDB43E0 VA: 0xDB43E0
	[DebuggerBrowsableAttribute] // RVA: 0xDB43E0 Offset: 0xDB43E0 VA: 0xDB43E0
	private bool <motionVectors>k__BackingField; // 0x26
	[CompilerGeneratedAttribute] // RVA: 0xDB441C Offset: 0xDB441C VA: 0xDB441C
	[DebuggerBrowsableAttribute] // RVA: 0xDB441C Offset: 0xDB441C VA: 0xDB441C
	private bool <receiveShadows>k__BackingField; // 0x27
	[DebuggerBrowsableAttribute] // RVA: 0xDB4458 Offset: 0xDB4458 VA: 0xDB4458
	[CompilerGeneratedAttribute] // RVA: 0xDB4458 Offset: 0xDB4458 VA: 0xDB4458
	private bool <reflectionProbes>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDB4494 Offset: 0xDB4494 VA: 0xDB4494
	[DebuggerBrowsableAttribute] // RVA: 0xDB4494 Offset: 0xDB4494 VA: 0xDB4494
	private bool <rendererPriority>k__BackingField; // 0x29
	[DebuggerBrowsableAttribute] // RVA: 0xDB44D0 Offset: 0xDB44D0 VA: 0xDB44D0
	[CompilerGeneratedAttribute] // RVA: 0xDB44D0 Offset: 0xDB44D0 VA: 0xDB44D0
	private bool <terrainDetailUnsupported>k__BackingField; // 0x2A
	[DebuggerBrowsableAttribute] // RVA: 0xDB450C Offset: 0xDB450C VA: 0xDB450C
	[CompilerGeneratedAttribute] // RVA: 0xDB450C Offset: 0xDB450C VA: 0xDB450C
	private bool <overridesEnvironmentLighting>k__BackingField; // 0x2B
	[DebuggerBrowsableAttribute] // RVA: 0xDB4548 Offset: 0xDB4548 VA: 0xDB4548
	[CompilerGeneratedAttribute] // RVA: 0xDB4548 Offset: 0xDB4548 VA: 0xDB4548
	private bool <overridesFog>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xDB4584 Offset: 0xDB4584 VA: 0xDB4584
	[DebuggerBrowsableAttribute] // RVA: 0xDB4584 Offset: 0xDB4584 VA: 0xDB4584
	private bool <overridesOtherLightingSettings>k__BackingField; // 0x2D
	[DebuggerBrowsableAttribute] // RVA: 0xDB45C0 Offset: 0xDB45C0 VA: 0xDB45C0
	[CompilerGeneratedAttribute] // RVA: 0xDB45C0 Offset: 0xDB45C0 VA: 0xDB45C0
	private bool <editableMaterialRenderQueue>k__BackingField; // 0x2E
	[CompilerGeneratedAttribute] // RVA: 0xDB45FC Offset: 0xDB45FC VA: 0xDB45FC
	[DebuggerBrowsableAttribute] // RVA: 0xDB45FC Offset: 0xDB45FC VA: 0xDB45FC
	private bool <overridesLODBias>k__BackingField; // 0x2F
	[CompilerGeneratedAttribute] // RVA: 0xDB4638 Offset: 0xDB4638 VA: 0xDB4638
	[DebuggerBrowsableAttribute] // RVA: 0xDB4638 Offset: 0xDB4638 VA: 0xDB4638
	private bool <overridesMaximumLODLevel>k__BackingField; // 0x30

	// Properties
	public static SupportedRenderingFeatures active { get; set; }
	public SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes { get; }
	public SupportedRenderingFeatures.LightmapMixedBakeModes mixedLightingModes { get; }
	public LightmapBakeType lightmapBakeTypes { get; }
	public LightmapsMode lightmapsModes { get; }
	public bool enlighten { get; }

	// Methods

	// RVA: 0x2300198 Offset: 0x2300198 VA: 0x2300198
	public static SupportedRenderingFeatures get_active() { }

	// RVA: 0x22FC27C Offset: 0x22FC27C VA: 0x22FC27C
	public static void set_active(SupportedRenderingFeatures value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB558 Offset: 0xDBB558 VA: 0xDBB558
	// RVA: 0x2300290 Offset: 0x2300290 VA: 0x2300290
	public SupportedRenderingFeatures.LightmapMixedBakeModes get_defaultMixedLightingModes() { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB568 Offset: 0xDBB568 VA: 0xDBB568
	// RVA: 0x2300298 Offset: 0x2300298 VA: 0x2300298
	public SupportedRenderingFeatures.LightmapMixedBakeModes get_mixedLightingModes() { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB578 Offset: 0xDBB578 VA: 0xDBB578
	// RVA: 0x23002A0 Offset: 0x23002A0 VA: 0x23002A0
	public LightmapBakeType get_lightmapBakeTypes() { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB588 Offset: 0xDBB588 VA: 0xDBB588
	// RVA: 0x23002A8 Offset: 0x23002A8 VA: 0x23002A8
	public LightmapsMode get_lightmapsModes() { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB598 Offset: 0xDBB598 VA: 0xDBB598
	// RVA: 0x23002B0 Offset: 0x23002B0 VA: 0x23002B0
	public bool get_enlighten() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB5A8 Offset: 0xDBB5A8 VA: 0xDBB5A8
	// RVA: 0x23002B8 Offset: 0x23002B8 VA: 0x23002B8
	internal static void FallbackMixedLightingModeByRef(IntPtr fallbackModePtr) { }

	// RVA: 0x230041C Offset: 0x230041C VA: 0x230041C
	internal static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB5B8 Offset: 0xDBB5B8 VA: 0xDBB5B8
	// RVA: 0x2300498 Offset: 0x2300498 VA: 0x2300498
	internal static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, IntPtr isSupportedPtr) { }

	// RVA: 0x23005C8 Offset: 0x23005C8 VA: 0x23005C8
	internal static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB5C8 Offset: 0xDBB5C8 VA: 0xDBB5C8
	// RVA: 0x2300644 Offset: 0x2300644 VA: 0x2300644
	internal static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, IntPtr isSupportedPtr) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB5D8 Offset: 0xDBB5D8 VA: 0xDBB5D8
	// RVA: 0x2300794 Offset: 0x2300794 VA: 0x2300794
	internal static void IsLightmapsModeSupportedByRef(LightmapsMode mode, IntPtr isSupportedPtr) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB5E8 Offset: 0xDBB5E8 VA: 0xDBB5E8
	// RVA: 0x2300830 Offset: 0x2300830 VA: 0x2300830
	internal static void IsLightmapperSupportedByRef(int lightmapper, IntPtr isSupportedPtr) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB5F8 Offset: 0xDBB5F8 VA: 0xDBB5F8
	// RVA: 0x23008F8 Offset: 0x23008F8 VA: 0x23008F8
	internal static void FallbackLightmapperByRef(IntPtr lightmapperPtr) { }

	// RVA: 0x22FC240 Offset: 0x22FC240 VA: 0x22FC240
	public void .ctor() { }

	// RVA: 0x2300918 Offset: 0x2300918 VA: 0x2300918
	private static void .cctor() { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xDB1620 Offset: 0xDB1620 VA: 0xDB1620
