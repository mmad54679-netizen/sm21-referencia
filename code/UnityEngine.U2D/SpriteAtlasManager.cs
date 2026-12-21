// namespace: UnityEngine.U2D
// kind: class
// source: dump.cs lines 275694-275731

public class SpriteAtlasManager // TypeDefIndex: 4047
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDB3424 Offset: 0xDB3424 VA: 0xDB3424
	[DebuggerBrowsableAttribute] // RVA: 0xDB3424 Offset: 0xDB3424 VA: 0xDB3424
	private static Action<string, Action<SpriteAtlas>> atlasRequested; // 0x0
	[DebuggerBrowsableAttribute] // RVA: 0xDB3460 Offset: 0xDB3460 VA: 0xDB3460
	[CompilerGeneratedAttribute] // RVA: 0xDB3460 Offset: 0xDB3460 VA: 0xDB3460
	private static Action<SpriteAtlas> atlasRegistered; // 0x8

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA56C Offset: 0xDBA56C VA: 0xDBA56C
	// RVA: 0x2AFC0EC Offset: 0x2AFC0EC VA: 0x2AFC0EC
	private static bool RequestAtlas(string tag) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBA57C Offset: 0xDBA57C VA: 0xDBA57C
	// RVA: 0x2AFC1E8 Offset: 0x2AFC1E8 VA: 0x2AFC1E8
	public static void add_atlasRegistered(Action<SpriteAtlas> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBA58C Offset: 0xDBA58C VA: 0xDBA58C
	// RVA: 0x2AFC2D8 Offset: 0x2AFC2D8 VA: 0x2AFC2D8
	public static void remove_atlasRegistered(Action<SpriteAtlas> value) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA59C Offset: 0xDBA59C VA: 0xDBA59C
	// RVA: 0x2AFC3C8 Offset: 0x2AFC3C8 VA: 0x2AFC3C8
	private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas) { }

	// RVA: 0x2AFC454 Offset: 0x2AFC454 VA: 0x2AFC454
	internal static void Register(SpriteAtlas spriteAtlas) { }

	// RVA: 0x2AFC494 Offset: 0x2AFC494 VA: 0x2AFC494
	private static void .cctor() { }
}

// Namespace: UnityEngine.U2D
[NativeTypeAttribute] // RVA: 0xDB02BC Offset: 0xDB02BC VA: 0xDB02BC
[NativeHeaderAttribute] // RVA: 0xDB02BC Offset: 0xDB02BC VA: 0xDB02BC
