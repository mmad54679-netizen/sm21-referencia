// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 314837-314917

public class TextureCurve : IDisposable // TypeDefIndex: 5157
{
	// Fields
	private const int k_Precision = 128;
	private const float k_Step = 0.0078125;
	[CompilerGeneratedAttribute] // RVA: 0xDF5498 Offset: 0xDF5498 VA: 0xDF5498
	[SerializeField] // RVA: 0xDF5498 Offset: 0xDF5498 VA: 0xDF5498
	private int <length>k__BackingField; // 0x10
	[SerializeField] // RVA: 0xDF54D0 Offset: 0xDF54D0 VA: 0xDF54D0
	private bool m_Loop; // 0x14
	[SerializeField] // RVA: 0xDF54E0 Offset: 0xDF54E0 VA: 0xDF54E0
	private float m_ZeroValue; // 0x18
	[SerializeField] // RVA: 0xDF54F0 Offset: 0xDF54F0 VA: 0xDF54F0
	private float m_Range; // 0x1C
	[SerializeField] // RVA: 0xDF5500 Offset: 0xDF5500 VA: 0xDF5500
	private AnimationCurve m_Curve; // 0x20
	private AnimationCurve m_LoopingCurve; // 0x28
	private Texture2D m_Texture; // 0x30
	private bool m_IsCurveDirty; // 0x38
	private bool m_IsTextureDirty; // 0x39

	// Properties
	public int length { get; set; }
	public Keyframe Item { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5D80 Offset: 0xDF5D80 VA: 0xDF5D80
	// RVA: 0x1DBD8BC Offset: 0x1DBD8BC VA: 0x1DBD8BC
	public int get_length() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D90 Offset: 0xDF5D90 VA: 0xDF5D90
	// RVA: 0x1DBD8C4 Offset: 0x1DBD8C4 VA: 0x1DBD8C4
	private void set_length(int value) { }

	// RVA: 0x1DBD8CC Offset: 0x1DBD8CC VA: 0x1DBD8CC
	public Keyframe get_Item(int index) { }

	// RVA: 0x1DBD8E8 Offset: 0x1DBD8E8 VA: 0x1DBD8E8
	public void .ctor(AnimationCurve baseCurve, float zeroValue, bool loop, in Vector2 bounds) { }

	// RVA: 0x1DBD948 Offset: 0x1DBD948 VA: 0x1DBD948
	public void .ctor(Keyframe[] keys, float zeroValue, bool loop, in Vector2 bounds) { }

	// RVA: 0x1DBDA24 Offset: 0x1DBDA24 VA: 0x1DBDA24 Slot: 1
	protected override void Finalize() { }

	[ObsoleteAttribute] // RVA: 0xDF5DA0 Offset: 0xDF5DA0 VA: 0xDF5DA0
	// RVA: 0x1DBDA2C Offset: 0x1DBDA2C VA: 0x1DBDA2C Slot: 4
	public void Dispose() { }

	// RVA: 0x1DBDA30 Offset: 0x1DBDA30 VA: 0x1DBDA30
	public void Release() { }

	// RVA: 0x1DBDAA4 Offset: 0x1DBDAA4 VA: 0x1DBDAA4
	public void SetDirty() { }

	// RVA: 0x1DBDAB0 Offset: 0x1DBDAB0 VA: 0x1DBDAB0
	private static TextureFormat GetTextureFormat() { }

	// RVA: 0x1DBDAFC Offset: 0x1DBDAFC VA: 0x1DBDAFC
	public Texture2D GetTexture() { }

	// RVA: 0x1DBDCE8 Offset: 0x1DBDCE8 VA: 0x1DBDCE8
	public float Evaluate(float time) { }

	// RVA: 0x1DBDF18 Offset: 0x1DBDF18 VA: 0x1DBDF18
	public int AddKey(float time, float value) { }

	// RVA: 0x1DBDF5C Offset: 0x1DBDF5C VA: 0x1DBDF5C
	public int MoveKey(int index, in Keyframe key) { }

	// RVA: 0x1DBDFC0 Offset: 0x1DBDFC0 VA: 0x1DBDFC0
	public void RemoveKey(int index) { }

	// RVA: 0x1DBDFF8 Offset: 0x1DBDFF8 VA: 0x1DBDFF8
	public void SmoothTangents(int index, float weight) { }
}

// Namespace: UnityEngine.Rendering
[Serializable]
