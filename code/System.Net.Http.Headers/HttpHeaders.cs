// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335416-335514

public abstract class HttpHeaders : IEnumerable<KeyValuePair<string, IEnumerable<string>>>, IEnumerable // TypeDefIndex: 5563
{
	// Fields
	private static readonly Dictionary<string, HeaderInfo> known_headers; // 0x0
	private readonly Dictionary<string, HttpHeaders.HeaderBucket> headers; // 0x10
	private readonly HttpHeaderKind HeaderKind; // 0x18
	internal Nullable<bool> connectionclose; // 0x1C
	internal Nullable<bool> transferEncodingChunked; // 0x1E

	// Methods

	// RVA: 0x1C0FB48 Offset: 0x1C0FB48 VA: 0x1C0FB48
	private static void .cctor() { }

	// RVA: 0x1C115B4 Offset: 0x1C115B4 VA: 0x1C115B4
	protected void .ctor() { }

	// RVA: 0x1C0F948 Offset: 0x1C0F948 VA: 0x1C0F948
	internal void .ctor(HttpHeaderKind headerKind) { }

	// RVA: 0x1C1169C Offset: 0x1C1169C VA: 0x1C1169C
	private bool AddInternal(string name, IEnumerable<string> values, HeaderInfo headerInfo, bool ignoreInvalid) { }

	// RVA: 0x1C11C40 Offset: 0x1C11C40 VA: 0x1C11C40
	public bool TryAddWithoutValidation(string name, IEnumerable<string> values) { }

	// RVA: 0x1C11E00 Offset: 0x1C11E00 VA: 0x1C11E00
	private HeaderInfo CheckName(string name) { }

	// RVA: 0x1C11D18 Offset: 0x1C11D18 VA: 0x1C11D18
	private bool TryCheckName(string name, out HeaderInfo headerInfo) { }

	[IteratorStateMachineAttribute] // RVA: 0xDFB208 Offset: 0xDFB208 VA: 0xDFB208
	// RVA: 0x1C120C8 Offset: 0x1C120C8 VA: 0x1C120C8 Slot: 4
	public IEnumerator<KeyValuePair<string, IEnumerable<string>>> GetEnumerator() { }

	// RVA: 0x1C12164 Offset: 0x1C12164 VA: 0x1C12164 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1C12168 Offset: 0x1C12168 VA: 0x1C12168
	public bool Remove(string name) { }

	// RVA: 0x1C121DC Offset: 0x1C121DC VA: 0x1C121DC
	internal static string GetSingleHeaderString(string key, IEnumerable<string> values) { }

	// RVA: 0x1C12588 Offset: 0x1C12588 VA: 0x1C12588 Slot: 3
	public override string ToString() { }

	// RVA: -1 Offset: -1
	internal void AddOrRemove<T>(string name, T value, Func<object, string> converter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C513E8 Offset: 0x1C513E8 VA: 0x1C513E8
	|-HttpHeaders.AddOrRemove<MediaTypeHeaderValue>
	|-HttpHeaders.AddOrRemove<object>
	*/

	// RVA: 0x1C12850 Offset: 0x1C12850 VA: 0x1C12850
	private List<string> GetAllHeaderValues(HttpHeaders.HeaderBucket bucket, HeaderInfo headerInfo) { }

	// RVA: 0x1C12AB0 Offset: 0x1C12AB0 VA: 0x1C12AB0
	internal static HttpHeaderKind GetKnownHeaderKind(string name) { }

	// RVA: -1 Offset: -1
	internal T GetValue<T>(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x172294C Offset: 0x172294C VA: 0x172294C
	|-HttpHeaders.GetValue<MediaTypeHeaderValue>
	|-HttpHeaders.GetValue<object>
	|-HttpHeaders.GetValue<string>
	|
	|-RVA: 0x1722710 Offset: 0x1722710 VA: 0x1722710
	|-HttpHeaders.GetValue<Nullable<long>>
	*/

	// RVA: -1 Offset: -1
	internal HttpHeaderValueCollection<T> GetValues<T>(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191F8B0 Offset: 0x191F8B0 VA: 0x191F8B0
	|-HttpHeaders.GetValues<TransferCodingHeaderValue>
	|-HttpHeaders.GetValues<object>
	|-HttpHeaders.GetValues<string>
	*/

	// RVA: -1 Offset: -1
	internal void SetValue<T>(string name, T value, Func<object, string> toStringConverter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C51410 Offset: 0x1C51410 VA: 0x1C51410
	|-HttpHeaders.SetValue<long>
	|
	|-RVA: 0x1C514F4 Offset: 0x1C514F4 VA: 0x1C514F4
	|-HttpHeaders.SetValue<object>
	*/
}

// Namespace: 
