// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334583-334632

internal sealed class ElementTryParser<T> : MulticastDelegate // TypeDefIndex: 5549
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x218114C Offset: 0x218114C VA: 0x218114C
	|-ElementTryParser<AuthenticationHeaderValue>..ctor
	|-ElementTryParser<EntityTagHeaderValue>..ctor
	|-ElementTryParser<MediaTypeWithQualityHeaderValue>..ctor
	|-ElementTryParser<NameValueHeaderValue>..ctor
	|-ElementTryParser<NameValueWithParametersHeaderValue>..ctor
	|-ElementTryParser<ProductHeaderValue>..ctor
	|-ElementTryParser<StringWithQualityHeaderValue>..ctor
	|-ElementTryParser<TransferCodingHeaderValue>..ctor
	|-ElementTryParser<TransferCodingWithQualityHeaderValue>..ctor
	|-ElementTryParser<ViaHeaderValue>..ctor
	|-ElementTryParser<WarningHeaderValue>..ctor
	|-ElementTryParser<object>..ctor
	|-ElementTryParser<string>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual bool Invoke(Lexer lexer, out T parsedValue, out Token token) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x218115C Offset: 0x218115C VA: 0x218115C
	|-ElementTryParser<object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(Lexer lexer, out T parsedValue, out Token token, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2181578 Offset: 0x2181578 VA: 0x2181578
	|-ElementTryParser<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual bool EndInvoke(out T parsedValue, out Token token, IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2181628 Offset: 0x2181628 VA: 0x2181628
	|-ElementTryParser<object>.EndInvoke
	*/
}

// Namespace: System.Net.Http.Headers
