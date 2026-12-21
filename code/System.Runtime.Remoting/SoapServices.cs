// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91379-91444

public class SoapServices // TypeDefIndex: 1191
{
	// Fields
	private static Hashtable _xmlTypes; // 0x0
	private static Hashtable _xmlElements; // 0x8
	private static Hashtable _soapActions; // 0x10
	private static Hashtable _soapActionsMethods; // 0x18
	private static Hashtable _typeInfos; // 0x20

	// Properties
	public static string XmlNsForClrTypeWithAssembly { get; }
	public static string XmlNsForClrTypeWithNs { get; }
	public static string XmlNsForClrTypeWithNsAndAssembly { get; }

	// Methods

	// RVA: 0x1EEA2D8 Offset: 0x1EEA2D8 VA: 0x1EEA2D8
	public static string get_XmlNsForClrTypeWithAssembly() { }

	// RVA: 0x1EEA320 Offset: 0x1EEA320 VA: 0x1EEA320
	public static string get_XmlNsForClrTypeWithNs() { }

	// RVA: 0x1EEA368 Offset: 0x1EEA368 VA: 0x1EEA368
	public static string get_XmlNsForClrTypeWithNsAndAssembly() { }

	// RVA: 0x1EDFC34 Offset: 0x1EDFC34 VA: 0x1EDFC34
	public static string CodeXmlNamespaceForClrTypeNamespace(string typeNamespace, string assemblyName) { }

	// RVA: 0x1EEA460 Offset: 0x1EEA460 VA: 0x1EEA460
	private static string GetNameKey(string name, string namspace) { }

	// RVA: 0x1EEA4DC Offset: 0x1EEA4DC VA: 0x1EEA4DC
	private static string GetAssemblyName(MethodBase mb) { }

	// RVA: 0x1EEA610 Offset: 0x1EEA610 VA: 0x1EEA610
	public static bool GetXmlElementForInteropType(Type type, out string xmlElement, out string xmlNamespace) { }

	// RVA: 0x1EDF958 Offset: 0x1EDF958 VA: 0x1EDF958
	public static string GetXmlNamespaceForMethodCall(MethodBase mb) { }

	// RVA: 0x1EDF8B4 Offset: 0x1EDF8B4 VA: 0x1EDF8B4
	public static string GetXmlNamespaceForMethodResponse(MethodBase mb) { }

	// RVA: 0x1EEA6E4 Offset: 0x1EEA6E4 VA: 0x1EEA6E4
	public static bool GetXmlTypeForInteropType(Type type, out string xmlType, out string xmlTypeNamespace) { }

	// RVA: 0x1EEA7B0 Offset: 0x1EEA7B0 VA: 0x1EEA7B0
	public static void PreLoad(Assembly assembly) { }

	// RVA: 0x1EEA88C Offset: 0x1EEA88C VA: 0x1EEA88C
	public static void PreLoad(Type type) { }

	// RVA: 0x1EEAEFC Offset: 0x1EEAEFC VA: 0x1EEAEFC
	public static void RegisterInteropXmlElement(string xmlElement, string xmlNamespace, Type type) { }

	// RVA: 0x1EEAD98 Offset: 0x1EEAD98 VA: 0x1EEAD98
	public static void RegisterInteropXmlType(string xmlType, string xmlTypeNamespace, Type type) { }

	// RVA: 0x1EEA3B0 Offset: 0x1EEA3B0 VA: 0x1EEA3B0
	private static string EncodeNs(string ns) { }

	// RVA: 0x1EEB068 Offset: 0x1EEB068 VA: 0x1EEB068
	private static void .cctor() { }
}

// Namespace: 
