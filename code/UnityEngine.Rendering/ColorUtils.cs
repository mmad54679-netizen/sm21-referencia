// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 314289-314336

public static class ColorUtils // TypeDefIndex: 5144
{
	// Methods

	// RVA: 0x1BE734C Offset: 0x1BE734C VA: 0x1BE734C
	public static float StandardIlluminantY(float x) { }

	// RVA: 0x1BE7378 Offset: 0x1BE7378 VA: 0x1BE7378
	public static Vector3 CIExyToLMS(float x, float y) { }

	// RVA: 0x1BE7438 Offset: 0x1BE7438 VA: 0x1BE7438
	public static Vector3 ColorBalanceToLMSCoeffs(float temperature, float tint) { }

	// RVA: 0x1BE752C Offset: 0x1BE752C VA: 0x1BE752C
	public static ValueTuple<Vector4, Vector4, Vector4> PrepareShadowsMidtonesHighlights(in Vector4 inShadows, in Vector4 inMidtones, in Vector4 inHighlights) { }

	// RVA: 0x1BE7814 Offset: 0x1BE7814 VA: 0x1BE7814
	public static ValueTuple<Vector4, Vector4, Vector4> PrepareLiftGammaGain(in Vector4 inLift, in Vector4 inGamma, in Vector4 inGain) { }

	// RVA: 0x1BE7B3C Offset: 0x1BE7B3C VA: 0x1BE7B3C
	public static ValueTuple<Vector4, Vector4> PrepareSplitToning(in Vector4 inShadows, in Vector4 inHighlights, float balance) { }

	// RVA: 0x1BE7B04 Offset: 0x1BE7B04 VA: 0x1BE7B04
	public static float Luminance(in Color color) { }

	// RVA: 0x1BE7BD0 Offset: 0x1BE7BD0 VA: 0x1BE7BD0
	public static float ComputeEV100(float aperture, float shutterSpeed, float ISO) { }

	// RVA: 0x1BE7C68 Offset: 0x1BE7C68 VA: 0x1BE7C68
	public static float ConvertEV100ToExposure(float EV100) { }

	// RVA: 0x1BE7CEC Offset: 0x1BE7CEC VA: 0x1BE7CEC
	public static float ConvertExposureToEV100(float exposure) { }

	// RVA: 0x1BE7D70 Offset: 0x1BE7D70 VA: 0x1BE7D70
	public static float ComputeEV100FromAvgLuminance(float avgLuminance) { }

	// RVA: 0x1BE7DF4 Offset: 0x1BE7DF4 VA: 0x1BE7DF4
	public static float ComputeISO(float aperture, float shutterSpeed, float targetEV100) { }

	// RVA: 0x1BE7E8C Offset: 0x1BE7E8C VA: 0x1BE7E8C
	public static uint ToHex(Color c) { }

	// RVA: 0x1BE7EF4 Offset: 0x1BE7EF4 VA: 0x1BE7EF4
	public static Color ToRGBA(uint hex) { }
}

// Namespace: UnityEngine.Rendering
