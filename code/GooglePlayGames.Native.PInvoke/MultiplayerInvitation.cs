// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562247-562292

internal class MultiplayerInvitation : BaseReferenceHolder // TypeDefIndex: 11227
{
	// Methods

	// RVA: 0x1DD8230 Offset: 0x1DD8230 VA: 0x1DD8230
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DD82A4 Offset: 0x1DD82A4 VA: 0x1DD82A4
	internal MultiplayerParticipant Inviter() { }

	// RVA: 0x1DD83D0 Offset: 0x1DD83D0 VA: 0x1DD83D0
	internal uint Variant() { }

	// RVA: 0x1DD83E8 Offset: 0x1DD83E8 VA: 0x1DD83E8
	internal ulong CreationTime() { }

	// RVA: 0x1DD8400 Offset: 0x1DD8400 VA: 0x1DD8400
	internal Types.MultiplayerInvitationType Type() { }

	// RVA: 0x1DCE44C Offset: 0x1DCE44C VA: 0x1DCE44C
	internal string Id() { }

	// RVA: 0x1DD8418 Offset: 0x1DD8418 VA: 0x1DD8418 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DD8428 Offset: 0x1DD8428 VA: 0x1DD8428
	internal uint AutomatchingSlots() { }

	// RVA: 0x1DD8440 Offset: 0x1DD8440 VA: 0x1DD8440
	internal uint ParticipantCount() { }

	// RVA: 0x1DD8474 Offset: 0x1DD8474 VA: 0x1DD8474
	private static Invitation.InvType ToInvType(Types.MultiplayerInvitationType invitationType) { }

	// RVA: 0x1DD039C Offset: 0x1DD039C VA: 0x1DD039C
	internal Invitation AsInvitation() { }

	// RVA: 0x1DD61C8 Offset: 0x1DD61C8 VA: 0x1DD61C8
	internal static MultiplayerInvitation FromPointer(IntPtr selfPointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6375C Offset: 0xE6375C VA: 0xE6375C
	// RVA: 0x1DD8670 Offset: 0x1DD8670 VA: 0x1DD8670
	private UIntPtr <Id>b__5_0(byte[] out_string, UIntPtr size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
