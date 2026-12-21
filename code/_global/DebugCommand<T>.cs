// namespace: (global)
// kind: class
// source: dump.cs lines 467097-467128

public class DebugCommand<T> : DebugCommandBase // TypeDefIndex: 9031
{
	// Fields
	private Action<T> command; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(string id, string description, string format, Action<T> command) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2044B54 Offset: 0x2044B54 VA: 0x2044B54
	|-DebugCommand<int>..ctor
	|
	|-RVA: 0x2044BB0 Offset: 0x2044BB0 VA: 0x2044BB0
	|-DebugCommand<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2044B88 Offset: 0x2044B88 VA: 0x2044B88
	|-DebugCommand<int>.Invoke
	|
	|-RVA: 0x2044BE4 Offset: 0x2044BE4 VA: 0x2044BE4
	|-DebugCommand<object>.Invoke
	|-DebugCommand<string>.Invoke
	*/
}

// Namespace: 
