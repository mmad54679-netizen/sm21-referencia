// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 315346-315986

public class VolumeParameter<T> : VolumeParameter, IEquatable<VolumeParameter<T>> // TypeDefIndex: 5170
{
	// Fields
	[SerializeField] // RVA: 0xDF566C Offset: 0xDF566C VA: 0xDF566C
	protected T m_Value; // 0x0

	// Properties
	public virtual T value { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 12
	public virtual T get_value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E954 Offset: 0x2B2E954 VA: 0x2B2E954
	|-VolumeParameter<bool>.get_value
	|
	|-RVA: 0x2B2EFF0 Offset: 0x2B2EFF0 VA: 0x2B2EFF0
	|-VolumeParameter<int>.get_value
	|
	|-RVA: 0x2B2F664 Offset: 0x2B2F664 VA: 0x2B2F664
	|-VolumeParameter<Int32Enum>.get_value
	|-VolumeParameter<DepthOfFieldMode>.get_value
	|-VolumeParameter<FilmGrainLookup>.get_value
	|-VolumeParameter<MotionBlurMode>.get_value
	|-VolumeParameter<MotionBlurQuality>.get_value
	|-VolumeParameter<TonemappingMode>.get_value
	|
	|-RVA: 0x2B2FD44 Offset: 0x2B2FD44 VA: 0x2B2FD44
	|-VolumeParameter<object>.get_value
	|-VolumeParameter<AnimationCurve>.get_value
	|-VolumeParameter<Cubemap>.get_value
	|-VolumeParameter<RenderTexture>.get_value
	|-VolumeParameter<TextureCurve>.get_value
	|-VolumeParameter<Texture>.get_value
	|
	|-RVA: 0x2B30348 Offset: 0x2B30348 VA: 0x2B30348
	|-VolumeParameter<float>.get_value
	|
	|-RVA: 0x2B309C0 Offset: 0x2B309C0 VA: 0x2B309C0
	|-VolumeParameter<Color>.get_value
	|
	|-RVA: 0x2B31154 Offset: 0x2B31154 VA: 0x2B31154
	|-VolumeParameter<LayerMask>.get_value
	|
	|-RVA: 0x2B31884 Offset: 0x2B31884 VA: 0x2B31884
	|-VolumeParameter<Vector2>.get_value
	|
	|-RVA: 0x2B31F48 Offset: 0x2B31F48 VA: 0x2B31F48
	|-VolumeParameter<Vector3>.get_value
	|
	|-RVA: 0x2B3269C Offset: 0x2B3269C VA: 0x2B3269C
	|-VolumeParameter<Vector4>.get_value
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void set_value(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E95C Offset: 0x2B2E95C VA: 0x2B2E95C
	|-VolumeParameter<bool>.set_value
	|
	|-RVA: 0x2B2EFF8 Offset: 0x2B2EFF8 VA: 0x2B2EFF8
	|-VolumeParameter<int>.set_value
	|
	|-RVA: 0x2B2F66C Offset: 0x2B2F66C VA: 0x2B2F66C
	|-VolumeParameter<Int32Enum>.set_value
	|-VolumeParameter<DepthOfFieldMode>.set_value
	|-VolumeParameter<FilmGrainLookup>.set_value
	|-VolumeParameter<MotionBlurMode>.set_value
	|-VolumeParameter<MotionBlurQuality>.set_value
	|-VolumeParameter<TonemappingMode>.set_value
	|
	|-RVA: 0x2B2FD4C Offset: 0x2B2FD4C VA: 0x2B2FD4C
	|-VolumeParameter<object>.set_value
	|-VolumeParameter<AnimationCurve>.set_value
	|-VolumeParameter<Cubemap>.set_value
	|-VolumeParameter<RenderTexture>.set_value
	|-VolumeParameter<TextureCurve>.set_value
	|-VolumeParameter<Texture>.set_value
	|
	|-RVA: 0x2B30350 Offset: 0x2B30350 VA: 0x2B30350
	|-VolumeParameter<float>.set_value
	|
	|-RVA: 0x2B309CC Offset: 0x2B309CC VA: 0x2B309CC
	|-VolumeParameter<Color>.set_value
	|
	|-RVA: 0x2B3115C Offset: 0x2B3115C VA: 0x2B3115C
	|-VolumeParameter<LayerMask>.set_value
	|
	|-RVA: 0x2B3188C Offset: 0x2B3188C VA: 0x2B3188C
	|-VolumeParameter<Vector2>.set_value
	|
	|-RVA: 0x2B31F54 Offset: 0x2B31F54 VA: 0x2B31F54
	|-VolumeParameter<Vector3>.set_value
	|
	|-RVA: 0x2B326A8 Offset: 0x2B326A8 VA: 0x2B326A8
	|-VolumeParameter<Vector4>.set_value
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E968 Offset: 0x2B2E968 VA: 0x2B2E968
	|-VolumeParameter<bool>..ctor
	|
	|-RVA: 0x2B2F000 Offset: 0x2B2F000 VA: 0x2B2F000
	|-VolumeParameter<int>..ctor
	|
	|-RVA: 0x2B2F674 Offset: 0x2B2F674 VA: 0x2B2F674
	|-VolumeParameter<Int32Enum>..ctor
	|
	|-RVA: 0x2B2FD54 Offset: 0x2B2FD54 VA: 0x2B2FD54
	|-VolumeParameter<object>..ctor
	|
	|-RVA: 0x2B30358 Offset: 0x2B30358 VA: 0x2B30358
	|-VolumeParameter<float>..ctor
	|
	|-RVA: 0x2B309D8 Offset: 0x2B309D8 VA: 0x2B309D8
	|-VolumeParameter<Color>..ctor
	|
	|-RVA: 0x2B31164 Offset: 0x2B31164 VA: 0x2B31164
	|-VolumeParameter<LayerMask>..ctor
	|
	|-RVA: 0x2B31894 Offset: 0x2B31894 VA: 0x2B31894
	|-VolumeParameter<Vector2>..ctor
	|
	|-RVA: 0x2B31F60 Offset: 0x2B31F60 VA: 0x2B31F60
	|-VolumeParameter<Vector3>..ctor
	|
	|-RVA: 0x2B326B4 Offset: 0x2B326B4 VA: 0x2B326B4
	|-VolumeParameter<Vector4>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(T value, bool overrideState) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E994 Offset: 0x2B2E994 VA: 0x2B2E994
	|-VolumeParameter<bool>..ctor
	|
	|-RVA: 0x2B2F02C Offset: 0x2B2F02C VA: 0x2B2F02C
	|-VolumeParameter<int>..ctor
	|
	|-RVA: 0x2B2F6A0 Offset: 0x2B2F6A0 VA: 0x2B2F6A0
	|-VolumeParameter<Int32Enum>..ctor
	|-VolumeParameter<DepthOfFieldMode>..ctor
	|-VolumeParameter<FilmGrainLookup>..ctor
	|-VolumeParameter<MotionBlurMode>..ctor
	|-VolumeParameter<MotionBlurQuality>..ctor
	|-VolumeParameter<TonemappingMode>..ctor
	|
	|-RVA: 0x2B2FD80 Offset: 0x2B2FD80 VA: 0x2B2FD80
	|-VolumeParameter<object>..ctor
	|-VolumeParameter<AnimationCurve>..ctor
	|-VolumeParameter<Cubemap>..ctor
	|-VolumeParameter<RenderTexture>..ctor
	|-VolumeParameter<TextureCurve>..ctor
	|-VolumeParameter<Texture>..ctor
	|
	|-RVA: 0x2B30384 Offset: 0x2B30384 VA: 0x2B30384
	|-VolumeParameter<float>..ctor
	|
	|-RVA: 0x2B30A10 Offset: 0x2B30A10 VA: 0x2B30A10
	|-VolumeParameter<Color>..ctor
	|
	|-RVA: 0x2B31190 Offset: 0x2B31190 VA: 0x2B31190
	|-VolumeParameter<LayerMask>..ctor
	|
	|-RVA: 0x2B318C4 Offset: 0x2B318C4 VA: 0x2B318C4
	|-VolumeParameter<Vector2>..ctor
	|
	|-RVA: 0x2B31F94 Offset: 0x2B31F94 VA: 0x2B31F94
	|-VolumeParameter<Vector3>..ctor
	|
	|-RVA: 0x2B326EC Offset: 0x2B326EC VA: 0x2B326EC
	|-VolumeParameter<Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	internal override void Interp(VolumeParameter from, VolumeParameter to, float t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E9E8 Offset: 0x2B2E9E8 VA: 0x2B2E9E8
	|-VolumeParameter<bool>.Interp
	|
	|-RVA: 0x2B2F07C Offset: 0x2B2F07C VA: 0x2B2F07C
	|-VolumeParameter<int>.Interp
	|
	|-RVA: 0x2B2F6F0 Offset: 0x2B2F6F0 VA: 0x2B2F6F0
	|-VolumeParameter<Int32Enum>.Interp
	|-VolumeParameter<DepthOfFieldMode>.Interp
	|-VolumeParameter<FilmGrainLookup>.Interp
	|-VolumeParameter<MotionBlurMode>.Interp
	|-VolumeParameter<MotionBlurQuality>.Interp
	|-VolumeParameter<TonemappingMode>.Interp
	|
	|-RVA: 0x2B2FDD0 Offset: 0x2B2FDD0 VA: 0x2B2FDD0
	|-VolumeParameter<object>.Interp
	|-VolumeParameter<AnimationCurve>.Interp
	|-VolumeParameter<Cubemap>.Interp
	|-VolumeParameter<RenderTexture>.Interp
	|-VolumeParameter<TextureCurve>.Interp
	|-VolumeParameter<Texture>.Interp
	|
	|-RVA: 0x2B303D4 Offset: 0x2B303D4 VA: 0x2B303D4
	|-VolumeParameter<float>.Interp
	|
	|-RVA: 0x2B30A78 Offset: 0x2B30A78 VA: 0x2B30A78
	|-VolumeParameter<Color>.Interp
	|
	|-RVA: 0x2B311E0 Offset: 0x2B311E0 VA: 0x2B311E0
	|-VolumeParameter<LayerMask>.Interp
	|
	|-RVA: 0x2B31918 Offset: 0x2B31918 VA: 0x2B31918
	|-VolumeParameter<Vector2>.Interp
	|
	|-RVA: 0x2B31FF8 Offset: 0x2B31FF8 VA: 0x2B31FF8
	|-VolumeParameter<Vector3>.Interp
	|
	|-RVA: 0x2B32754 Offset: 0x2B32754 VA: 0x2B32754
	|-VolumeParameter<Vector4>.Interp
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void Interp(T from, T to, float t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EA84 Offset: 0x2B2EA84 VA: 0x2B2EA84
	|-VolumeParameter<bool>.Interp
	|
	|-RVA: 0x2B2F118 Offset: 0x2B2F118 VA: 0x2B2F118
	|-VolumeParameter<int>.Interp
	|
	|-RVA: 0x2B2F78C Offset: 0x2B2F78C VA: 0x2B2F78C
	|-VolumeParameter<Int32Enum>.Interp
	|-VolumeParameter<DepthOfFieldMode>.Interp
	|-VolumeParameter<FilmGrainLookup>.Interp
	|-VolumeParameter<MotionBlurMode>.Interp
	|-VolumeParameter<MotionBlurQuality>.Interp
	|-VolumeParameter<TonemappingMode>.Interp
	|
	|-RVA: 0x2B2FE6C Offset: 0x2B2FE6C VA: 0x2B2FE6C
	|-VolumeParameter<object>.Interp
	|-VolumeParameter<AnimationCurve>.Interp
	|-VolumeParameter<Cubemap>.Interp
	|-VolumeParameter<RenderTexture>.Interp
	|-VolumeParameter<TextureCurve>.Interp
	|-VolumeParameter<Texture>.Interp
	|
	|-RVA: 0x2B30470 Offset: 0x2B30470 VA: 0x2B30470
	|-VolumeParameter<float>.Interp
	|
	|-RVA: 0x2B30B54 Offset: 0x2B30B54 VA: 0x2B30B54
	|-VolumeParameter<Color>.Interp
	|
	|-RVA: 0x2B3127C Offset: 0x2B3127C VA: 0x2B3127C
	|-VolumeParameter<LayerMask>.Interp
	|
	|-RVA: 0x2B319C8 Offset: 0x2B319C8 VA: 0x2B319C8
	|-VolumeParameter<Vector2>.Interp
	|
	|-RVA: 0x2B320B4 Offset: 0x2B320B4 VA: 0x2B320B4
	|-VolumeParameter<Vector3>.Interp
	|
	|-RVA: 0x2B32830 Offset: 0x2B32830 VA: 0x2B32830
	|-VolumeParameter<Vector4>.Interp
	*/

	// RVA: -1 Offset: -1
	public void Override(T x) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EAA8 Offset: 0x2B2EAA8 VA: 0x2B2EAA8
	|-VolumeParameter<bool>.Override
	|
	|-RVA: 0x2B2F138 Offset: 0x2B2F138 VA: 0x2B2F138
	|-VolumeParameter<int>.Override
	|
	|-RVA: 0x2B2F7AC Offset: 0x2B2F7AC VA: 0x2B2F7AC
	|-VolumeParameter<Int32Enum>.Override
	|
	|-RVA: 0x2B2FE8C Offset: 0x2B2FE8C VA: 0x2B2FE8C
	|-VolumeParameter<object>.Override
	|
	|-RVA: 0x2B30490 Offset: 0x2B30490 VA: 0x2B30490
	|-VolumeParameter<float>.Override
	|
	|-RVA: 0x2B30B90 Offset: 0x2B30B90 VA: 0x2B30B90
	|-VolumeParameter<Color>.Override
	|
	|-RVA: 0x2B3129C Offset: 0x2B3129C VA: 0x2B3129C
	|-VolumeParameter<LayerMask>.Override
	|
	|-RVA: 0x2B319EC Offset: 0x2B319EC VA: 0x2B319EC
	|-VolumeParameter<Vector2>.Override
	|
	|-RVA: 0x2B320E0 Offset: 0x2B320E0 VA: 0x2B320E0
	|-VolumeParameter<Vector3>.Override
	|
	|-RVA: 0x2B3286C Offset: 0x2B3286C VA: 0x2B3286C
	|-VolumeParameter<Vector4>.Override
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public override void SetValue(VolumeParameter parameter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EAE8 Offset: 0x2B2EAE8 VA: 0x2B2EAE8
	|-VolumeParameter<bool>.SetValue
	|
	|-RVA: 0x2B2F174 Offset: 0x2B2F174 VA: 0x2B2F174
	|-VolumeParameter<int>.SetValue
	|
	|-RVA: 0x2B2F7E8 Offset: 0x2B2F7E8 VA: 0x2B2F7E8
	|-VolumeParameter<Int32Enum>.SetValue
	|-VolumeParameter<DepthOfFieldMode>.SetValue
	|-VolumeParameter<FilmGrainLookup>.SetValue
	|-VolumeParameter<MotionBlurMode>.SetValue
	|-VolumeParameter<MotionBlurQuality>.SetValue
	|-VolumeParameter<TonemappingMode>.SetValue
	|
	|-RVA: 0x2B2FEC8 Offset: 0x2B2FEC8 VA: 0x2B2FEC8
	|-VolumeParameter<object>.SetValue
	|-VolumeParameter<AnimationCurve>.SetValue
	|-VolumeParameter<Cubemap>.SetValue
	|-VolumeParameter<RenderTexture>.SetValue
	|-VolumeParameter<TextureCurve>.SetValue
	|-VolumeParameter<Texture>.SetValue
	|
	|-RVA: 0x2B304D4 Offset: 0x2B304D4 VA: 0x2B304D4
	|-VolumeParameter<float>.SetValue
	|
	|-RVA: 0x2B30BEC Offset: 0x2B30BEC VA: 0x2B30BEC
	|-VolumeParameter<Color>.SetValue
	|
	|-RVA: 0x2B312D8 Offset: 0x2B312D8 VA: 0x2B312D8
	|-VolumeParameter<LayerMask>.SetValue
	|
	|-RVA: 0x2B31A34 Offset: 0x2B31A34 VA: 0x2B31A34
	|-VolumeParameter<Vector2>.SetValue
	|
	|-RVA: 0x2B32138 Offset: 0x2B32138 VA: 0x2B32138
	|-VolumeParameter<Vector3>.SetValue
	|
	|-RVA: 0x2B328C8 Offset: 0x2B328C8 VA: 0x2B328C8
	|-VolumeParameter<Vector4>.SetValue
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EB30 Offset: 0x2B2EB30 VA: 0x2B2EB30
	|-VolumeParameter<bool>.GetHashCode
	|
	|-RVA: 0x2B2F1B8 Offset: 0x2B2F1B8 VA: 0x2B2F1B8
	|-VolumeParameter<int>.GetHashCode
	|
	|-RVA: 0x2B2F82C Offset: 0x2B2F82C VA: 0x2B2F82C
	|-VolumeParameter<Int32Enum>.GetHashCode
	|-VolumeParameter<DepthOfFieldMode>.GetHashCode
	|-VolumeParameter<FilmGrainLookup>.GetHashCode
	|-VolumeParameter<MotionBlurMode>.GetHashCode
	|-VolumeParameter<MotionBlurQuality>.GetHashCode
	|-VolumeParameter<TonemappingMode>.GetHashCode
	|
	|-RVA: 0x2B2FF0C Offset: 0x2B2FF0C VA: 0x2B2FF0C
	|-VolumeParameter<object>.GetHashCode
	|-VolumeParameter<AnimationCurve>.GetHashCode
	|-VolumeParameter<Cubemap>.GetHashCode
	|-VolumeParameter<RenderTexture>.GetHashCode
	|-VolumeParameter<TextureCurve>.GetHashCode
	|-VolumeParameter<Texture>.GetHashCode
	|
	|-RVA: 0x2B30518 Offset: 0x2B30518 VA: 0x2B30518
	|-VolumeParameter<float>.GetHashCode
	|
	|-RVA: 0x2B30C34 Offset: 0x2B30C34 VA: 0x2B30C34
	|-VolumeParameter<Color>.GetHashCode
	|
	|-RVA: 0x2B3131C Offset: 0x2B3131C VA: 0x2B3131C
	|-VolumeParameter<LayerMask>.GetHashCode
	|
	|-RVA: 0x2B31A78 Offset: 0x2B31A78 VA: 0x2B31A78
	|-VolumeParameter<Vector2>.GetHashCode
	|
	|-RVA: 0x2B32180 Offset: 0x2B32180 VA: 0x2B32180
	|-VolumeParameter<Vector3>.GetHashCode
	|
	|-RVA: 0x2B32910 Offset: 0x2B32910 VA: 0x2B32910
	|-VolumeParameter<Vector4>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EC10 Offset: 0x2B2EC10 VA: 0x2B2EC10
	|-VolumeParameter<bool>.ToString
	|
	|-RVA: 0x2B2F294 Offset: 0x2B2F294 VA: 0x2B2F294
	|-VolumeParameter<int>.ToString
	|
	|-RVA: 0x2B2F930 Offset: 0x2B2F930 VA: 0x2B2F930
	|-VolumeParameter<Int32Enum>.ToString
	|-VolumeParameter<DepthOfFieldMode>.ToString
	|-VolumeParameter<FilmGrainLookup>.ToString
	|-VolumeParameter<MotionBlurMode>.ToString
	|-VolumeParameter<MotionBlurQuality>.ToString
	|-VolumeParameter<TonemappingMode>.ToString
	|
	|-RVA: 0x2B2FFE0 Offset: 0x2B2FFE0 VA: 0x2B2FFE0
	|-VolumeParameter<object>.ToString
	|-VolumeParameter<AnimationCurve>.ToString
	|-VolumeParameter<Cubemap>.ToString
	|-VolumeParameter<RenderTexture>.ToString
	|-VolumeParameter<TextureCurve>.ToString
	|-VolumeParameter<Texture>.ToString
	|
	|-RVA: 0x2B305F0 Offset: 0x2B305F0 VA: 0x2B305F0
	|-VolumeParameter<float>.ToString
	|
	|-RVA: 0x2B30D24 Offset: 0x2B30D24 VA: 0x2B30D24
	|-VolumeParameter<Color>.ToString
	|
	|-RVA: 0x2B31444 Offset: 0x2B31444 VA: 0x2B31444
	|-VolumeParameter<LayerMask>.ToString
	|
	|-RVA: 0x2B31B58 Offset: 0x2B31B58 VA: 0x2B31B58
	|-VolumeParameter<Vector2>.ToString
	|
	|-RVA: 0x2B32274 Offset: 0x2B32274 VA: 0x2B32274
	|-VolumeParameter<Vector3>.ToString
	|
	|-RVA: 0x2B32A00 Offset: 0x2B32A00 VA: 0x2B32A00
	|-VolumeParameter<Vector4>.ToString
	*/

	// RVA: -1 Offset: -1
	public static bool op_Equality(VolumeParameter<T> lhs, T rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2ECF8 Offset: 0x2B2ECF8 VA: 0x2B2ECF8
	|-VolumeParameter<bool>.op_Equality
	|
	|-RVA: 0x2B2F378 Offset: 0x2B2F378 VA: 0x2B2F378
	|-VolumeParameter<int>.op_Equality
	|
	|-RVA: 0x2B2FA14 Offset: 0x2B2FA14 VA: 0x2B2FA14
	|-VolumeParameter<Int32Enum>.op_Equality
	|-VolumeParameter<MotionBlurMode>.op_Equality
	|
	|-RVA: 0x2B30094 Offset: 0x2B30094 VA: 0x2B30094
	|-VolumeParameter<object>.op_Equality
	|
	|-RVA: 0x2B306D4 Offset: 0x2B306D4 VA: 0x2B306D4
	|-VolumeParameter<float>.op_Equality
	|
	|-RVA: 0x2B30E14 Offset: 0x2B30E14 VA: 0x2B30E14
	|-VolumeParameter<Color>.op_Equality
	|
	|-RVA: 0x2B31528 Offset: 0x2B31528 VA: 0x2B31528
	|-VolumeParameter<LayerMask>.op_Equality
	|
	|-RVA: 0x2B31C44 Offset: 0x2B31C44 VA: 0x2B31C44
	|-VolumeParameter<Vector2>.op_Equality
	|
	|-RVA: 0x2B32364 Offset: 0x2B32364 VA: 0x2B32364
	|-VolumeParameter<Vector3>.op_Equality
	|
	|-RVA: 0x2B32AF0 Offset: 0x2B32AF0 VA: 0x2B32AF0
	|-VolumeParameter<Vector4>.op_Equality
	*/

	// RVA: -1 Offset: -1
	public static bool op_Inequality(VolumeParameter<T> lhs, T rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EDA4 Offset: 0x2B2EDA4 VA: 0x2B2EDA4
	|-VolumeParameter<bool>.op_Inequality
	|
	|-RVA: 0x2B2F418 Offset: 0x2B2F418 VA: 0x2B2F418
	|-VolumeParameter<int>.op_Inequality
	|
	|-RVA: 0x2B2FAF8 Offset: 0x2B2FAF8 VA: 0x2B2FAF8
	|-VolumeParameter<Int32Enum>.op_Inequality
	|
	|-RVA: 0x2B300FC Offset: 0x2B300FC VA: 0x2B300FC
	|-VolumeParameter<object>.op_Inequality
	|
	|-RVA: 0x2B30774 Offset: 0x2B30774 VA: 0x2B30774
	|-VolumeParameter<float>.op_Inequality
	|
	|-RVA: 0x2B30EDC Offset: 0x2B30EDC VA: 0x2B30EDC
	|-VolumeParameter<Color>.op_Inequality
	|
	|-RVA: 0x2B31638 Offset: 0x2B31638 VA: 0x2B31638
	|-VolumeParameter<LayerMask>.op_Inequality
	|
	|-RVA: 0x2B31CF4 Offset: 0x2B31CF4 VA: 0x2B31CF4
	|-VolumeParameter<Vector2>.op_Inequality
	|
	|-RVA: 0x2B3242C Offset: 0x2B3242C VA: 0x2B3242C
	|-VolumeParameter<Vector3>.op_Inequality
	|
	|-RVA: 0x2B32BB8 Offset: 0x2B32BB8 VA: 0x2B32BB8
	|-VolumeParameter<Vector4>.op_Inequality
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public bool Equals(VolumeParameter<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EE2C Offset: 0x2B2EE2C VA: 0x2B2EE2C
	|-VolumeParameter<bool>.Equals
	|
	|-RVA: 0x2B2F4A0 Offset: 0x2B2F4A0 VA: 0x2B2F4A0
	|-VolumeParameter<int>.Equals
	|
	|-RVA: 0x2B2FB80 Offset: 0x2B2FB80 VA: 0x2B2FB80
	|-VolumeParameter<Int32Enum>.Equals
	|-VolumeParameter<DepthOfFieldMode>.Equals
	|-VolumeParameter<FilmGrainLookup>.Equals
	|-VolumeParameter<MotionBlurMode>.Equals
	|-VolumeParameter<MotionBlurQuality>.Equals
	|-VolumeParameter<TonemappingMode>.Equals
	|
	|-RVA: 0x2B30184 Offset: 0x2B30184 VA: 0x2B30184
	|-VolumeParameter<object>.Equals
	|-VolumeParameter<AnimationCurve>.Equals
	|-VolumeParameter<Cubemap>.Equals
	|-VolumeParameter<RenderTexture>.Equals
	|-VolumeParameter<TextureCurve>.Equals
	|-VolumeParameter<Texture>.Equals
	|
	|-RVA: 0x2B307FC Offset: 0x2B307FC VA: 0x2B307FC
	|-VolumeParameter<float>.Equals
	|
	|-RVA: 0x2B30F84 Offset: 0x2B30F84 VA: 0x2B30F84
	|-VolumeParameter<Color>.Equals
	|
	|-RVA: 0x2B316C0 Offset: 0x2B316C0 VA: 0x2B316C0
	|-VolumeParameter<LayerMask>.Equals
	|
	|-RVA: 0x2B31D84 Offset: 0x2B31D84 VA: 0x2B31D84
	|-VolumeParameter<Vector2>.Equals
	|
	|-RVA: 0x2B324CC Offset: 0x2B324CC VA: 0x2B324CC
	|-VolumeParameter<Vector3>.Equals
	|
	|-RVA: 0x2B32C60 Offset: 0x2B32C60 VA: 0x2B32C60
	|-VolumeParameter<Vector4>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EE9C Offset: 0x2B2EE9C VA: 0x2B2EE9C
	|-VolumeParameter<bool>.Equals
	|
	|-RVA: 0x2B2F510 Offset: 0x2B2F510 VA: 0x2B2F510
	|-VolumeParameter<int>.Equals
	|
	|-RVA: 0x2B2FBF0 Offset: 0x2B2FBF0 VA: 0x2B2FBF0
	|-VolumeParameter<Int32Enum>.Equals
	|-VolumeParameter<DepthOfFieldMode>.Equals
	|-VolumeParameter<FilmGrainLookup>.Equals
	|-VolumeParameter<MotionBlurMode>.Equals
	|-VolumeParameter<MotionBlurQuality>.Equals
	|-VolumeParameter<TonemappingMode>.Equals
	|
	|-RVA: 0x2B301F4 Offset: 0x2B301F4 VA: 0x2B301F4
	|-VolumeParameter<object>.Equals
	|-VolumeParameter<AnimationCurve>.Equals
	|-VolumeParameter<Cubemap>.Equals
	|-VolumeParameter<RenderTexture>.Equals
	|-VolumeParameter<TextureCurve>.Equals
	|-VolumeParameter<Texture>.Equals
	|
	|-RVA: 0x2B3086C Offset: 0x2B3086C VA: 0x2B3086C
	|-VolumeParameter<float>.Equals
	|
	|-RVA: 0x2B30FFC Offset: 0x2B30FFC VA: 0x2B30FFC
	|-VolumeParameter<Color>.Equals
	|
	|-RVA: 0x2B31730 Offset: 0x2B31730 VA: 0x2B31730
	|-VolumeParameter<LayerMask>.Equals
	|
	|-RVA: 0x2B31DF4 Offset: 0x2B31DF4 VA: 0x2B31DF4
	|-VolumeParameter<Vector2>.Equals
	|
	|-RVA: 0x2B32544 Offset: 0x2B32544 VA: 0x2B32544
	|-VolumeParameter<Vector3>.Equals
	|
	|-RVA: 0x2B32CD8 Offset: 0x2B32CD8 VA: 0x2B32CD8
	|-VolumeParameter<Vector4>.Equals
	*/

	// RVA: -1 Offset: -1
	public static T op_Explicit(VolumeParameter<T> prop) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2EFD8 Offset: 0x2B2EFD8 VA: 0x2B2EFD8
	|-VolumeParameter<bool>.op_Explicit
	|
	|-RVA: 0x2B2F64C Offset: 0x2B2F64C VA: 0x2B2F64C
	|-VolumeParameter<int>.op_Explicit
	|
	|-RVA: 0x2B2FD2C Offset: 0x2B2FD2C VA: 0x2B2FD2C
	|-VolumeParameter<Int32Enum>.op_Explicit
	|
	|-RVA: 0x2B30330 Offset: 0x2B30330 VA: 0x2B30330
	|-VolumeParameter<object>.op_Explicit
	|
	|-RVA: 0x2B309A8 Offset: 0x2B309A8 VA: 0x2B309A8
	|-VolumeParameter<float>.op_Explicit
	|
	|-RVA: 0x2B31138 Offset: 0x2B31138 VA: 0x2B31138
	|-VolumeParameter<Color>.op_Explicit
	|
	|-RVA: 0x2B3186C Offset: 0x2B3186C VA: 0x2B3186C
	|-VolumeParameter<LayerMask>.op_Explicit
	|
	|-RVA: 0x2B31F30 Offset: 0x2B31F30 VA: 0x2B31F30
	|-VolumeParameter<Vector2>.op_Explicit
	|
	|-RVA: 0x2B32680 Offset: 0x2B32680 VA: 0x2B32680
	|-VolumeParameter<Vector3>.op_Explicit
	|
	|-RVA: 0x2B32E14 Offset: 0x2B32E14 VA: 0x2B32E14
	|-VolumeParameter<Vector4>.op_Explicit
	*/
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF486C Offset: 0xDF486C VA: 0xDF486C
[Serializable]
