// namespace: System
// kind: class
// source: dump.cs lines 42449-42529

public sealed class Converter<TInput, TOutput> : MulticastDelegate // TypeDefIndex: 161
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2896240 Offset: 0x2896240 VA: 0x2896240
	|-Converter<ManagerTrait, UsersManagerTraits>..ctor
	|-Converter<ParameterExpression, Expression>..ctor
	|-Converter<object, object>..ctor
	|-Converter<ParameterInfo, ParameterExpression>..ctor
	|
	|-RVA: 0x28955A0 Offset: 0x28955A0 VA: 0x28955A0
	|-Converter<IBounded, Edge>..ctor
	|-Converter<object, Edge>..ctor
	|
	|-RVA: 0x28959EC Offset: 0x28959EC VA: 0x28959EC
	|-Converter<IBounded, Triangle>..ctor
	|-Converter<object, Triangle>..ctor
	|
	|-RVA: 0x2895E44 Offset: 0x2895E44 VA: 0x2895E44
	|-Converter<object, int>..ctor
	|-Converter<string, int>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual TOutput Invoke(TInput input) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2896250 Offset: 0x2896250 VA: 0x2896250
	|-Converter<Type, string>.Invoke
	|-Converter<object, object>.Invoke
	|
	|-RVA: 0x28955B0 Offset: 0x28955B0 VA: 0x28955B0
	|-Converter<object, Edge>.Invoke
	|
	|-RVA: 0x28959FC Offset: 0x28959FC VA: 0x28959FC
	|-Converter<object, Triangle>.Invoke
	|
	|-RVA: 0x2895E54 Offset: 0x2895E54 VA: 0x2895E54
	|-Converter<object, int>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(TInput input, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2895984 Offset: 0x2895984 VA: 0x2895984
	|-Converter<object, Edge>.BeginInvoke
	|
	|-RVA: 0x2895DDC Offset: 0x2895DDC VA: 0x2895DDC
	|-Converter<object, Triangle>.BeginInvoke
	|
	|-RVA: 0x28961F0 Offset: 0x28961F0 VA: 0x28961F0
	|-Converter<object, int>.BeginInvoke
	|
	|-RVA: 0x28965EC Offset: 0x28965EC VA: 0x28965EC
	|-Converter<object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual TOutput EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28959A8 Offset: 0x28959A8 VA: 0x28959A8
	|-Converter<object, Edge>.EndInvoke
	|
	|-RVA: 0x2895E00 Offset: 0x2895E00 VA: 0x2895E00
	|-Converter<object, Triangle>.EndInvoke
	|
	|-RVA: 0x2896214 Offset: 0x2896214 VA: 0x2896214
	|-Converter<object, int>.EndInvoke
	|
	|-RVA: 0x2896610 Offset: 0x2896610 VA: 0x2896610
	|-Converter<object, object>.EndInvoke
	*/
}

// Namespace: System
