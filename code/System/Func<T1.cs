// namespace: System
// kind: class
// source: dump.cs lines 40651-40823

public sealed class Func<T1, T2, TResult> : MulticastDelegate // TypeDefIndex: 149
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235BB10 Offset: 0x235BB10 VA: 0x235BB10
	|-Func<AsyncCallback, object, IAsyncResult>..ctor
	|-Func<object, object, object>..ctor
	|-Func<string, string, string>..ctor
	|
	|-RVA: 0x2AAB2C4 Offset: 0x2AAB2C4 VA: 0x2AAB2C4
	|-Func<char, int, object>..ctor
	|-Func<char, int, string>..ctor
	|
	|-RVA: 0x2AAB610 Offset: 0x2AAB610 VA: 0x2AAB610
	|-Func<KeyValuePair<int, SaveMetadata>, KeyValuePair<int, SaveMetadata>, KeyValuePair<int, SaveMetadata>>..ctor
	|-Func<KeyValuePair<int, object>, KeyValuePair<int, object>, KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x235A6A4 Offset: 0x235A6A4 VA: 0x235A6A4
	|-Func<double, bool, double>..ctor
	|
	|-RVA: 0x235B6B4 Offset: 0x235B6B4 VA: 0x235B6B4
	|-Func<Stream, IAsyncResult, int>..ctor
	|-Func<object, object, int>..ctor
	|
	|-RVA: 0x235BF4C Offset: 0x235BF4C VA: 0x235BF4C
	|-Func<Stream, IAsyncResult, VoidTaskResult>..ctor
	|-Func<object, object, VoidTaskResult>..ctor
	|
	|-RVA: 0x235AA18 Offset: 0x235AA18 VA: 0x235AA18
	|-Func<int, IntPtr, bool>..ctor
	|
	|-RVA: 0x235AD88 Offset: 0x235AD88 VA: 0x235AD88
	|-Func<object, int, object>..ctor
	|
	|-RVA: 0x235B254 Offset: 0x235B254 VA: 0x235B254
	|-Func<object, object, bool>..ctor
	|-Func<MemberInfo, MemberInfo, bool>..ctor
	|-Func<ParameterInfo, ParameterInfo, bool>..ctor
	|-Func<Type, Type, bool>..ctor
	|
	|-RVA: 0x235C3AC Offset: 0x235C3AC VA: 0x235C3AC
	|-Func<float, int, int>..ctor
	|
	|-RVA: 0x235C71C Offset: 0x235C71C VA: 0x235C71C
	|-Func<float, int, float>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual TResult Invoke(T1 arg1, T2 arg2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x235A6B4 Offset: 0x235A6B4 VA: 0x235A6B4
	|-Func<double, bool, double>.Invoke
	|
	|-RVA: 0x235AA28 Offset: 0x235AA28 VA: 0x235AA28
	|-Func<int, IntPtr, bool>.Invoke
	|
	|-RVA: 0x235B264 Offset: 0x235B264 VA: 0x235B264
	|-Func<MemberInfo, MemberInfo, bool>.Invoke
	|-Func<object, object, bool>.Invoke
	|
	|-RVA: 0x235BB20 Offset: 0x235BB20 VA: 0x235BB20
	|-Func<CallSite, object, object>.Invoke
	|-Func<CallSite, object, string>.Invoke
	|-Func<AsyncCallback, object, IAsyncResult>.Invoke
	|-Func<object, object, object>.Invoke
	|
	|-RVA: 0x235AD98 Offset: 0x235AD98 VA: 0x235AD98
	|-Func<RTHandleSystem, int, RTHandle>.Invoke
	|-Func<object, int, object>.Invoke
	|
	|-RVA: 0x2AAB2D4 Offset: 0x2AAB2D4 VA: 0x2AAB2D4
	|-Func<char, int, object>.Invoke
	|
	|-RVA: 0x2AAB620 Offset: 0x2AAB620 VA: 0x2AAB620
	|-Func<KeyValuePair<int, object>, KeyValuePair<int, object>, KeyValuePair<int, object>>.Invoke
	|
	|-RVA: 0x235B6C4 Offset: 0x235B6C4 VA: 0x235B6C4
	|-Func<object, object, int>.Invoke
	|
	|-RVA: 0x235BF5C Offset: 0x235BF5C VA: 0x235BF5C
	|-Func<object, object, VoidTaskResult>.Invoke
	|
	|-RVA: 0x235C3BC Offset: 0x235C3BC VA: 0x235C3BC
	|-Func<float, int, int>.Invoke
	|
	|-RVA: 0x235C72C Offset: 0x235C72C VA: 0x235C72C
	|-Func<float, int, float>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AAB558 Offset: 0x2AAB558 VA: 0x2AAB558
	|-Func<char, int, object>.BeginInvoke
	|
	|-RVA: 0x2AAB8FC Offset: 0x2AAB8FC VA: 0x2AAB8FC
	|-Func<KeyValuePair<int, object>, KeyValuePair<int, object>, KeyValuePair<int, object>>.BeginInvoke
	|
	|-RVA: 0x235A93C Offset: 0x235A93C VA: 0x235A93C
	|-Func<double, bool, double>.BeginInvoke
	|
	|-RVA: 0x235ACB0 Offset: 0x235ACB0 VA: 0x235ACB0
	|-Func<int, IntPtr, bool>.BeginInvoke
	|
	|-RVA: 0x235B1AC Offset: 0x235B1AC VA: 0x235B1AC
	|-Func<object, int, object>.BeginInvoke
	|
	|-RVA: 0x235B658 Offset: 0x235B658 VA: 0x235B658
	|-Func<object, object, bool>.BeginInvoke
	|
	|-RVA: 0x235BAB4 Offset: 0x235BAB4 VA: 0x235BAB4
	|-Func<object, object, int>.BeginInvoke
	|
	|-RVA: 0x235BF10 Offset: 0x235BF10 VA: 0x235BF10
	|-Func<object, object, object>.BeginInvoke
	|
	|-RVA: 0x235C350 Offset: 0x235C350 VA: 0x235C350
	|-Func<object, object, VoidTaskResult>.BeginInvoke
	|
	|-RVA: 0x235C644 Offset: 0x235C644 VA: 0x235C644
	|-Func<float, int, int>.BeginInvoke
	|
	|-RVA: 0x235C9B4 Offset: 0x235C9B4 VA: 0x235C9B4
	|-Func<float, int, float>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual TResult EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2AAB604 Offset: 0x2AAB604 VA: 0x2AAB604
	|-Func<char, int, object>.EndInvoke
	|
	|-RVA: 0x2AAB9A0 Offset: 0x2AAB9A0 VA: 0x2AAB9A0
	|-Func<KeyValuePair<int, object>, KeyValuePair<int, object>, KeyValuePair<int, object>>.EndInvoke
	|
	|-RVA: 0x235A9EC Offset: 0x235A9EC VA: 0x235A9EC
	|-Func<double, bool, double>.EndInvoke
	|
	|-RVA: 0x235AD5C Offset: 0x235AD5C VA: 0x235AD5C
	|-Func<int, IntPtr, bool>.EndInvoke
	|
	|-RVA: 0x235B248 Offset: 0x235B248 VA: 0x235B248
	|-Func<object, int, object>.EndInvoke
	|
	|-RVA: 0x235B688 Offset: 0x235B688 VA: 0x235B688
	|-Func<object, object, bool>.EndInvoke
	|
	|-RVA: 0x235BAE4 Offset: 0x235BAE4 VA: 0x235BAE4
	|-Func<object, object, int>.EndInvoke
	|
	|-RVA: 0x235BF40 Offset: 0x235BF40 VA: 0x235BF40
	|-Func<object, object, object>.EndInvoke
	|
	|-RVA: 0x235C380 Offset: 0x235C380 VA: 0x235C380
	|-Func<object, object, VoidTaskResult>.EndInvoke
	|
	|-RVA: 0x235C6F0 Offset: 0x235C6F0 VA: 0x235C6F0
	|-Func<float, int, int>.EndInvoke
	|
	|-RVA: 0x235CA60 Offset: 0x235CA60 VA: 0x235CA60
	|-Func<float, int, float>.EndInvoke
	*/
}

// Namespace: System
[TypeForwardedFromAttribute] // RVA: 0xD8D6B8 Offset: 0xD8D6B8 VA: 0xD8D6B8
