// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 90914-91001

internal class ConfigHandler : SmallXmlParser.IContentHandler // TypeDefIndex: 1179
{
	// Fields
	private ArrayList typeEntries; // 0x10
	private ArrayList channelInstances; // 0x18
	private ChannelData currentChannel; // 0x20
	private Stack currentProviderData; // 0x28
	private string currentClientUrl; // 0x30
	private string appName; // 0x38
	private string currentXmlPath; // 0x40
	private bool onlyDelayedChannels; // 0x48

	// Methods

	// RVA: 0x19FE4D8 Offset: 0x19FE4D8 VA: 0x19FE4D8
	public void .ctor(bool onlyDelayedChannels) { }

	// RVA: 0x19FE580 Offset: 0x19FE580 VA: 0x19FE580
	private void ValidatePath(string element, string[] paths) { }

	// RVA: 0x19FE68C Offset: 0x19FE68C VA: 0x19FE68C
	private bool CheckPath(string path) { }

	// RVA: 0x19FE778 Offset: 0x19FE778 VA: 0x19FE778 Slot: 4
	public void OnStartParsing(SmallXmlParser parser) { }

	// RVA: 0x19FE77C Offset: 0x19FE77C VA: 0x19FE77C Slot: 8
	public void OnProcessingInstruction(string name, string text) { }

	// RVA: 0x19FE780 Offset: 0x19FE780 VA: 0x19FE780 Slot: 10
	public void OnIgnorableWhitespace(string s) { }

	// RVA: 0x19FE784 Offset: 0x19FE784 VA: 0x19FE784 Slot: 6
	public void OnStartElement(string name, SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x19FE924 Offset: 0x19FE924 VA: 0x19FE924
	public void ParseElement(string name, SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1A01174 Offset: 0x1A01174 VA: 0x1A01174 Slot: 7
	public void OnEndElement(string name) { }

	// RVA: 0x19FF870 Offset: 0x19FF870 VA: 0x19FF870
	private void ReadCustomProviderData(string name, SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x19FFBE0 Offset: 0x19FFBE0 VA: 0x19FFBE0
	private void ReadLifetine(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1A011F8 Offset: 0x1A011F8 VA: 0x1A011F8
	private TimeSpan ParseTime(string s) { }

	// RVA: 0x1A00194 Offset: 0x1A00194 VA: 0x1A00194
	private void ReadChannel(SmallXmlParser.IAttrList attrs, bool isTemplate) { }

	// RVA: 0x1A00528 Offset: 0x1A00528 VA: 0x1A00528
	private ProviderData ReadProvider(string name, SmallXmlParser.IAttrList attrs, bool isTemplate) { }

	// RVA: 0x1A00B48 Offset: 0x1A00B48 VA: 0x1A00B48
	private void ReadClientActivated(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1A00C70 Offset: 0x1A00C70 VA: 0x1A00C70
	private void ReadServiceActivated(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1A008BC Offset: 0x1A008BC VA: 0x1A008BC
	private void ReadClientWellKnown(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1A009A0 Offset: 0x1A009A0 VA: 0x1A009A0
	private void ReadServiceWellKnown(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1A00D34 Offset: 0x1A00D34 VA: 0x1A00D34
	private void ReadInteropXml(SmallXmlParser.IAttrList attrs, bool isElement) { }

	// RVA: 0x1A00F08 Offset: 0x1A00F08 VA: 0x1A00F08
	private void ReadPreload(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x1A01658 Offset: 0x1A01658 VA: 0x1A01658
	private string GetNotNull(SmallXmlParser.IAttrList attrs, string name) { }

	// RVA: 0x1A01794 Offset: 0x1A01794 VA: 0x1A01794
	private string ExtractAssembly(ref string type) { }

	// RVA: 0x1A01864 Offset: 0x1A01864 VA: 0x1A01864 Slot: 9
	public void OnChars(string ch) { }

	// RVA: 0x1A01868 Offset: 0x1A01868 VA: 0x1A01868 Slot: 5
	public void OnEndParsing(SmallXmlParser parser) { }
}

// Namespace: System.Runtime.Remoting
