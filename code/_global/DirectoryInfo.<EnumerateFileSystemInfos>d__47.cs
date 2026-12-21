// namespace: (global)
// kind: class
// source: dump.cs lines 68254-68316

private sealed class DirectoryInfo.<EnumerateFileSystemInfos>d__47 : IEnumerable<FileSystemInfo>, IEnumerable, IEnumerator<FileSystemInfo>, IDisposable, IEnumerator // TypeDefIndex: 659
{
	// Fields
	private int <>1__state; // 0x10
	private FileSystemInfo <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	private string basePath; // 0x28
	public string <>3__basePath; // 0x30
	private string searchPattern; // 0x38
	public string <>3__searchPattern; // 0x40
	private string <fullPath>5__1; // 0x48
	private FileAttributes <attrs>5__2; // 0x50
	private SearchOption searchOption; // 0x54
	public SearchOption <>3__searchOption; // 0x58
	private SafeFindHandle <findHandle>5__3; // 0x60
	private IEnumerator<FileSystemInfo> <>7__wrap1; // 0x68

	// Properties
	private FileSystemInfo System.Collections.Generic.IEnumerator<System.IO.FileSystemInfo>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xD99AA0 Offset: 0xD99AA0 VA: 0xD99AA0
	// RVA: 0x1E222C4 Offset: 0x1E222C4 VA: 0x1E222C4
	public void .ctor(int <>1__state) { }

	[DebuggerHiddenAttribute] // RVA: 0xD99AB0 Offset: 0xD99AB0 VA: 0xD99AB0
	// RVA: 0x1E222FC Offset: 0x1E222FC VA: 0x1E222FC Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1E22478 Offset: 0x1E22478 VA: 0x1E22478 Slot: 8
	private bool MoveNext() { }

	// RVA: 0x1E22458 Offset: 0x1E22458 VA: 0x1E22458
	private void <>m__Finally1() { }

	// RVA: 0x1E22398 Offset: 0x1E22398 VA: 0x1E22398
	private void <>m__Finally2() { }

	[DebuggerHiddenAttribute] // RVA: 0xD99AC0 Offset: 0xD99AC0 VA: 0xD99AC0
	// RVA: 0x1E22A18 Offset: 0x1E22A18 VA: 0x1E22A18 Slot: 6
	private FileSystemInfo System.Collections.Generic.IEnumerator<System.IO.FileSystemInfo>.get_Current() { }

	[DebuggerHiddenAttribute] // RVA: 0xD99AD0 Offset: 0xD99AD0 VA: 0xD99AD0
	// RVA: 0x1E22A20 Offset: 0x1E22A20 VA: 0x1E22A20 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHiddenAttribute] // RVA: 0xD99AE0 Offset: 0xD99AE0 VA: 0xD99AE0
	// RVA: 0x1E22A80 Offset: 0x1E22A80 VA: 0x1E22A80 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHiddenAttribute] // RVA: 0xD99AF0 Offset: 0xD99AF0 VA: 0xD99AF0
	// RVA: 0x1E22A88 Offset: 0x1E22A88 VA: 0x1E22A88 Slot: 4
	private IEnumerator<FileSystemInfo> System.Collections.Generic.IEnumerable<System.IO.FileSystemInfo>.GetEnumerator() { }

	[DebuggerHiddenAttribute] // RVA: 0xD99B00 Offset: 0xD99B00 VA: 0xD99B00
	// RVA: 0x1E22B44 Offset: 0x1E22B44 VA: 0x1E22B44 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FF5C Offset: 0xD8FF5C VA: 0xD8FF5C
