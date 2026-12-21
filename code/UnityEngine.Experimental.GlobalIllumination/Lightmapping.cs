// namespace: UnityEngine.Experimental.GlobalIllumination
// kind: class
// source: dump.cs lines 283109-283139

public static class Lightmapping // TypeDefIndex: 4352
{
	// Fields
	[RequiredByNativeCodeAttribute] // RVA: 0xDB46B0 Offset: 0xDB46B0 VA: 0xDB46B0
	private static readonly Lightmapping.RequestLightsDelegate s_DefaultDelegate; // 0x0
	[RequiredByNativeCodeAttribute] // RVA: 0xDB46C0 Offset: 0xDB46C0 VA: 0xDB46C0
	private static Lightmapping.RequestLightsDelegate s_RequestLightsDelegate; // 0x8

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBC5AC Offset: 0xDBC5AC VA: 0xDBC5AC
	// RVA: 0x231512C Offset: 0x231512C VA: 0x231512C
	public static void SetDelegate(Lightmapping.RequestLightsDelegate del) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBC5BC Offset: 0xDBC5BC VA: 0xDBC5BC
	// RVA: 0x23151BC Offset: 0x23151BC VA: 0x23151BC
	public static Lightmapping.RequestLightsDelegate GetDelegate() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBC5CC Offset: 0xDBC5CC VA: 0xDBC5CC
	// RVA: 0x2315224 Offset: 0x2315224 VA: 0x2315224
	public static void ResetDelegate() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBC5DC Offset: 0xDBC5DC VA: 0xDBC5DC
	// RVA: 0x2315290 Offset: 0x2315290 VA: 0x2315290
	internal static void RequestLights(Light[] lights, IntPtr outLightsPtr, int outLightsCount) { }

	// RVA: 0x231576C Offset: 0x231576C VA: 0x231576C
	private static void .cctor() { }
}

// Namespace: 
