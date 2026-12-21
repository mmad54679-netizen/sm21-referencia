// namespace: System
// kind: class
// source: dump.cs lines 51282-51305

internal sealed class SharedStatics // TypeDefIndex: 298
{
	// Fields
	private static readonly SharedStatics _sharedStatics; // 0x0
	private Tokenizer.StringMaker _maker; // 0x10

	// Methods

	// RVA: 0x207D0A4 Offset: 0x207D0A4 VA: 0x207D0A4
	private void .ctor() { }

	// RVA: 0x2077A74 Offset: 0x2077A74 VA: 0x2077A74
	public static Tokenizer.StringMaker GetSharedStringMaker() { }

	// RVA: 0x2077E70 Offset: 0x2077E70 VA: 0x2077E70
	public static void ReleaseSharedStringMaker(ref Tokenizer.StringMaker maker) { }

	// RVA: 0x207D0AC Offset: 0x207D0AC VA: 0x207D0AC
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E1EC Offset: 0xD8E1EC VA: 0xD8E1EC
[Serializable]
