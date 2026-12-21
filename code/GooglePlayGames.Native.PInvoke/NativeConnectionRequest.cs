// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562442-562480

internal class NativeConnectionRequest : BaseReferenceHolder // TypeDefIndex: 11231
{
	// Methods

	// RVA: 0x1DD949C Offset: 0x1DD949C VA: 0x1DD949C
	internal void .ctor(IntPtr pointer) { }

	// RVA: 0x1DD9510 Offset: 0x1DD9510 VA: 0x1DD9510
	internal string RemoteEndpointId() { }

	// RVA: 0x1DD95A4 Offset: 0x1DD95A4 VA: 0x1DD95A4
	internal string RemoteEndpointName() { }

	// RVA: 0x1DD9638 Offset: 0x1DD9638 VA: 0x1DD9638
	internal byte[] Payload() { }

	// RVA: 0x1DD96DC Offset: 0x1DD96DC VA: 0x1DD96DC Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DD96EC Offset: 0x1DD96EC VA: 0x1DD96EC
	internal ConnectionRequest AsRequest() { }

	// RVA: 0x1DD97EC Offset: 0x1DD97EC VA: 0x1DD97EC
	internal static NativeConnectionRequest FromPointer(IntPtr pointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE637EC Offset: 0xE637EC VA: 0xE637EC
	// RVA: 0x1DD9864 Offset: 0x1DD9864 VA: 0x1DD9864
	private UIntPtr <RemoteEndpointId>b__1_0(byte[] out_arg, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE637FC Offset: 0xE637FC VA: 0xE637FC
	// RVA: 0x1DD9894 Offset: 0x1DD9894 VA: 0x1DD9894
	private UIntPtr <RemoteEndpointName>b__2_0(byte[] out_arg, UIntPtr out_size) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6380C Offset: 0xE6380C VA: 0xE6380C
	// RVA: 0x1DD98C4 Offset: 0x1DD98C4 VA: 0x1DD98C4
	private UIntPtr <Payload>b__3_0(byte[] out_arg, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
