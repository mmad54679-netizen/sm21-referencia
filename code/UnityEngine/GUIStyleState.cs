// namespace: UnityEngine
// kind: class
// source: dump.cs lines 288408-288456

public sealed class GUIStyleState // TypeDefIndex: 4500
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	private readonly GUIStyle m_SourceStyle; // 0x18

	// Properties
	[NativePropertyAttribute] // RVA: 0xDCC964 Offset: 0xDCC964 VA: 0xDCC964
	public Texture2D background { set; }
	[NativePropertyAttribute] // RVA: 0xDCC9A4 Offset: 0xDCC9A4 VA: 0xDCC9A4
	public Color textColor { set; }

	// Methods

	// RVA: 0x26839C0 Offset: 0x26839C0 VA: 0x26839C0
	public void set_background(Texture2D value) { }

	// RVA: 0x2681474 Offset: 0x2681474 VA: 0x2681474
	public void set_textColor(Color value) { }

	[FreeFunctionAttribute] // RVA: 0xDCBA54 Offset: 0xDCBA54 VA: 0xDCBA54
	// RVA: 0x2683A60 Offset: 0x2683A60 VA: 0x2683A60
	private static IntPtr Init() { }

	[FreeFunctionAttribute] // RVA: 0xDCBA98 Offset: 0xDCBA98 VA: 0xDCBA98
	// RVA: 0x2683A94 Offset: 0x2683A94 VA: 0x2683A94
	private void Cleanup() { }

	// RVA: 0x2683AD4 Offset: 0x2683AD4 VA: 0x2683AD4
	public void .ctor() { }

	// RVA: 0x2683B20 Offset: 0x2683B20 VA: 0x2683B20
	private void .ctor(GUIStyle sourceStyle, IntPtr source) { }

	// RVA: 0x2682DBC Offset: 0x2682DBC VA: 0x2682DBC
	internal static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, IntPtr source) { }

	// RVA: 0x2683B58 Offset: 0x2683B58 VA: 0x2683B58 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2683A10 Offset: 0x2683A10 VA: 0x2683A10
	private void set_textColor_Injected(ref Color value) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDCA690 Offset: 0xDCA690 VA: 0xDCA690
[RequiredByNativeCodeAttribute] // RVA: 0xDCA690 Offset: 0xDCA690 VA: 0xDCA690
[NativeHeaderAttribute] // RVA: 0xDCA690 Offset: 0xDCA690 VA: 0xDCA690
[Serializable]
