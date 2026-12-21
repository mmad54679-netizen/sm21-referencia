// namespace: LipingShare.LCLib.Asn1Processor
// kind: class
// source: dump.cs lines 353644-353768

internal class Asn1Node // TypeDefIndex: 6088
{
	// Fields
	private byte tag; // 0x10
	private long dataOffset; // 0x18
	private long dataLength; // 0x20
	private long lengthFieldBytes; // 0x28
	private byte[] data; // 0x30
	private ArrayList childNodeList; // 0x38
	private byte unusedBits; // 0x40
	private long deepness; // 0x48
	private string path; // 0x50
	private Asn1Node parentNode; // 0x58
	private bool requireRecalculatePar; // 0x60
	private bool isIndefiniteLength; // 0x61
	private bool parseEncapsulatedData; // 0x62

	// Properties
	public byte Tag { get; }
	public byte MaskedTag { get; }
	public long ChildNodeCount { get; }
	public string TagName { get; }
	public Asn1Node ParentNode { get; }
	public long DataLength { get; }
	public byte[] Data { get; }
	public long Deepness { get; }
	protected bool RequireRecalculatePar { set; }

	// Methods

	// RVA: 0x2B59D58 Offset: 0x2B59D58 VA: 0x2B59D58
	private void .ctor(Asn1Node parentNode, long dataOffset) { }

	// RVA: 0x2B59DF4 Offset: 0x2B59DF4 VA: 0x2B59DF4
	private void Init() { }

	// RVA: 0x2B59E88 Offset: 0x2B59E88 VA: 0x2B59E88
	private string GetHexPrintingStr(Asn1Node startNode, string baseLine, string lStr, int lineLen) { }

	// RVA: 0x2B5A57C Offset: 0x2B5A57C VA: 0x2B5A57C
	private string FormatLineString(string lStr, int indent, int lineLen, string msg) { }

	// RVA: 0x2B5A2EC Offset: 0x2B5A2EC VA: 0x2B5A2EC
	private string FormatLineHexString(string lStr, int indent, int lineLen, string msg) { }

	// RVA: 0x2B5A954 Offset: 0x2B5A954 VA: 0x2B5A954
	public void .ctor() { }

	// RVA: 0x2B5A9C8 Offset: 0x2B5A9C8 VA: 0x2B5A9C8 Slot: 4
	public byte get_Tag() { }

	// RVA: 0x2B5A9D0 Offset: 0x2B5A9D0 VA: 0x2B5A9D0 Slot: 5
	public byte get_MaskedTag() { }

	// RVA: 0x2B5A9DC Offset: 0x2B5A9DC VA: 0x2B5A9DC Slot: 6
	public bool LoadData(Stream xdata) { }

	// RVA: 0x2B5AB78 Offset: 0x2B5AB78 VA: 0x2B5AB78 Slot: 7
	public bool SaveData(Stream xdata) { }

	// RVA: 0x2B5AEFC Offset: 0x2B5AEFC VA: 0x2B5AEFC Slot: 8
	public void ClearAll() { }

	// RVA: 0x2B5AFF0 Offset: 0x2B5AFF0 VA: 0x2B5AFF0 Slot: 9
	public void AddChild(Asn1Node xdata) { }

	// RVA: 0x2B5ACB4 Offset: 0x2B5ACB4 VA: 0x2B5ACB4 Slot: 10
	public long get_ChildNodeCount() { }

	// RVA: 0x2B5AE30 Offset: 0x2B5AE30 VA: 0x2B5AE30 Slot: 11
	public Asn1Node GetChildNode(int index) { }

	// RVA: 0x2B5B02C Offset: 0x2B5B02C VA: 0x2B5B02C Slot: 12
	public string get_TagName() { }

	// RVA: 0x2B5B318 Offset: 0x2B5B318 VA: 0x2B5B318 Slot: 13
	public Asn1Node get_ParentNode() { }

	// RVA: 0x2B5B320 Offset: 0x2B5B320 VA: 0x2B5B320 Slot: 14
	public string GetText(Asn1Node startNode, int lineLen) { }

	// RVA: 0x2B5C6F8 Offset: 0x2B5C6F8 VA: 0x2B5C6F8 Slot: 15
	public string GetDataStr(bool pureHexMode) { }

	// RVA: 0x2B5CADC Offset: 0x2B5CADC VA: 0x2B5CADC Slot: 16
	public long get_DataLength() { }

	// RVA: 0x2B5CAE4 Offset: 0x2B5CAE4 VA: 0x2B5CAE4 Slot: 17
	public byte[] get_Data() { }

	// RVA: 0x2B5CC58 Offset: 0x2B5CC58 VA: 0x2B5CC58 Slot: 18
	public long get_Deepness() { }

	// RVA: 0x2B5CC60 Offset: 0x2B5CC60 VA: 0x2B5CC60
	protected void set_RequireRecalculatePar(bool value) { }

	// RVA: 0x2B5AB20 Offset: 0x2B5AB20 VA: 0x2B5AB20
	protected void RecalculateTreePar() { }

	// RVA: 0x2B5CC6C Offset: 0x2B5CC6C VA: 0x2B5CC6C
	protected static long ResetBranchDataLength(Asn1Node node) { }

	// RVA: 0x2B5CE74 Offset: 0x2B5CE74 VA: 0x2B5CE74
	protected static void ResetDataLengthFieldWidth(Asn1Node node) { }

	// RVA: 0x2B5CD44 Offset: 0x2B5CD44 VA: 0x2B5CD44
	protected void ResetChildNodePar(Asn1Node xNode, long subOffset) { }

	// RVA: 0x2B5C5E4 Offset: 0x2B5C5E4 VA: 0x2B5C5E4
	protected string GetListStr(Asn1Node startNode, int lineLen) { }

	// RVA: 0x2B5A0C0 Offset: 0x2B5A0C0 VA: 0x2B5A0C0
	protected string GetIndentStr(Asn1Node startNode) { }

	// RVA: 0x2B5CF38 Offset: 0x2B5CF38 VA: 0x2B5CF38
	protected bool GeneralDecode(Stream xdata) { }

	// RVA: 0x2B5D1DC Offset: 0x2B5D1DC VA: 0x2B5D1DC
	protected bool ListDecode(Stream xdata) { }

	// RVA: 0x2B5AA50 Offset: 0x2B5AA50 VA: 0x2B5AA50
	protected bool InternalLoadData(Stream xdata) { }
}

// Namespace: LipingShare.LCLib.Asn1Processor
