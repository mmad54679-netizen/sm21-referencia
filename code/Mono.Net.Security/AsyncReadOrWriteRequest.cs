// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 209489-209522

internal abstract class AsyncReadOrWriteRequest : AsyncProtocolRequest // TypeDefIndex: 2531
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA421C Offset: 0xDA421C VA: 0xDA421C
	private readonly BufferOffsetSize <UserBuffer>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDA422C Offset: 0xDA422C VA: 0xDA422C
	private int <CurrentSize>k__BackingField; // 0x40

	// Properties
	protected BufferOffsetSize UserBuffer { get; }
	protected int CurrentSize { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDA4790 Offset: 0xDA4790 VA: 0xDA4790
	// RVA: 0x1CF68D0 Offset: 0x1CF68D0 VA: 0x1CF68D0
	protected BufferOffsetSize get_UserBuffer() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA47A0 Offset: 0xDA47A0 VA: 0xDA47A0
	// RVA: 0x1CF68D8 Offset: 0x1CF68D8 VA: 0x1CF68D8
	protected int get_CurrentSize() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA47B0 Offset: 0xDA47B0 VA: 0xDA47B0
	// RVA: 0x1CF68E0 Offset: 0x1CF68E0 VA: 0x1CF68E0
	protected void set_CurrentSize(int value) { }

	// RVA: 0x1CF68E8 Offset: 0x1CF68E8 VA: 0x1CF68E8
	public void .ctor(MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size) { }

	// RVA: 0x1CF6AA0 Offset: 0x1CF6AA0 VA: 0x1CF6AA0 Slot: 3
	public override string ToString() { }
}

// Namespace: Mono.Net.Security
