// namespace: System.Xml.Xsl
// kind: interface
// source: dump.cs lines 207423-207437

public interface IXsltContextFunction // TypeDefIndex: 2419
{
	// Properties
	public abstract XPathResultType ReturnType { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract XPathResultType get_ReturnType();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext);
}

// Namespace: System.Xml.Xsl
