// namespace: System.Xml.Xsl
// kind: interface
// source: dump.cs lines 207438-207452

public interface IXsltContextVariable // TypeDefIndex: 2420
{
	// Properties
	public abstract XPathResultType VariableType { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract XPathResultType get_VariableType();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract object Evaluate(XsltContext xsltContext);
}

// Namespace: System.Xml.Xsl
