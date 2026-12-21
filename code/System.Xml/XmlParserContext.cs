// namespace: System.Xml
// kind: class
// source: dump.cs lines 179665-179737

public class XmlParserContext // TypeDefIndex: 1857
{
	// Fields
	private XmlNameTable _nt; // 0x10
	private XmlNamespaceManager _nsMgr; // 0x18
	private string _docTypeName; // 0x20
	private string _pubId; // 0x28
	private string _sysId; // 0x30
	private string _internalSubset; // 0x38
	private string _xmlLang; // 0x40
	private XmlSpace _xmlSpace; // 0x48
	private string _baseURI; // 0x50
	private Encoding _encoding; // 0x58

	// Properties
	public XmlNameTable NameTable { get; }
	public XmlNamespaceManager NamespaceManager { get; }
	public string DocTypeName { get; }
	public string PublicId { get; }
	public string SystemId { get; }
	public string BaseURI { get; }
	public string InternalSubset { get; }
	public string XmlLang { get; }
	public XmlSpace XmlSpace { get; }
	public Encoding Encoding { get; }
	internal bool HasDtdInfo { get; }

	// Methods

	// RVA: 0x1E786A8 Offset: 0x1E786A8 VA: 0x1E786A8
	public void .ctor(XmlNameTable nt, XmlNamespaceManager nsMgr, string xmlLang, XmlSpace xmlSpace) { }

	// RVA: 0x1E78750 Offset: 0x1E78750 VA: 0x1E78750
	public void .ctor(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace) { }

	// RVA: 0x1E78780 Offset: 0x1E78780 VA: 0x1E78780
	public void .ctor(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace, Encoding enc) { }

	// RVA: 0x1E7895C Offset: 0x1E7895C VA: 0x1E7895C
	public XmlNameTable get_NameTable() { }

	// RVA: 0x1E78964 Offset: 0x1E78964 VA: 0x1E78964
	public XmlNamespaceManager get_NamespaceManager() { }

	// RVA: 0x1E7896C Offset: 0x1E7896C VA: 0x1E7896C
	public string get_DocTypeName() { }

	// RVA: 0x1E78974 Offset: 0x1E78974 VA: 0x1E78974
	public string get_PublicId() { }

	// RVA: 0x1E7897C Offset: 0x1E7897C VA: 0x1E7897C
	public string get_SystemId() { }

	// RVA: 0x1E78984 Offset: 0x1E78984 VA: 0x1E78984
	public string get_BaseURI() { }

	// RVA: 0x1E7898C Offset: 0x1E7898C VA: 0x1E7898C
	public string get_InternalSubset() { }

	// RVA: 0x1E78994 Offset: 0x1E78994 VA: 0x1E78994
	public string get_XmlLang() { }

	// RVA: 0x1E7899C Offset: 0x1E7899C VA: 0x1E7899C
	public XmlSpace get_XmlSpace() { }

	// RVA: 0x1E789A4 Offset: 0x1E789A4 VA: 0x1E789A4
	public Encoding get_Encoding() { }

	// RVA: 0x1E789AC Offset: 0x1E789AC VA: 0x1E789AC
	internal bool get_HasDtdInfo() { }
}

// Namespace: System.Xml
