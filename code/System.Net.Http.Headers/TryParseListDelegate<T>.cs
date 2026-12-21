// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334943-334993

internal sealed class TryParseListDelegate<T> : MulticastDelegate // TypeDefIndex: 5556
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2185054 Offset: 0x2185054 VA: 0x2185054
	|-TryParseListDelegate<AuthenticationHeaderValue>..ctor
	|-TryParseListDelegate<EntityTagHeaderValue>..ctor
	|-TryParseListDelegate<MediaTypeWithQualityHeaderValue>..ctor
	|-TryParseListDelegate<NameValueHeaderValue>..ctor
	|-TryParseListDelegate<NameValueWithParametersHeaderValue>..ctor
	|-TryParseListDelegate<ProductHeaderValue>..ctor
	|-TryParseListDelegate<ProductInfoHeaderValue>..ctor
	|-TryParseListDelegate<StringWithQualityHeaderValue>..ctor
	|-TryParseListDelegate<TransferCodingHeaderValue>..ctor
	|-TryParseListDelegate<TransferCodingWithQualityHeaderValue>..ctor
	|-TryParseListDelegate<ViaHeaderValue>..ctor
	|-TryParseListDelegate<WarningHeaderValue>..ctor
	|-TryParseListDelegate<object>..ctor
	|-TryParseListDelegate<string>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual bool Invoke(string value, int minimalCount, out List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2185064 Offset: 0x2185064 VA: 0x2185064
	|-TryParseListDelegate<object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(string value, int minimalCount, out List<T> result, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21854A4 Offset: 0x21854A4 VA: 0x21854A4
	|-TryParseListDelegate<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual bool EndInvoke(out List<T> result, IAsyncResult __result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2185548 Offset: 0x2185548 VA: 0x2185548
	|-TryParseListDelegate<object>.EndInvoke
	*/
}

// Namespace: System.Net.Http.Headers
