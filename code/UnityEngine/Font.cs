// namespace: UnityEngine
// kind: class
// source: dump.cs lines 285090-285141

public sealed class Font : Object // TypeDefIndex: 4417
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDC3DF0 Offset: 0xDC3DF0 VA: 0xDC3DF0
	[CompilerGeneratedAttribute] // RVA: 0xDC3DF0 Offset: 0xDC3DF0 VA: 0xDC3DF0
	private static Action<Font> textureRebuilt; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDC3E2C Offset: 0xDC3E2C VA: 0xDC3E2C
	[DebuggerBrowsableAttribute] // RVA: 0xDC3E2C Offset: 0xDC3E2C VA: 0xDC3E2C
	private Font.FontTextureRebuildCallback m_FontTextureRebuildCallback; // 0x18

	// Properties
	public Material material { get; }
	public bool dynamic { get; }
	public int fontSize { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDC3F00 Offset: 0xDC3F00 VA: 0xDC3F00
	// RVA: 0x2BBFADC Offset: 0x2BBFADC VA: 0x2BBFADC
	public static void add_textureRebuilt(Action<Font> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDC3F10 Offset: 0xDC3F10 VA: 0xDC3F10
	// RVA: 0x2BBFB90 Offset: 0x2BBFB90 VA: 0x2BBFB90
	public static void remove_textureRebuilt(Action<Font> value) { }

	// RVA: 0x2BBFC44 Offset: 0x2BBFC44 VA: 0x2BBFC44
	public Material get_material() { }

	// RVA: 0x2BBFC84 Offset: 0x2BBFC84 VA: 0x2BBFC84
	public bool get_dynamic() { }

	// RVA: 0x2BBFCC4 Offset: 0x2BBFCC4 VA: 0x2BBFCC4
	public int get_fontSize() { }

	// RVA: 0x2BBFD04 Offset: 0x2BBFD04 VA: 0x2BBFD04
	public void .ctor() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC3F20 Offset: 0xDC3F20 VA: 0xDC3F20
	// RVA: 0x2BBFDE8 Offset: 0x2BBFDE8 VA: 0x2BBFDE8
	internal static void InvokeTextureRebuilt_Internal(Font font) { }

	// RVA: 0x2BC007C Offset: 0x2BC007C VA: 0x2BC007C
	public bool HasCharacter(char c) { }

	// RVA: 0x2BC00CC Offset: 0x2BC00CC VA: 0x2BC00CC
	private bool HasCharacter(int c) { }

	// RVA: 0x2BBFD98 Offset: 0x2BBFD98 VA: 0x2BBFD98
	private static void Internal_CreateFont(Font self, string name) { }
}

// Namespace: 
