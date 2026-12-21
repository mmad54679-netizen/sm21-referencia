// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562346-562416

internal class NativeAchievement : BaseReferenceHolder // TypeDefIndex: 11229
{
	// Fields
	private const ulong MinusOne = 18446744073709551615;

	// Methods

	// RVA: 0x1DD29A8 Offset: 0x1DD29A8 VA: 0x1DD29A8
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DD8BE0 Offset: 0x1DD8BE0 VA: 0x1DD8BE0
	internal uint CurrentSteps() { }

	// RVA: 0x1DD8BF8 Offset: 0x1DD8BF8 VA: 0x1DD8BF8
	internal string Description() { }

	// RVA: 0x1DD8C8C Offset: 0x1DD8C8C VA: 0x1DD8C8C
	internal string Id() { }

	// RVA: 0x1DD8D20 Offset: 0x1DD8D20 VA: 0x1DD8D20
	internal string Name() { }

	// RVA: 0x1DD8DB4 Offset: 0x1DD8DB4 VA: 0x1DD8DB4
	internal Types.AchievementState State() { }

	// RVA: 0x1DD8DCC Offset: 0x1DD8DCC VA: 0x1DD8DCC
	internal uint TotalSteps() { }

	// RVA: 0x1DD8DE4 Offset: 0x1DD8DE4 VA: 0x1DD8DE4
	internal Types.AchievementType Type() { }

	// RVA: 0x1DD8DFC Offset: 0x1DD8DFC VA: 0x1DD8DFC
	internal ulong LastModifiedTime() { }

	// RVA: 0x1DD8E44 Offset: 0x1DD8E44 VA: 0x1DD8E44
	internal ulong getXP() { }

	// RVA: 0x1DD8E5C Offset: 0x1DD8E5C VA: 0x1DD8E5C
	internal string getRevealedImageUrl() { }

	// RVA: 0x1DD8EF0 Offset: 0x1DD8EF0 VA: 0x1DD8EF0
	internal string getUnlockedImageUrl() { }

	// RVA: 0x1DD8F84 Offset: 0x1DD8F84 VA: 0x1DD8F84 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DD8F94 Offset: 0x1DD8F94 VA: 0x1DD8F94
	internal Achievement AsAchievement() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6378C Offset: 0xE6378C VA: 0xE6378C
	// RVA: 0x1DD915C Offset: 0x1DD915C VA: 0x1DD915C
	private UIntPtr <Description>b__3_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6379C Offset: 0xE6379C VA: 0xE6379C
	// RVA: 0x1DD918C Offset: 0x1DD918C VA: 0x1DD918C
	private UIntPtr <Id>b__4_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE637AC Offset: 0xE637AC VA: 0xE637AC
	// RVA: 0x1DD91BC Offset: 0x1DD91BC VA: 0x1DD91BC
	private UIntPtr <Name>b__5_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE637BC Offset: 0xE637BC VA: 0xE637BC
	// RVA: 0x1DD91EC Offset: 0x1DD91EC VA: 0x1DD91EC
	private UIntPtr <getRevealedImageUrl>b__11_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE637CC Offset: 0xE637CC VA: 0xE637CC
	// RVA: 0x1DD921C Offset: 0x1DD921C VA: 0x1DD921C
	private UIntPtr <getUnlockedImageUrl>b__12_0(byte[] out_string, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
