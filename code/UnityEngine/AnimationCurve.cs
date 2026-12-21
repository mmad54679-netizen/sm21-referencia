// namespace: UnityEngine
// kind: class
// source: dump.cs lines 264691-264834

public class AnimationCurve : IEquatable<AnimationCurve> // TypeDefIndex: 3821
{
	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public Keyframe[] keys { get; set; }
	public Keyframe Item { get; }
	public int length { get; }
	public WrapMode preWrapMode { set; }
	public WrapMode postWrapMode { set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB4AA4 Offset: 0xDB4AA4 VA: 0xDB4AA4
	// RVA: 0x2305748 Offset: 0x2305748 VA: 0x2305748
	private static void Internal_Destroy(IntPtr ptr) { }

	[FreeFunctionAttribute] // RVA: 0xDB4AE8 Offset: 0xDB4AE8 VA: 0xDB4AE8
	// RVA: 0x2305788 Offset: 0x2305788 VA: 0x2305788
	private static IntPtr Internal_Create(Keyframe[] keys) { }

	[FreeFunctionAttribute] // RVA: 0xDB4B2C Offset: 0xDB4B2C VA: 0xDB4B2C
	// RVA: 0x23057C8 Offset: 0x23057C8 VA: 0x23057C8
	private bool Internal_Equals(IntPtr other) { }

	// RVA: 0x2305818 Offset: 0x2305818 VA: 0x2305818 Slot: 1
	protected override void Finalize() { }

	[ThreadSafeAttribute] // RVA: 0xDB4B74 Offset: 0xDB4B74 VA: 0xDB4B74
	// RVA: 0x23058B4 Offset: 0x23058B4 VA: 0x23058B4
	public float Evaluate(float time) { }

	// RVA: 0x2305904 Offset: 0x2305904 VA: 0x2305904
	public Keyframe[] get_keys() { }

	// RVA: 0x2305984 Offset: 0x2305984 VA: 0x2305984
	public void set_keys(Keyframe[] value) { }

	[FreeFunctionAttribute] // RVA: 0xDB4B84 Offset: 0xDB4B84 VA: 0xDB4B84
	// RVA: 0x2305A24 Offset: 0x2305A24 VA: 0x2305A24
	public int AddKey(float time, float value) { }

	// RVA: 0x2305A7C Offset: 0x2305A7C VA: 0x2305A7C
	public int AddKey(Keyframe key) { }

	[NativeMethodAttribute] // RVA: 0xDB4BCC Offset: 0xDB4BCC VA: 0xDB4BCC
	// RVA: 0x2305ADC Offset: 0x2305ADC VA: 0x2305ADC
	private int AddKey_Internal(Keyframe key) { }

	[FreeFunctionAttribute] // RVA: 0xDB4C10 Offset: 0xDB4C10 VA: 0xDB4C10
	[NativeThrowsAttribute] // RVA: 0xDB4C10 Offset: 0xDB4C10 VA: 0xDB4C10
	// RVA: 0x2305B7C Offset: 0x2305B7C VA: 0x2305B7C
	public int MoveKey(int index, Keyframe key) { }

	[FreeFunctionAttribute] // RVA: 0xDB4C68 Offset: 0xDB4C68 VA: 0xDB4C68
	[NativeThrowsAttribute] // RVA: 0xDB4C68 Offset: 0xDB4C68 VA: 0xDB4C68
	// RVA: 0x2305C2C Offset: 0x2305C2C VA: 0x2305C2C
	public void RemoveKey(int index) { }

	// RVA: 0x2305C7C Offset: 0x2305C7C VA: 0x2305C7C
	public Keyframe get_Item(int index) { }

	[NativeMethodAttribute] // RVA: 0xDB4CC0 Offset: 0xDB4CC0 VA: 0xDB4CC0
	// RVA: 0x2305D98 Offset: 0x2305D98 VA: 0x2305D98
	public int get_length() { }

	[FreeFunctionAttribute] // RVA: 0xDB4D04 Offset: 0xDB4D04 VA: 0xDB4D04
	// RVA: 0x23059D4 Offset: 0x23059D4 VA: 0x23059D4
	private void SetKeys(Keyframe[] keys) { }

	[FreeFunctionAttribute] // RVA: 0xDB4D4C Offset: 0xDB4D4C VA: 0xDB4D4C
	[NativeThrowsAttribute] // RVA: 0xDB4D4C Offset: 0xDB4D4C VA: 0xDB4D4C
	// RVA: 0x2305D18 Offset: 0x2305D18 VA: 0x2305D18
	private Keyframe GetKey(int index) { }

	[FreeFunctionAttribute] // RVA: 0xDB4DA4 Offset: 0xDB4DA4 VA: 0xDB4DA4
	// RVA: 0x2305944 Offset: 0x2305944 VA: 0x2305944
	private Keyframe[] GetKeys() { }

	[NativeThrowsAttribute] // RVA: 0xDB4DEC Offset: 0xDB4DEC VA: 0xDB4DEC
	[FreeFunctionAttribute] // RVA: 0xDB4DEC Offset: 0xDB4DEC VA: 0xDB4DEC
	// RVA: 0x2305E30 Offset: 0x2305E30 VA: 0x2305E30
	public void SmoothTangents(int index, float weight) { }

	// RVA: 0x2305E90 Offset: 0x2305E90 VA: 0x2305E90
	public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	// RVA: 0x2306050 Offset: 0x2306050 VA: 0x2306050
	public static AnimationCurve EaseInOut(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	[NativeMethodAttribute] // RVA: 0xDB4E48 Offset: 0xDB4E48 VA: 0xDB4E48
	// RVA: 0x2306184 Offset: 0x2306184 VA: 0x2306184
	public void set_preWrapMode(WrapMode value) { }

	[NativeMethodAttribute] // RVA: 0xDB4E8C Offset: 0xDB4E8C VA: 0xDB4E8C
	// RVA: 0x23061D4 Offset: 0x23061D4 VA: 0x23061D4
	public void set_postWrapMode(WrapMode value) { }

	// RVA: 0x2305FE0 Offset: 0x2305FE0 VA: 0x2305FE0
	public void .ctor(Keyframe[] keys) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB4ED0 Offset: 0xDB4ED0 VA: 0xDB4ED0
	// RVA: 0x2306224 Offset: 0x2306224 VA: 0x2306224
	public void .ctor() { }

	// RVA: 0x2306274 Offset: 0x2306274 VA: 0x2306274 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x2306350 Offset: 0x2306350 VA: 0x2306350 Slot: 4
	public bool Equals(AnimationCurve other) { }

	// RVA: 0x2306420 Offset: 0x2306420 VA: 0x2306420 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2305B2C Offset: 0x2305B2C VA: 0x2305B2C
	private int AddKey_Internal_Injected(ref Keyframe key) { }

	// RVA: 0x2305BD4 Offset: 0x2305BD4 VA: 0x2305BD4
	private int MoveKey_Injected(int index, ref Keyframe key) { }

	// RVA: 0x2305DD8 Offset: 0x2305DD8 VA: 0x2305DD8
	private void GetKey_Injected(int index, out Keyframe ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
[NativeHeaderAttribute] // RVA: 0xDAD05C Offset: 0xDAD05C VA: 0xDAD05C
