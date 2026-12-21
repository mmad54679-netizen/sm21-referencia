// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334845-334942

internal sealed class TryParseDelegate<T> : MulticastDelegate // TypeDefIndex: 5555
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x218470C Offset: 0x218470C VA: 0x218470C
	|-TryParseDelegate<byte[]>..ctor
	|-TryParseDelegate<AuthenticationHeaderValue>..ctor
	|-TryParseDelegate<CacheControlHeaderValue>..ctor
	|-TryParseDelegate<ContentDispositionHeaderValue>..ctor
	|-TryParseDelegate<ContentRangeHeaderValue>..ctor
	|-TryParseDelegate<EntityTagHeaderValue>..ctor
	|-TryParseDelegate<MediaTypeHeaderValue>..ctor
	|-TryParseDelegate<RangeConditionHeaderValue>..ctor
	|-TryParseDelegate<RangeHeaderValue>..ctor
	|-TryParseDelegate<RetryConditionHeaderValue>..ctor
	|-TryParseDelegate<object>..ctor
	|-TryParseDelegate<string>..ctor
	|-TryParseDelegate<Uri>..ctor
	|
	|-RVA: 0x2183884 Offset: 0x2183884 VA: 0x2183884
	|-TryParseDelegate<DateTimeOffset>..ctor
	|
	|-RVA: 0x2183D5C Offset: 0x2183D5C VA: 0x2183D5C
	|-TryParseDelegate<int>..ctor
	|
	|-RVA: 0x2184234 Offset: 0x2184234 VA: 0x2184234
	|-TryParseDelegate<long>..ctor
	|
	|-RVA: 0x2184B7C Offset: 0x2184B7C VA: 0x2184B7C
	|-TryParseDelegate<TimeSpan>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual bool Invoke(string value, out T result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183894 Offset: 0x2183894 VA: 0x2183894
	|-TryParseDelegate<DateTimeOffset>.Invoke
	|
	|-RVA: 0x2183D6C Offset: 0x2183D6C VA: 0x2183D6C
	|-TryParseDelegate<int>.Invoke
	|
	|-RVA: 0x2184244 Offset: 0x2184244 VA: 0x2184244
	|-TryParseDelegate<long>.Invoke
	|
	|-RVA: 0x218471C Offset: 0x218471C VA: 0x218471C
	|-TryParseDelegate<object>.Invoke
	|
	|-RVA: 0x2184B8C Offset: 0x2184B8C VA: 0x2184B8C
	|-TryParseDelegate<TimeSpan>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(string value, out T result, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183C88 Offset: 0x2183C88 VA: 0x2183C88
	|-TryParseDelegate<DateTimeOffset>.BeginInvoke
	|
	|-RVA: 0x2184160 Offset: 0x2184160 VA: 0x2184160
	|-TryParseDelegate<int>.BeginInvoke
	|
	|-RVA: 0x2184638 Offset: 0x2184638 VA: 0x2184638
	|-TryParseDelegate<long>.BeginInvoke
	|
	|-RVA: 0x2184B10 Offset: 0x2184B10 VA: 0x2184B10
	|-TryParseDelegate<object>.BeginInvoke
	|
	|-RVA: 0x2184F80 Offset: 0x2184F80 VA: 0x2184F80
	|-TryParseDelegate<TimeSpan>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual bool EndInvoke(out T result, IAsyncResult __result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183D24 Offset: 0x2183D24 VA: 0x2183D24
	|-TryParseDelegate<DateTimeOffset>.EndInvoke
	|
	|-RVA: 0x21841FC Offset: 0x21841FC VA: 0x21841FC
	|-TryParseDelegate<int>.EndInvoke
	|
	|-RVA: 0x21846D4 Offset: 0x21846D4 VA: 0x21846D4
	|-TryParseDelegate<long>.EndInvoke
	|
	|-RVA: 0x2184B44 Offset: 0x2184B44 VA: 0x2184B44
	|-TryParseDelegate<object>.EndInvoke
	|
	|-RVA: 0x218501C Offset: 0x218501C VA: 0x218501C
	|-TryParseDelegate<TimeSpan>.EndInvoke
	*/
}

// Namespace: System.Net.Http.Headers
