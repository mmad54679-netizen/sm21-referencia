// namespace: System
// kind: class
// source: dump.cs lines 40880-40969

public sealed class Func<T1, T2, T3, T4, TResult> : MulticastDelegate // TypeDefIndex: 151
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235D3C8 Offset: 0x235D3C8 VA: 0x235D3C8
	|-Func<Stream, Stream.ReadWriteParameters, AsyncCallback, object, IAsyncResult>..ctor
	|-Func<object, Stream.ReadWriteParameters, object, object, object>..ctor
	|
	|-RVA: 0x235D934 Offset: 0x235D934 VA: 0x235D934
	|-Func<object, object, bool, object, object>..ctor
	|
	|-RVA: 0x235DE40 Offset: 0x235DE40 VA: 0x235DE40
	|-Func<object, object, int, object, object>..ctor
	|
	|-RVA: 0x235E348 Offset: 0x235E348 VA: 0x235E348
	|-Func<object, object, object, Int32Enum, object>..ctor
	|
	|-RVA: 0x235E854 Offset: 0x235E854 VA: 0x235E854
	|-Func<object, object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235D944 Offset: 0x235D944 VA: 0x235D944
	|-Func<Expression, string, bool, ReadOnlyCollection<ParameterExpression>, LambdaExpression>.Invoke
	|-Func<object, object, bool, object, object>.Invoke
	|
	|-RVA: 0x235DE50 Offset: 0x235DE50 VA: 0x235DE50
	|-Func<CallSite, object, int, MessageTemplate, object>.Invoke
	|-Func<object, object, int, object, object>.Invoke
	|
	|-RVA: 0x235E358 Offset: 0x235E358 VA: 0x235E358
	|-Func<CallSite, Type, object, Formatting, object>.Invoke
	|-Func<object, object, object, Int32Enum, object>.Invoke
	|
	|-RVA: 0x235D3D8 Offset: 0x235D3D8 VA: 0x235D3D8
	|-Func<object, Stream.ReadWriteParameters, object, object, object>.Invoke
	|
	|-RVA: 0x235E864 Offset: 0x235E864 VA: 0x235E864
	|-Func<object, object, object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235D878 Offset: 0x235D878 VA: 0x235D878
	|-Func<object, Stream.ReadWriteParameters, object, object, object>.BeginInvoke
	|
	|-RVA: 0x235DD84 Offset: 0x235DD84 VA: 0x235DD84
	|-Func<object, object, bool, object, object>.BeginInvoke
	|
	|-RVA: 0x235E290 Offset: 0x235E290 VA: 0x235E290
	|-Func<object, object, int, object, object>.BeginInvoke
	|
	|-RVA: 0x235E798 Offset: 0x235E798 VA: 0x235E798
	|-Func<object, object, object, Int32Enum, object>.BeginInvoke
	|
	|-RVA: 0x235ECA4 Offset: 0x235ECA4 VA: 0x235ECA4
	|-Func<object, object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual TResult EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235D928 Offset: 0x235D928 VA: 0x235D928
	|-Func<object, Stream.ReadWriteParameters, object, object, object>.EndInvoke
	|
	|-RVA: 0x235DE34 Offset: 0x235DE34 VA: 0x235DE34
	|-Func<object, object, bool, object, object>.EndInvoke
	|
	|-RVA: 0x235E33C Offset: 0x235E33C VA: 0x235E33C
	|-Func<object, object, int, object, object>.EndInvoke
	|
	|-RVA: 0x235E848 Offset: 0x235E848 VA: 0x235E848
	|-Func<object, object, object, Int32Enum, object>.EndInvoke
	|
	|-RVA: 0x235ECD8 Offset: 0x235ECD8 VA: 0x235ECD8
	|-Func<object, object, object, object, object>.EndInvoke
	*/
}

// Namespace: System
