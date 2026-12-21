// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337036-337123

public abstract class XObject : IXmlLineInfo // TypeDefIndex: 5610
{
	// Fields
	internal XContainer parent; // 0x10
	internal object annotations; // 0x18

	// Properties
	public string BaseUri { get; }
	public abstract XmlNodeType NodeType { get; }
	public XElement Parent { get; }
	private int System.Xml.IXmlLineInfo.LineNumber { get; }
	private int System.Xml.IXmlLineInfo.LinePosition { get; }
	internal bool HasBaseUri { get; }

	// Methods

	// RVA: 0x2B248C4 Offset: 0x2B248C4 VA: 0x2B248C4
	internal void .ctor() { }

	// RVA: 0x2B28874 Offset: 0x2B28874 VA: 0x2B28874
	public string get_BaseUri() { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract XmlNodeType get_NodeType();

	// RVA: 0x2B2BEB0 Offset: 0x2B2BEB0 VA: 0x2B2BEB0
	public XElement get_Parent() { }

	// RVA: 0x2B2A9E0 Offset: 0x2B2A9E0 VA: 0x2B2A9E0
	public void AddAnnotation(object annotation) { }

	// RVA: 0x2B2BF34 Offset: 0x2B2BF34 VA: 0x2B2BF34
	public object Annotation(Type type) { }

	// RVA: -1 Offset: -1
	public T Annotation<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17234B0 Offset: 0x17234B0 VA: 0x17234B0
	|-XObject.Annotation<object>
	|-XObject.Annotation<BaseUriAnnotation>
	|-XObject.Annotation<LineInfoAnnotation>
	|-XObject.Annotation<XObjectChangeAnnotation>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDFB9CC Offset: 0xDFB9CC VA: 0xDFB9CC
	// RVA: -1 Offset: -1
	public IEnumerable<T> Annotations<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DF20C Offset: 0x18DF20C VA: 0x18DF20C
	|-XObject.Annotations<object>
	|-XObject.Annotations<XObjectChangeAnnotation>
	*/

	// RVA: 0x2B2C0B0 Offset: 0x2B2C0B0 VA: 0x2B2C0B0 Slot: 4
	private bool System.Xml.IXmlLineInfo.HasLineInfo() { }

	// RVA: 0x2B2C10C Offset: 0x2B2C10C VA: 0x2B2C10C Slot: 5
	private int System.Xml.IXmlLineInfo.get_LineNumber() { }

	// RVA: 0x2B2C168 Offset: 0x2B2C168 VA: 0x2B2C168 Slot: 6
	private int System.Xml.IXmlLineInfo.get_LinePosition() { }

	// RVA: 0x2B28818 Offset: 0x2B28818 VA: 0x2B28818
	internal bool get_HasBaseUri() { }

	// RVA: 0x2B26EBC Offset: 0x2B26EBC VA: 0x2B26EBC
	internal bool NotifyChanged(object sender, XObjectChangeEventArgs e) { }

	// RVA: 0x2B26E04 Offset: 0x2B26E04 VA: 0x2B26E04
	internal bool NotifyChanging(object sender, XObjectChangeEventArgs e) { }

	// RVA: 0x2B286B4 Offset: 0x2B286B4 VA: 0x2B286B4
	internal void SetBaseUri(string baseUri) { }

	// RVA: 0x2B28728 Offset: 0x2B28728 VA: 0x2B28728
	internal void SetLineInfo(int lineNumber, int linePosition) { }

	// RVA: 0x2B261A0 Offset: 0x2B261A0 VA: 0x2B261A0
	internal bool SkipNotify() { }

	// RVA: 0x2B2BA40 Offset: 0x2B2BA40 VA: 0x2B2BA40
	internal SaveOptions GetSaveOptionsFromAnnotations() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFB838 Offset: 0xDFB838 VA: 0xDFB838
