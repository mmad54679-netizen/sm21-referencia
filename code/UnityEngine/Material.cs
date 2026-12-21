// namespace: UnityEngine
// kind: class
// source: dump.cs lines 267029-267283

public class Material : Object // TypeDefIndex: 3871
{
	// Properties
	public Shader shader { get; set; }
	public Color color { get; set; }
	public Texture mainTexture { get; set; }
	public Vector2 mainTextureOffset { set; }
	public Vector2 mainTextureScale { set; }
	public int renderQueue { set; }
	[NativePropertyAttribute] // RVA: 0xDBE3A0 Offset: 0xDBE3A0 VA: 0xDBE3A0
	public bool enableInstancing { get; }
	public int passCount { get; }
	public string[] shaderKeywords { get; set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB62E4 Offset: 0xDB62E4 VA: 0xDB62E4
	// RVA: 0x24D054C Offset: 0x24D054C VA: 0x24D054C
	private static void CreateWithShader(Material self, Shader shader) { }

	[FreeFunctionAttribute] // RVA: 0xDB631C Offset: 0xDB631C VA: 0xDB631C
	// RVA: 0x24D059C Offset: 0x24D059C VA: 0x24D059C
	private static void CreateWithMaterial(Material self, Material source) { }

	[FreeFunctionAttribute] // RVA: 0xDB6354 Offset: 0xDB6354 VA: 0xDB6354
	// RVA: 0x24D05EC Offset: 0x24D05EC VA: 0x24D05EC
	private static void CreateWithString(Material self) { }

	// RVA: 0x24D062C Offset: 0x24D062C VA: 0x24D062C
	public void .ctor(Shader shader) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB638C Offset: 0xDB638C VA: 0xDB638C
	// RVA: 0x24D06D4 Offset: 0x24D06D4 VA: 0x24D06D4
	public void .ctor(Material source) { }

	[EditorBrowsableAttribute] // RVA: 0xDB639C Offset: 0xDB639C VA: 0xDB639C
	[ObsoleteAttribute] // RVA: 0xDB639C Offset: 0xDB639C VA: 0xDB639C
	// RVA: 0x24D0774 Offset: 0x24D0774 VA: 0x24D0774
	public void .ctor(string contents) { }

	// RVA: 0x24D0804 Offset: 0x24D0804 VA: 0x24D0804
	public Shader get_shader() { }

	// RVA: 0x24D0844 Offset: 0x24D0844 VA: 0x24D0844
	public void set_shader(Shader value) { }

	// RVA: 0x24D0894 Offset: 0x24D0894 VA: 0x24D0894
	public Color get_color() { }

	// RVA: 0x24D09A8 Offset: 0x24D09A8 VA: 0x24D09A8
	public void set_color(Color value) { }

	// RVA: 0x24D0AC8 Offset: 0x24D0AC8 VA: 0x24D0AC8
	public Texture get_mainTexture() { }

	// RVA: 0x24D0C38 Offset: 0x24D0C38 VA: 0x24D0C38
	public void set_mainTexture(Texture value) { }

	// RVA: 0x24D0DC4 Offset: 0x24D0DC4 VA: 0x24D0DC4
	public void set_mainTextureOffset(Vector2 value) { }

	// RVA: 0x24D0EB4 Offset: 0x24D0EB4 VA: 0x24D0EB4
	public void set_mainTextureScale(Vector2 value) { }

	[NativeNameAttribute] // RVA: 0xDB63F0 Offset: 0xDB63F0 VA: 0xDB63F0
	// RVA: 0x24D0924 Offset: 0x24D0924 VA: 0x24D0924
	private int GetFirstPropertyNameIdByAttribute(ShaderPropertyFlags attributeFlag) { }

	[NativeNameAttribute] // RVA: 0xDB6428 Offset: 0xDB6428 VA: 0xDB6428
	// RVA: 0x24D0FA4 Offset: 0x24D0FA4 VA: 0x24D0FA4
	public bool HasProperty(int nameID) { }

	// RVA: 0x24D0FF4 Offset: 0x24D0FF4 VA: 0x24D0FF4
	public bool HasProperty(string name) { }

	[NativeNameAttribute] // RVA: 0xDB6460 Offset: 0xDB6460 VA: 0xDB6460
	// RVA: 0x24D1050 Offset: 0x24D1050 VA: 0x24D1050
	public void set_renderQueue(int value) { }

	// RVA: 0x24D10A0 Offset: 0x24D10A0 VA: 0x24D10A0
	public void EnableKeyword(string keyword) { }

	// RVA: 0x24D10F0 Offset: 0x24D10F0 VA: 0x24D10F0
	public void DisableKeyword(string keyword) { }

	// RVA: 0x24D1140 Offset: 0x24D1140 VA: 0x24D1140
	public bool get_enableInstancing() { }

	// RVA: 0x24D1180 Offset: 0x24D1180 VA: 0x24D1180
	public int get_passCount() { }

	[FreeFunctionAttribute] // RVA: 0xDB6498 Offset: 0xDB6498 VA: 0xDB6498
	// RVA: 0x24D11C0 Offset: 0x24D11C0 VA: 0x24D11C0
	public bool SetPass(int pass) { }

	[FreeFunctionAttribute] // RVA: 0xDB64DC Offset: 0xDB64DC VA: 0xDB64DC
	// RVA: 0x24D1210 Offset: 0x24D1210 VA: 0x24D1210
	public void CopyPropertiesFromMaterial(Material mat) { }

	[FreeFunctionAttribute] // RVA: 0xDB6520 Offset: 0xDB6520 VA: 0xDB6520
	// RVA: 0x24D1260 Offset: 0x24D1260 VA: 0x24D1260
	private string[] GetShaderKeywords() { }

	[FreeFunctionAttribute] // RVA: 0xDB6564 Offset: 0xDB6564 VA: 0xDB6564
	// RVA: 0x24D12A0 Offset: 0x24D12A0 VA: 0x24D12A0
	private void SetShaderKeywords(string[] names) { }

	// RVA: 0x24D12F0 Offset: 0x24D12F0 VA: 0x24D12F0
	public string[] get_shaderKeywords() { }

	// RVA: 0x24D1330 Offset: 0x24D1330 VA: 0x24D1330
	public void set_shaderKeywords(string[] value) { }

	[NativeNameAttribute] // RVA: 0xDB65A8 Offset: 0xDB65A8 VA: 0xDB65A8
	// RVA: 0x24D1380 Offset: 0x24D1380 VA: 0x24D1380
	private void SetFloatImpl(int name, float value) { }

	[NativeNameAttribute] // RVA: 0xDB65E0 Offset: 0xDB65E0 VA: 0xDB65E0
	// RVA: 0x24D13E0 Offset: 0x24D13E0 VA: 0x24D13E0
	private void SetColorImpl(int name, Color value) { }

	[NativeNameAttribute] // RVA: 0xDB6618 Offset: 0xDB6618 VA: 0xDB6618
	// RVA: 0x24D14A0 Offset: 0x24D14A0 VA: 0x24D14A0
	private void SetMatrixImpl(int name, Matrix4x4 value) { }

	[NativeNameAttribute] // RVA: 0xDB6650 Offset: 0xDB6650 VA: 0xDB6650
	// RVA: 0x24D1550 Offset: 0x24D1550 VA: 0x24D1550
	private void SetTextureImpl(int name, Texture value) { }

	[NativeNameAttribute] // RVA: 0xDB6688 Offset: 0xDB6688 VA: 0xDB6688
	// RVA: 0x24D15A8 Offset: 0x24D15A8 VA: 0x24D15A8
	private float GetFloatImpl(int name) { }

	[NativeNameAttribute] // RVA: 0xDB66C0 Offset: 0xDB66C0 VA: 0xDB66C0
	// RVA: 0x24D15F8 Offset: 0x24D15F8 VA: 0x24D15F8
	private Color GetColorImpl(int name) { }

	[NativeNameAttribute] // RVA: 0xDB66F8 Offset: 0xDB66F8 VA: 0xDB66F8
	// RVA: 0x24D16BC Offset: 0x24D16BC VA: 0x24D16BC
	private Texture GetTextureImpl(int name) { }

	[NativeNameAttribute] // RVA: 0xDB6730 Offset: 0xDB6730 VA: 0xDB6730
	// RVA: 0x24D170C Offset: 0x24D170C VA: 0x24D170C
	private Vector4 GetTextureScaleAndOffsetImpl(int name) { }

	[NativeNameAttribute] // RVA: 0xDB6768 Offset: 0xDB6768 VA: 0xDB6768
	// RVA: 0x24D17D0 Offset: 0x24D17D0 VA: 0x24D17D0
	private void SetTextureOffsetImpl(int name, Vector2 offset) { }

	[NativeNameAttribute] // RVA: 0xDB67A0 Offset: 0xDB67A0 VA: 0xDB67A0
	// RVA: 0x24D1884 Offset: 0x24D1884 VA: 0x24D1884
	private void SetTextureScaleImpl(int name, Vector2 scale) { }

	// RVA: 0x24D1938 Offset: 0x24D1938 VA: 0x24D1938
	public void SetFloat(string name, float value) { }

	// RVA: 0x24D19A4 Offset: 0x24D19A4 VA: 0x24D19A4
	public void SetFloat(int nameID, float value) { }

	// RVA: 0x24D1A04 Offset: 0x24D1A04 VA: 0x24D1A04
	public void SetInt(string name, int value) { }

	// RVA: 0x24D1A74 Offset: 0x24D1A74 VA: 0x24D1A74
	public void SetInt(int nameID, int value) { }

	// RVA: 0x24D0A68 Offset: 0x24D0A68 VA: 0x24D0A68
	public void SetColor(string name, Color value) { }

	// RVA: 0x24D0A64 Offset: 0x24D0A64 VA: 0x24D0A64
	public void SetColor(int nameID, Color value) { }

	// RVA: 0x24D1AD4 Offset: 0x24D1AD4 VA: 0x24D1AD4
	public void SetVector(string name, Vector4 value) { }

	// RVA: 0x24D1B40 Offset: 0x24D1B40 VA: 0x24D1B40
	public void SetVector(int nameID, Vector4 value) { }

	// RVA: 0x24D1B70 Offset: 0x24D1B70 VA: 0x24D1B70
	public void SetMatrix(string name, Matrix4x4 value) { }

	// RVA: 0x24D1BF0 Offset: 0x24D1BF0 VA: 0x24D1BF0
	public void SetMatrix(int nameID, Matrix4x4 value) { }

	// RVA: 0x24D0D60 Offset: 0x24D0D60 VA: 0x24D0D60
	public void SetTexture(string name, Texture value) { }

	// RVA: 0x24D0D08 Offset: 0x24D0D08 VA: 0x24D0D08
	public void SetTexture(int nameID, Texture value) { }

	// RVA: 0x24D1C60 Offset: 0x24D1C60 VA: 0x24D1C60
	public float GetFloat(string name) { }

	// RVA: 0x24D1CBC Offset: 0x24D1CBC VA: 0x24D1CBC
	public float GetFloat(int nameID) { }

	// RVA: 0x24D0978 Offset: 0x24D0978 VA: 0x24D0978
	public Color GetColor(string name) { }

	// RVA: 0x24D0974 Offset: 0x24D0974 VA: 0x24D0974
	public Color GetColor(int nameID) { }

	// RVA: 0x24D1D0C Offset: 0x24D1D0C VA: 0x24D1D0C
	public Vector4 GetVector(int nameID) { }

	// RVA: 0x24D0BDC Offset: 0x24D0BDC VA: 0x24D0BDC
	public Texture GetTexture(string name) { }

	// RVA: 0x24D0B8C Offset: 0x24D0B8C VA: 0x24D0B8C
	public Texture GetTexture(int nameID) { }

	// RVA: 0x24D0E6C Offset: 0x24D0E6C VA: 0x24D0E6C
	public void SetTextureOffset(string name, Vector2 value) { }

	// RVA: 0x24D0E68 Offset: 0x24D0E68 VA: 0x24D0E68
	public void SetTextureOffset(int nameID, Vector2 value) { }

	// RVA: 0x24D0F5C Offset: 0x24D0F5C VA: 0x24D0F5C
	public void SetTextureScale(string name, Vector2 value) { }

	// RVA: 0x24D0F58 Offset: 0x24D0F58 VA: 0x24D0F58
	public void SetTextureScale(int nameID, Vector2 value) { }

	// RVA: 0x24D1D24 Offset: 0x24D1D24 VA: 0x24D1D24
	public Vector2 GetTextureOffset(string name) { }

	// RVA: 0x24D1D54 Offset: 0x24D1D54 VA: 0x24D1D54
	public Vector2 GetTextureOffset(int nameID) { }

	// RVA: 0x24D1D8C Offset: 0x24D1D8C VA: 0x24D1D8C
	public Vector2 GetTextureScale(string name) { }

	// RVA: 0x24D1DBC Offset: 0x24D1DBC VA: 0x24D1DBC
	public Vector2 GetTextureScale(int nameID) { }

	// RVA: 0x24D1448 Offset: 0x24D1448 VA: 0x24D1448
	private void SetColorImpl_Injected(int name, ref Color value) { }

	// RVA: 0x24D14F8 Offset: 0x24D14F8 VA: 0x24D14F8
	private void SetMatrixImpl_Injected(int name, ref Matrix4x4 value) { }

	// RVA: 0x24D1664 Offset: 0x24D1664 VA: 0x24D1664
	private void GetColorImpl_Injected(int name, out Color ret) { }

	// RVA: 0x24D1778 Offset: 0x24D1778 VA: 0x24D1778
	private void GetTextureScaleAndOffsetImpl_Injected(int name, out Vector4 ret) { }

	// RVA: 0x24D182C Offset: 0x24D182C VA: 0x24D182C
	private void SetTextureOffsetImpl_Injected(int name, ref Vector2 offset) { }

	// RVA: 0x24D18E0 Offset: 0x24D18E0 VA: 0x24D18E0
	private void SetTextureScaleImpl_Injected(int name, ref Vector2 scale) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE15C Offset: 0xDAE15C VA: 0xDAE15C
