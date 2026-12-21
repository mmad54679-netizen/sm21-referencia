// namespace: System
// kind: class
// source: dump.cs lines 40824-40879

public sealed class Func<T1, T2, T3, TResult> : MulticastDelegate // TypeDefIndex: 150
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235CA8C Offset: 0x235CA8C VA: 0x235CA8C
	|-Func<object, object, bool, object>..ctor
	|-Func<Assembly, string, bool, Type>..ctor
	|
	|-RVA: 0x235CF64 Offset: 0x235CF64 VA: 0x235CF64
	|-Func<object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual TResult Invoke(T1 arg1, T2 arg2, T3 arg3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235CF74 Offset: 0x235CF74 VA: 0x235CF74
	|-Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader>.Invoke
	|-Func<CallSite, object, object, object>.Invoke
	|-Func<CallSite, object, string, object>.Invoke
	|-Func<object, object, object, object>.Invoke
	|
	|-RVA: 0x235CA9C Offset: 0x235CA9C VA: 0x235CA9C
	|-Func<object, object, bool, object>.Invoke
	|-Func<Assembly, string, bool, Type>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235CEB4 Offset: 0x235CEB4 VA: 0x235CEB4
	|-Func<object, object, bool, object>.BeginInvoke
	|
	|-RVA: 0x235D38C Offset: 0x235D38C VA: 0x235D38C
	|-Func<object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual TResult EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235CF58 Offset: 0x235CF58 VA: 0x235CF58
	|-Func<object, object, bool, object>.EndInvoke
	|
	|-RVA: 0x235D3BC Offset: 0x235D3BC VA: 0x235D3BC
	|-Func<object, object, object, object>.EndInvoke
	*/
}

// Namespace: System
[TypeForwardedFromAttribute] // RVA: 0xD8D6F0 Offset: 0xD8D6F0 VA: 0xD8D6F0
