// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334633-334664

internal static class CollectionParser // TypeDefIndex: 5550
{
	// Methods

	// RVA: -1 Offset: -1
	public static bool TryParse<T>(string input, int minimalCount, ElementTryParser<T> parser, out List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A9C5C Offset: 0x16A9C5C VA: 0x16A9C5C
	|-CollectionParser.TryParse<AuthenticationHeaderValue>
	|-CollectionParser.TryParse<EntityTagHeaderValue>
	|-CollectionParser.TryParse<MediaTypeWithQualityHeaderValue>
	|-CollectionParser.TryParse<NameValueHeaderValue>
	|-CollectionParser.TryParse<NameValueWithParametersHeaderValue>
	|-CollectionParser.TryParse<ProductHeaderValue>
	|-CollectionParser.TryParse<StringWithQualityHeaderValue>
	|-CollectionParser.TryParse<TransferCodingHeaderValue>
	|-CollectionParser.TryParse<TransferCodingWithQualityHeaderValue>
	|-CollectionParser.TryParse<ViaHeaderValue>
	|-CollectionParser.TryParse<WarningHeaderValue>
	|-CollectionParser.TryParse<object>
	|-CollectionParser.TryParse<string>
	*/

	// RVA: 0x1C0DDAC Offset: 0x1C0DDAC VA: 0x1C0DDAC
	public static bool TryParse(string input, int minimalCount, out List<string> result) { }

	// RVA: 0x1C0DE4C Offset: 0x1C0DE4C VA: 0x1C0DE4C
	private static bool TryParseStringElement(Lexer lexer, out string parsedValue, out Token t) { }
}

// Namespace: System.Net.Http.Headers
