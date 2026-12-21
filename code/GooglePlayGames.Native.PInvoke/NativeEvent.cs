// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562581-562637

internal class NativeEvent : BaseReferenceHolder, IEvent // TypeDefIndex: 11235
{
	// Properties
	public string Id { get; }
	public string Name { get; }
	public string Description { get; }
	public string ImageUrl { get; }
	public ulong CurrentCount { get; }
	public EventVisibility Visibility { get; }

	// Methods

	// RVA: 0x1DD46B8 Offset: 0x1DD46B8 VA: 0x1DD46B8
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DDA6BC Offset: 0x1DDA6BC VA: 0x1DDA6BC Slot: 6
	public string get_Id() { }

	// RVA: 0x1DDA750 Offset: 0x1DDA750 VA: 0x1DDA750 Slot: 7
	public string get_Name() { }

	// RVA: 0x1DDA7E4 Offset: 0x1DDA7E4 VA: 0x1DDA7E4 Slot: 8
	public string get_Description() { }

	// RVA: 0x1DDA878 Offset: 0x1DDA878 VA: 0x1DDA878 Slot: 9
	public string get_ImageUrl() { }

	// RVA: 0x1DDA90C Offset: 0x1DDA90C VA: 0x1DDA90C Slot: 10
	public ulong get_CurrentCount() { }

	// RVA: 0x1DDA924 Offset: 0x1DDA924 VA: 0x1DDA924 Slot: 11
	public EventVisibility get_Visibility() { }

	// RVA: 0x1DDAA00 Offset: 0x1DDAA00 VA: 0x1DDAA00 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DDAA10 Offset: 0x1DDAA10 VA: 0x1DDAA10 Slot: 3
	public override string ToString() { }

	[CompilerGeneratedAttribute] // RVA: 0xE63934 Offset: 0xE63934 VA: 0xE63934
	// RVA: 0x1DDAC40 Offset: 0x1DDAC40 VA: 0x1DDAC40
	private UIntPtr <get_Id>b__2_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63944 Offset: 0xE63944 VA: 0xE63944
	// RVA: 0x1DDAC70 Offset: 0x1DDAC70 VA: 0x1DDAC70
	private UIntPtr <get_Name>b__4_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63954 Offset: 0xE63954 VA: 0xE63954
	// RVA: 0x1DDACA0 Offset: 0x1DDACA0 VA: 0x1DDACA0
	private UIntPtr <get_Description>b__6_0(byte[] out_string, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63964 Offset: 0xE63964 VA: 0xE63964
	// RVA: 0x1DDACD0 Offset: 0x1DDACD0 VA: 0x1DDACD0
	private UIntPtr <get_ImageUrl>b__8_0(byte[] out_string, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
