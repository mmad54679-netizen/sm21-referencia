// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562481-562515

internal class NativeConnectionResponse : BaseReferenceHolder // TypeDefIndex: 11232
{
	// Methods

	// RVA: 0x1DD98F4 Offset: 0x1DD98F4 VA: 0x1DD98F4
	internal void .ctor(IntPtr pointer) { }

	// RVA: 0x1DD9968 Offset: 0x1DD9968 VA: 0x1DD9968
	internal string RemoteEndpointId() { }

	// RVA: 0x1DD99FC Offset: 0x1DD99FC VA: 0x1DD99FC
	internal NearbyConnectionTypes.ConnectionResponse_ResponseCode ResponseCode() { }

	// RVA: 0x1DD9A14 Offset: 0x1DD9A14 VA: 0x1DD9A14
	internal byte[] Payload() { }

	// RVA: 0x1DD9AB8 Offset: 0x1DD9AB8 VA: 0x1DD9AB8 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DD9AC8 Offset: 0x1DD9AC8 VA: 0x1DD9AC8
	internal ConnectionResponse AsResponse(long localClientId) { }

	// RVA: 0x1DD9DC0 Offset: 0x1DD9DC0 VA: 0x1DD9DC0
	internal static NativeConnectionResponse FromPointer(IntPtr pointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6381C Offset: 0xE6381C VA: 0xE6381C
	// RVA: 0x1DD9E38 Offset: 0x1DD9E38 VA: 0x1DD9E38
	private UIntPtr <RemoteEndpointId>b__1_0(byte[] out_arg, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6382C Offset: 0xE6382C VA: 0xE6382C
	// RVA: 0x1DD9E68 Offset: 0x1DD9E68 VA: 0x1DD9E68
	private UIntPtr <Payload>b__3_0(byte[] out_arg, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
