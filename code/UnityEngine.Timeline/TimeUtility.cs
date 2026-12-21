// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 352284-352341

internal static class TimeUtility // TypeDefIndex: 6034
{
	// Fields
	public static readonly double kTimeEpsilon; // 0x0
	public static readonly double kFrameRateEpsilon; // 0x8
	public static readonly double k_MaxTimelineDurationInSeconds; // 0x10

	// Methods

	// RVA: 0x1E53180 Offset: 0x1E53180 VA: 0x1E53180
	private static void ValidateFrameRate(double frameRate) { }

	// RVA: 0x1E53238 Offset: 0x1E53238 VA: 0x1E53238
	public static int ToFrames(double time, double frameRate) { }

	// RVA: 0x1E5341C Offset: 0x1E5341C VA: 0x1E5341C
	public static double ToExactFrames(double time, double frameRate) { }

	// RVA: 0x1E53494 Offset: 0x1E53494 VA: 0x1E53494
	public static double FromFrames(int frames, double frameRate) { }

	// RVA: 0x1E53510 Offset: 0x1E53510 VA: 0x1E53510
	public static double FromFrames(double frames, double frameRate) { }

	// RVA: 0x1E53588 Offset: 0x1E53588 VA: 0x1E53588
	public static bool OnFrameBoundary(double time, double frameRate) { }

	// RVA: 0x1E53368 Offset: 0x1E53368 VA: 0x1E53368
	public static double GetEpsilon(double time, double frameRate) { }

	// RVA: 0x1E5360C Offset: 0x1E5360C VA: 0x1E5360C
	public static bool OnFrameBoundary(double time, double frameRate, double epsilon) { }

	// RVA: 0x1E53738 Offset: 0x1E53738 VA: 0x1E53738
	public static double RoundToFrame(double time, double frameRate) { }

	// RVA: 0x1E537F8 Offset: 0x1E537F8 VA: 0x1E537F8
	public static string TimeAsFrames(double timeValue, double frameRate, string format = "F2") { }

	// RVA: 0x1E538F8 Offset: 0x1E538F8 VA: 0x1E538F8
	public static string TimeAsTimeCode(double timeValue, double frameRate, string format = "F2") { }

	// RVA: 0x1E53D80 Offset: 0x1E53D80 VA: 0x1E53D80
	public static double ParseTimeCode(string timeCode, double frameRate, double defaultValue) { }

	// RVA: 0x1E42474 Offset: 0x1E42474 VA: 0x1E42474
	public static double GetAnimationClipLength(AnimationClip clip) { }

	// RVA: 0x1E54310 Offset: 0x1E54310 VA: 0x1E54310
	private static string RemoveChar(string str, Func<char, bool> charToRemoveFunc) { }

	// RVA: 0x1E54424 Offset: 0x1E54424 VA: 0x1E54424
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE029EC Offset: 0xE029EC VA: 0xE029EC
[Serializable]
