// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562293-562345

internal class MultiplayerParticipant : BaseReferenceHolder // TypeDefIndex: 11228
{
	// Fields
	private static readonly Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus> StatusConversion; // 0x0

	// Methods

	// RVA: 0x1DD8344 Offset: 0x1DD8344 VA: 0x1DD8344
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DD86A0 Offset: 0x1DD86A0 VA: 0x1DD86A0
	internal Types.ParticipantStatus Status() { }

	// RVA: 0x1DD86B8 Offset: 0x1DD86B8 VA: 0x1DD86B8
	internal bool IsConnectedToRoom() { }

	// RVA: 0x1DD8704 Offset: 0x1DD8704 VA: 0x1DD8704
	internal string DisplayName() { }

	// RVA: 0x1DD8798 Offset: 0x1DD8798 VA: 0x1DD8798
	internal NativePlayer Player() { }

	// RVA: 0x1DD889C Offset: 0x1DD889C VA: 0x1DD889C
	internal string Id() { }

	// RVA: 0x1DD83B8 Offset: 0x1DD83B8 VA: 0x1DD83B8
	internal bool Valid() { }

	// RVA: 0x1DD8930 Offset: 0x1DD8930 VA: 0x1DD8930 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DD8544 Offset: 0x1DD8544 VA: 0x1DD8544
	internal Participant AsParticipant() { }

	// RVA: 0x1DD89DC Offset: 0x1DD89DC VA: 0x1DD89DC
	internal static MultiplayerParticipant FromPointer(IntPtr pointer) { }

	// RVA: 0x1DCEE58 Offset: 0x1DCEE58 VA: 0x1DCEE58
	internal static MultiplayerParticipant AutomatchingSentinel() { }

	// RVA: 0x1DD8A70 Offset: 0x1DD8A70 VA: 0x1DD8A70
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6376C Offset: 0xE6376C VA: 0xE6376C
	// RVA: 0x1DD8B80 Offset: 0x1DD8B80 VA: 0x1DD8B80
	private UIntPtr <DisplayName>b__4_0(byte[] out_string, UIntPtr size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6377C Offset: 0xE6377C VA: 0xE6377C
	// RVA: 0x1DD8BB0 Offset: 0x1DD8BB0 VA: 0x1DD8BB0
	private UIntPtr <Id>b__6_0(byte[] out_string, UIntPtr size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
