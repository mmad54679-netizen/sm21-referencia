// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194718-194810

internal sealed class ParticleContentValidator : ContentValidator // TypeDefIndex: 2157
{
	// Fields
	private SymbolsDictionary symbols; // 0x18
	private Positions positions; // 0x20
	private Stack stack; // 0x28
	private SyntaxTreeNode contentNode; // 0x30
	private bool isPartial; // 0x38
	private int minMaxNodesCount; // 0x3C
	private bool enableUpaCheck; // 0x40

	// Methods

	// RVA: 0x1601848 Offset: 0x1601848 VA: 0x1601848
	public void .ctor(XmlSchemaContentType contentType) { }

	// RVA: 0x1601850 Offset: 0x1601850 VA: 0x1601850
	public void .ctor(XmlSchemaContentType contentType, bool enableUpaCheck) { }

	// RVA: 0x16018D8 Offset: 0x16018D8 VA: 0x16018D8 Slot: 5
	public override void InitValidation(ValidationState context) { }

	// RVA: 0x1601938 Offset: 0x1601938 VA: 0x1601938 Slot: 6
	public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

	// RVA: 0x1601998 Offset: 0x1601998 VA: 0x1601998 Slot: 7
	public override bool CompleteValidation(ValidationState context) { }

	// RVA: 0x16019F8 Offset: 0x16019F8 VA: 0x16019F8
	public void Start() { }

	// RVA: 0x1601AFC Offset: 0x1601AFC VA: 0x1601AFC
	public void OpenGroup() { }

	// RVA: 0x1601B24 Offset: 0x1601B24 VA: 0x1601B24
	public void CloseGroup() { }

	// RVA: 0x1601C70 Offset: 0x1601C70 VA: 0x1601C70
	public bool Exists(XmlQualifiedName name) { }

	// RVA: 0x1601C8C Offset: 0x1601C8C VA: 0x1601C8C
	public void AddName(XmlQualifiedName name, object particle) { }

	// RVA: 0x1601E2C Offset: 0x1601E2C VA: 0x1601E2C
	public void AddNamespaceList(NamespaceList namespaceList, object particle) { }

	// RVA: 0x1601D40 Offset: 0x1601D40 VA: 0x1601D40
	private void AddLeafNode(SyntaxTreeNode node) { }

	// RVA: 0x1601EC4 Offset: 0x1601EC4 VA: 0x1601EC4
	public void AddChoice() { }

	// RVA: 0x1601FA8 Offset: 0x1601FA8 VA: 0x1601FA8
	public void AddSequence() { }

	// RVA: 0x160208C Offset: 0x160208C VA: 0x160208C
	public void AddStar() { }

	// RVA: 0x1602248 Offset: 0x1602248 VA: 0x1602248
	public void AddPlus() { }

	// RVA: 0x16022B4 Offset: 0x16022B4 VA: 0x16022B4
	public void AddQMark() { }

	// RVA: 0x1602320 Offset: 0x1602320 VA: 0x1602320
	public void AddLeafRange(Decimal min, Decimal max) { }

	// RVA: 0x16020F0 Offset: 0x16020F0 VA: 0x16020F0
	private void Closure(InteriorNode node) { }

	// RVA: 0x1602410 Offset: 0x1602410 VA: 0x1602410
	public ContentValidator Finish(bool useDFA) { }

	// RVA: 0x16029AC Offset: 0x16029AC VA: 0x16029AC
	private BitSet[] CalculateTotalFollowposForRangeNodes(BitSet firstpos, BitSet[] followpos, out BitSet posWithRangeTerminals) { }

	// RVA: 0x1602E34 Offset: 0x1602E34 VA: 0x1602E34
	private void CheckCMUPAWithLeafRangeNodes(BitSet curpos) { }

	// RVA: 0x1602CA0 Offset: 0x1602CA0 VA: 0x1602CA0
	private BitSet GetApplicableMinMaxFollowPos(BitSet curpos, BitSet posWithRangeTerminals, BitSet[] minmaxFollowPos) { }

	// RVA: 0x160309C Offset: 0x160309C VA: 0x160309C
	private void CheckUniqueParticleAttribution(BitSet firstpos, BitSet[] followpos) { }

	// RVA: 0x16036A8 Offset: 0x16036A8 VA: 0x16036A8
	private void CheckUniqueParticleAttribution(BitSet curpos) { }

	// RVA: 0x1603130 Offset: 0x1603130 VA: 0x1603130
	private int[][] BuildTransitionTable(BitSet firstpos, BitSet[] followpos, int endMarkerPos) { }
}

// Namespace: System.Xml.Schema
