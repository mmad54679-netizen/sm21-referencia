// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334994-335092

internal abstract class HeaderInfo // TypeDefIndex: 5557
{
	// Fields
	public bool AllowsMany; // 0x10
	public readonly HttpHeaderKind HeaderKind; // 0x14
	public readonly string Name; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDFAB60 Offset: 0xDFAB60 VA: 0xDFAB60
	private Func<object, string> <CustomToString>k__BackingField; // 0x20

	// Properties
	public Func<object, string> CustomToString { get; set; }
	public virtual string Separator { get; }

	// Methods

	// RVA: 0x1C0F80C Offset: 0x1C0F80C VA: 0x1C0F80C
	protected void .ctor(string name, HttpHeaderKind headerKind) { }

	// RVA: -1 Offset: -1
	public static HeaderInfo CreateSingle<T>(string name, TryParseDelegate<T> parser, HttpHeaderKind headerKind, Func<object, string> toString) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191F798 Offset: 0x191F798 VA: 0x191F798
	|-HeaderInfo.CreateSingle<byte[]>
	|-HeaderInfo.CreateSingle<AuthenticationHeaderValue>
	|-HeaderInfo.CreateSingle<CacheControlHeaderValue>
	|-HeaderInfo.CreateSingle<ContentDispositionHeaderValue>
	|-HeaderInfo.CreateSingle<ContentRangeHeaderValue>
	|-HeaderInfo.CreateSingle<EntityTagHeaderValue>
	|-HeaderInfo.CreateSingle<MediaTypeHeaderValue>
	|-HeaderInfo.CreateSingle<RangeConditionHeaderValue>
	|-HeaderInfo.CreateSingle<RangeHeaderValue>
	|-HeaderInfo.CreateSingle<RetryConditionHeaderValue>
	|-HeaderInfo.CreateSingle<object>
	|-HeaderInfo.CreateSingle<string>
	|-HeaderInfo.CreateSingle<Uri>
	|
	|-RVA: 0x191F5F4 Offset: 0x191F5F4 VA: 0x191F5F4
	|-HeaderInfo.CreateSingle<DateTimeOffset>
	|
	|-RVA: 0x191F680 Offset: 0x191F680 VA: 0x191F680
	|-HeaderInfo.CreateSingle<int>
	|
	|-RVA: 0x191F70C Offset: 0x191F70C VA: 0x191F70C
	|-HeaderInfo.CreateSingle<long>
	|
	|-RVA: 0x191F824 Offset: 0x191F824 VA: 0x191F824
	|-HeaderInfo.CreateSingle<TimeSpan>
	*/

	// RVA: -1 Offset: -1
	public static HeaderInfo CreateMulti<T>(string name, TryParseListDelegate<T> elementParser, HttpHeaderKind headerKind, int minimalCount = 1, string separator = ", ") { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191F560 Offset: 0x191F560 VA: 0x191F560
	|-HeaderInfo.CreateMulti<AuthenticationHeaderValue>
	|-HeaderInfo.CreateMulti<EntityTagHeaderValue>
	|-HeaderInfo.CreateMulti<MediaTypeWithQualityHeaderValue>
	|-HeaderInfo.CreateMulti<NameValueHeaderValue>
	|-HeaderInfo.CreateMulti<NameValueWithParametersHeaderValue>
	|-HeaderInfo.CreateMulti<ProductHeaderValue>
	|-HeaderInfo.CreateMulti<ProductInfoHeaderValue>
	|-HeaderInfo.CreateMulti<StringWithQualityHeaderValue>
	|-HeaderInfo.CreateMulti<TransferCodingHeaderValue>
	|-HeaderInfo.CreateMulti<TransferCodingWithQualityHeaderValue>
	|-HeaderInfo.CreateMulti<ViaHeaderValue>
	|-HeaderInfo.CreateMulti<WarningHeaderValue>
	|-HeaderInfo.CreateMulti<object>
	|-HeaderInfo.CreateMulti<string>
	*/

	// RVA: 0x1C0F848 Offset: 0x1C0F848 VA: 0x1C0F848
	public object CreateCollection(HttpHeaders headers) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB1E8 Offset: 0xDFB1E8 VA: 0xDFB1E8
	// RVA: 0x1C0F858 Offset: 0x1C0F858 VA: 0x1C0F858
	public Func<object, string> get_CustomToString() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB1F8 Offset: 0xDFB1F8 VA: 0xDFB1F8
	// RVA: 0x1C0F860 Offset: 0x1C0F860 VA: 0x1C0F860
	private void set_CustomToString(Func<object, string> value) { }

	// RVA: 0x1C0F868 Offset: 0x1C0F868 VA: 0x1C0F868 Slot: 4
	public virtual string get_Separator() { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void AddToCollection(object collection, object value);

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract object CreateCollection(HttpHeaders headers, HeaderInfo headerInfo);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract List<string> ToStringCollection(object collection);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract bool TryParse(string value, out object result);
}

// Namespace: 
