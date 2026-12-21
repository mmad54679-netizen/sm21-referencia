// namespace: (global)
// kind: class
// source: dump.cs lines 67295-67346

private sealed class Stream.<>c // TypeDefIndex: 641
{
	// Fields
	public static readonly Stream.<>c <>9; // 0x0
	public static Func<SemaphoreSlim> <>9__4_0; // 0x8
	public static Action<object> <>9__36_0; // 0x10
	public static Func<object, int> <>9__39_0; // 0x18
	public static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__43_0; // 0x20
	public static Func<Stream, IAsyncResult, int> <>9__43_1; // 0x28
	public static Func<object, int> <>9__46_0; // 0x30
	public static Action<Task, object> <>9__47_0; // 0x38
	public static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__53_0; // 0x40
	public static Func<Stream, IAsyncResult, VoidTaskResult> <>9__53_1; // 0x48

	// Methods

	// RVA: 0x1F9AA34 Offset: 0x1F9AA34 VA: 0x1F9AA34
	private static void .cctor() { }

	// RVA: 0x1F9AA98 Offset: 0x1F9AA98 VA: 0x1F9AA98
	public void .ctor() { }

	// RVA: 0x1F9AAA0 Offset: 0x1F9AAA0 VA: 0x1F9AAA0
	internal SemaphoreSlim <EnsureAsyncActiveSemaphoreInitialized>b__4_0() { }

	// RVA: 0x1F9AB04 Offset: 0x1F9AB04 VA: 0x1F9AB04
	internal void <FlushAsync>b__36_0(object state) { }

	// RVA: 0x1F9ABBC Offset: 0x1F9ABBC VA: 0x1F9ABBC
	internal int <BeginReadInternal>b__39_0(object <p0>) { }

	// RVA: 0x1F9ACB0 Offset: 0x1F9ACB0 VA: 0x1F9ACB0
	internal IAsyncResult <BeginEndReadAsync>b__43_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) { }

	// RVA: 0x1F9ACE4 Offset: 0x1F9ACE4 VA: 0x1F9ACE4
	internal int <BeginEndReadAsync>b__43_1(Stream stream, IAsyncResult asyncResult) { }

	// RVA: 0x1F9AD10 Offset: 0x1F9AD10 VA: 0x1F9AD10
	internal int <BeginWriteInternal>b__46_0(object <p0>) { }

	// RVA: 0x1F9AE00 Offset: 0x1F9AE00 VA: 0x1F9AE00
	internal void <RunReadWriteTaskWhenReady>b__47_0(Task t, object state) { }

	// RVA: 0x1F9AE90 Offset: 0x1F9AE90 VA: 0x1F9AE90
	internal IAsyncResult <BeginEndWriteAsync>b__53_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) { }

	// RVA: 0x1F9AEC4 Offset: 0x1F9AEC4 VA: 0x1F9AEC4
	internal VoidTaskResult <BeginEndWriteAsync>b__53_1(Stream stream, IAsyncResult asyncResult) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD8FE90 Offset: 0xD8FE90 VA: 0xD8FE90
