// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 550321-550709

public abstract class JSONNode // TypeDefIndex: 10897
{
	// Fields
	public static bool forceASCII; // 0x0
	public static bool longAsString; // 0x1
	[ThreadStaticAttribute] // RVA: 0xE483C0 Offset: 0xE483C0 VA: 0xE483C0
	private static StringBuilder m_EscapeBuilder; // 0x80000000
	public static JSONContainerType VectorContainerType; // 0x4
	public static JSONContainerType QuaternionContainerType; // 0x8
	public static JSONContainerType RectContainerType; // 0xC

	// Properties
	public abstract JSONNodeType Tag { get; }
	public virtual JSONNode Item { get; set; }
	public virtual JSONNode Item { get; set; }
	public virtual string Value { get; set; }
	public virtual int Count { get; }
	public virtual bool IsNumber { get; }
	public virtual bool IsString { get; }
	public virtual bool IsBoolean { get; }
	public virtual bool IsNull { get; }
	public virtual bool IsArray { get; }
	public virtual bool IsObject { get; }
	public virtual bool Inline { get; set; }
	public virtual IEnumerable<JSONNode> Children { get; }
	public IEnumerable<JSONNode> DeepChildren { get; }
	public IEnumerable<KeyValuePair<string, JSONNode>> Linq { get; }
	public JSONNode.KeyEnumerator Keys { get; }
	public JSONNode.ValueEnumerator Values { get; }
	public virtual double AsDouble { get; set; }
	public virtual int AsInt { get; set; }
	public virtual float AsFloat { get; set; }
	public virtual bool AsBool { get; set; }
	public virtual long AsLong { get; set; }
	public virtual JSONArray AsArray { get; }
	public virtual JSONObject AsObject { get; }
	internal static StringBuilder EscapeBuilder { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract JSONNodeType get_Tag();

	// RVA: 0x13879A4 Offset: 0x13879A4 VA: 0x13879A4 Slot: 5
	public virtual JSONNode get_Item(int aIndex) { }

	// RVA: 0x13879AC Offset: 0x13879AC VA: 0x13879AC Slot: 6
	public virtual void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x13879B0 Offset: 0x13879B0 VA: 0x13879B0 Slot: 7
	public virtual JSONNode get_Item(string aKey) { }

	// RVA: 0x13879B8 Offset: 0x13879B8 VA: 0x13879B8 Slot: 8
	public virtual void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x13879BC Offset: 0x13879BC VA: 0x13879BC Slot: 9
	public virtual string get_Value() { }

	// RVA: 0x1387A04 Offset: 0x1387A04 VA: 0x1387A04 Slot: 10
	public virtual void set_Value(string value) { }

	// RVA: 0x1387A08 Offset: 0x1387A08 VA: 0x1387A08 Slot: 11
	public virtual int get_Count() { }

	// RVA: 0x1387A10 Offset: 0x1387A10 VA: 0x1387A10 Slot: 12
	public virtual bool get_IsNumber() { }

	// RVA: 0x1387A18 Offset: 0x1387A18 VA: 0x1387A18 Slot: 13
	public virtual bool get_IsString() { }

	// RVA: 0x1387A20 Offset: 0x1387A20 VA: 0x1387A20 Slot: 14
	public virtual bool get_IsBoolean() { }

	// RVA: 0x1387A28 Offset: 0x1387A28 VA: 0x1387A28 Slot: 15
	public virtual bool get_IsNull() { }

	// RVA: 0x1387A30 Offset: 0x1387A30 VA: 0x1387A30 Slot: 16
	public virtual bool get_IsArray() { }

	// RVA: 0x1387A38 Offset: 0x1387A38 VA: 0x1387A38 Slot: 17
	public virtual bool get_IsObject() { }

	// RVA: 0x1387A40 Offset: 0x1387A40 VA: 0x1387A40 Slot: 18
	public virtual bool get_Inline() { }

	// RVA: 0x1387A48 Offset: 0x1387A48 VA: 0x1387A48 Slot: 19
	public virtual void set_Inline(bool value) { }

	// RVA: 0x1387A4C Offset: 0x1387A4C VA: 0x1387A4C Slot: 20
	public virtual void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1387A50 Offset: 0x1387A50 VA: 0x1387A50 Slot: 21
	public virtual void Add(JSONNode aItem) { }

	// RVA: 0x1387ABC Offset: 0x1387ABC VA: 0x1387ABC Slot: 22
	public virtual JSONNode Remove(string aKey) { }

	// RVA: 0x1387AC4 Offset: 0x1387AC4 VA: 0x1387AC4 Slot: 23
	public virtual JSONNode Remove(int aIndex) { }

	// RVA: 0x1387ACC Offset: 0x1387ACC VA: 0x1387ACC Slot: 24
	public virtual JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachineAttribute] // RVA: 0xE62458 Offset: 0xE62458 VA: 0xE62458
	// RVA: 0x1387AD4 Offset: 0x1387AD4 VA: 0x1387AD4 Slot: 25
	public virtual IEnumerable<JSONNode> get_Children() { }

	[IteratorStateMachineAttribute] // RVA: 0xE624BC Offset: 0xE624BC VA: 0xE624BC
	// RVA: 0x1387B7C Offset: 0x1387B7C VA: 0x1387B7C
	public IEnumerable<JSONNode> get_DeepChildren() { }

	// RVA: 0x1387C34 Offset: 0x1387C34 VA: 0x1387C34 Slot: 3
	public override string ToString() { }

	// RVA: 0x1387CC8 Offset: 0x1387CC8 VA: 0x1387CC8 Slot: 26
	public virtual string ToString(int aIndent) { }

	// RVA: -1 Offset: -1 Slot: 27
	internal abstract void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode);

	// RVA: -1 Offset: -1 Slot: 28
	public abstract JSONNode.Enumerator GetEnumerator();

	// RVA: 0x1387D68 Offset: 0x1387D68 VA: 0x1387D68
	public IEnumerable<KeyValuePair<string, JSONNode>> get_Linq() { }

	// RVA: 0x1387E8C Offset: 0x1387E8C VA: 0x1387E8C
	public JSONNode.KeyEnumerator get_Keys() { }

	// RVA: 0x1387ED4 Offset: 0x1387ED4 VA: 0x1387ED4
	public JSONNode.ValueEnumerator get_Values() { }

	// RVA: 0x1387F1C Offset: 0x1387F1C VA: 0x1387F1C Slot: 29
	public virtual double get_AsDouble() { }

	// RVA: 0x1387FF8 Offset: 0x1387FF8 VA: 0x1387FF8 Slot: 30
	public virtual void set_AsDouble(double value) { }

	// RVA: 0x1388090 Offset: 0x1388090 VA: 0x1388090 Slot: 31
	public virtual int get_AsInt() { }

	// RVA: 0x13880B4 Offset: 0x13880B4 VA: 0x13880B4 Slot: 32
	public virtual void set_AsInt(int value) { }

	// RVA: 0x13880CC Offset: 0x13880CC VA: 0x13880CC Slot: 33
	public virtual float get_AsFloat() { }

	// RVA: 0x13880F0 Offset: 0x13880F0 VA: 0x13880F0 Slot: 34
	public virtual void set_AsFloat(float value) { }

	// RVA: 0x1388104 Offset: 0x1388104 VA: 0x1388104 Slot: 35
	public virtual bool get_AsBool() { }

	// RVA: 0x13881CC Offset: 0x13881CC VA: 0x13881CC Slot: 36
	public virtual void set_AsBool(bool value) { }

	// RVA: 0x1388248 Offset: 0x1388248 VA: 0x1388248 Slot: 37
	public virtual long get_AsLong() { }

	// RVA: 0x1388288 Offset: 0x1388288 VA: 0x1388288 Slot: 38
	public virtual void set_AsLong(long value) { }

	// RVA: 0x13882C8 Offset: 0x13882C8 VA: 0x13882C8 Slot: 39
	public virtual JSONArray get_AsArray() { }

	// RVA: 0x1388348 Offset: 0x1388348 VA: 0x1388348 Slot: 40
	public virtual JSONObject get_AsObject() { }

	// RVA: 0x13883C8 Offset: 0x13883C8 VA: 0x13883C8
	public static JSONNode op_Implicit(string s) { }

	// RVA: 0x1388428 Offset: 0x1388428 VA: 0x1388428
	public static string op_Implicit(JSONNode d) { }

	// RVA: 0x13884BC Offset: 0x13884BC VA: 0x13884BC
	public static JSONNode op_Implicit(double n) { }

	// RVA: 0x1388524 Offset: 0x1388524 VA: 0x1388524
	public static double op_Implicit(JSONNode d) { }

	// RVA: 0x13885BC Offset: 0x13885BC VA: 0x13885BC
	public static JSONNode op_Implicit(float n) { }

	// RVA: 0x1388624 Offset: 0x1388624 VA: 0x1388624
	public static float op_Implicit(JSONNode d) { }

	// RVA: 0x13886BC Offset: 0x13886BC VA: 0x13886BC
	public static JSONNode op_Implicit(int n) { }

	// RVA: 0x138871C Offset: 0x138871C VA: 0x138871C
	public static int op_Implicit(JSONNode d) { }

	// RVA: 0x13887B4 Offset: 0x13887B4 VA: 0x13887B4
	public static JSONNode op_Implicit(long n) { }

	// RVA: 0x1388884 Offset: 0x1388884 VA: 0x1388884
	public static long op_Implicit(JSONNode d) { }

	// RVA: 0x138891C Offset: 0x138891C VA: 0x138891C
	public static JSONNode op_Implicit(bool b) { }

	// RVA: 0x138897C Offset: 0x138897C VA: 0x138897C
	public static bool op_Implicit(JSONNode d) { }

	// RVA: 0x1388A14 Offset: 0x1388A14 VA: 0x1388A14
	public static JSONNode op_Implicit(KeyValuePair<string, JSONNode> aKeyValue) { }

	// RVA: 0x1385DC0 Offset: 0x1385DC0 VA: 0x1385DC0
	public static bool op_Equality(JSONNode a, object b) { }

	// RVA: 0x1388A58 Offset: 0x1388A58 VA: 0x1388A58
	public static bool op_Inequality(JSONNode a, object b) { }

	// RVA: 0x1388AD8 Offset: 0x1388AD8 VA: 0x1388AD8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1388AE4 Offset: 0x1388AE4 VA: 0x1388AE4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1388AEC Offset: 0x1388AEC VA: 0x1388AEC
	internal static StringBuilder get_EscapeBuilder() { }

	// RVA: 0x1388BBC Offset: 0x1388BBC VA: 0x1388BBC
	internal static string Escape(string aText) { }

	// RVA: 0x1388E5C Offset: 0x1388E5C VA: 0x1388E5C
	private static JSONNode ParseElement(string token, bool quoted) { }

	// RVA: 0x1385440 Offset: 0x1385440 VA: 0x1385440
	public static JSONNode Parse(string aJSON) { }

	// RVA: -1 Offset: -1 Slot: 41
	public abstract void SerializeBinary(BinaryWriter aWriter);

	// RVA: 0x1389060 Offset: 0x1389060 VA: 0x1389060
	public void SaveToBinaryStream(Stream aData) { }

	// RVA: 0x13890E0 Offset: 0x13890E0 VA: 0x13890E0
	public void SaveToCompressedStream(Stream aData) { }

	// RVA: 0x138914C Offset: 0x138914C VA: 0x138914C
	public void SaveToCompressedFile(string aFileName) { }

	// RVA: 0x13891B8 Offset: 0x13891B8 VA: 0x13891B8
	public string SaveToCompressedBase64() { }

	// RVA: 0x1389224 Offset: 0x1389224 VA: 0x1389224
	public void SaveToBinaryFile(string aFileName) { }

	// RVA: 0x1389378 Offset: 0x1389378 VA: 0x1389378
	public string SaveToBinaryBase64() { }

	// RVA: 0x13894FC Offset: 0x13894FC VA: 0x13894FC
	public static JSONNode DeserializeBinary(BinaryReader aReader) { }

	// RVA: 0x1389820 Offset: 0x1389820 VA: 0x1389820
	public static JSONNode LoadFromCompressedFile(string aFileName) { }

	// RVA: 0x138988C Offset: 0x138988C VA: 0x138988C
	public static JSONNode LoadFromCompressedStream(Stream aData) { }

	// RVA: 0x13898F8 Offset: 0x13898F8 VA: 0x13898F8
	public static JSONNode LoadFromCompressedBase64(string aBase64) { }

	// RVA: 0x1389964 Offset: 0x1389964 VA: 0x1389964
	public static JSONNode LoadFromBinaryStream(Stream aData) { }

	// RVA: 0x1389AA4 Offset: 0x1389AA4 VA: 0x1389AA4
	public static JSONNode LoadFromBinaryFile(string aFileName) { }

	// RVA: 0x1389BD8 Offset: 0x1389BD8 VA: 0x1389BD8
	public static JSONNode LoadFromBinaryBase64(string aBase64) { }

	// RVA: 0x1389CAC Offset: 0x1389CAC VA: 0x1389CAC
	private static JSONNode GetContainer(JSONContainerType aType) { }

	// RVA: 0x1389D28 Offset: 0x1389D28 VA: 0x1389D28
	public static JSONNode op_Implicit(Vector2 aVec) { }

	// RVA: 0x1389F08 Offset: 0x1389F08 VA: 0x1389F08
	public static JSONNode op_Implicit(Vector3 aVec) { }

	// RVA: 0x138A16C Offset: 0x138A16C VA: 0x138A16C
	public static JSONNode op_Implicit(Vector4 aVec) { }

	// RVA: 0x138A444 Offset: 0x138A444 VA: 0x138A444
	public static JSONNode op_Implicit(Quaternion aRot) { }

	// RVA: 0x138A71C Offset: 0x138A71C VA: 0x138A71C
	public static JSONNode op_Implicit(Rect aRect) { }

	// RVA: 0x138AA50 Offset: 0x138AA50 VA: 0x138AA50
	public static JSONNode op_Implicit(RectOffset aRect) { }

	// RVA: 0x138AD7C Offset: 0x138AD7C VA: 0x138AD7C
	public static Vector2 op_Implicit(JSONNode aNode) { }

	// RVA: 0x138ADFC Offset: 0x138ADFC VA: 0x138ADFC
	public static Vector3 op_Implicit(JSONNode aNode) { }

	// RVA: 0x138AE7C Offset: 0x138AE7C VA: 0x138AE7C
	public static Vector4 op_Implicit(JSONNode aNode) { }

	// RVA: 0x138AEFC Offset: 0x138AEFC VA: 0x138AEFC
	public static Quaternion op_Implicit(JSONNode aNode) { }

	// RVA: 0x138AF7C Offset: 0x138AF7C VA: 0x138AF7C
	public static Rect op_Implicit(JSONNode aNode) { }

	// RVA: 0x138AFB4 Offset: 0x138AFB4 VA: 0x138AFB4
	public static RectOffset op_Implicit(JSONNode aNode) { }

	// RVA: 0x138B02C Offset: 0x138B02C VA: 0x138B02C
	public static List<object> op_Implicit(JSONNode v) { }

	// RVA: 0x138B08C Offset: 0x138B08C VA: 0x138B08C
	public Vector2 ReadVector2(Vector2 aDefault) { }

	// RVA: 0x138B1E8 Offset: 0x138B1E8 VA: 0x138B1E8
	public Vector2 ReadVector2(string aXName, string aYName) { }

	// RVA: 0x138AD90 Offset: 0x138AD90 VA: 0x138AD90
	public Vector2 ReadVector2() { }

	// RVA: 0x1389DCC Offset: 0x1389DCC VA: 0x1389DCC
	public JSONNode WriteVector2(Vector2 aVec, string aXName = "x", string aYName = "y") { }

	// RVA: 0x138B2FC Offset: 0x138B2FC VA: 0x138B2FC
	public Vector3 ReadVector3(Vector3 aDefault) { }

	// RVA: 0x138B4D4 Offset: 0x138B4D4 VA: 0x138B4D4
	public Vector3 ReadVector3(string aXName, string aYName, string aZName) { }

	// RVA: 0x138AE10 Offset: 0x138AE10 VA: 0x138AE10
	public Vector3 ReadVector3() { }

	// RVA: 0x1389FC8 Offset: 0x1389FC8 VA: 0x1389FC8
	public JSONNode WriteVector3(Vector3 aVec, string aXName = "x", string aYName = "y", string aZName = "z") { }

	// RVA: 0x138B638 Offset: 0x138B638 VA: 0x138B638
	public Vector4 ReadVector4(Vector4 aDefault) { }

	// RVA: 0x138AE90 Offset: 0x138AE90 VA: 0x138AE90
	public Vector4 ReadVector4() { }

	// RVA: 0x138A210 Offset: 0x138A210 VA: 0x138A210
	public JSONNode WriteVector4(Vector4 aVec) { }

	// RVA: 0x138B874 Offset: 0x138B874 VA: 0x138B874
	public Quaternion ReadQuaternion(Quaternion aDefault) { }

	// RVA: 0x138AF10 Offset: 0x138AF10 VA: 0x138AF10
	public Quaternion ReadQuaternion() { }

	// RVA: 0x138A4E8 Offset: 0x138A4E8 VA: 0x138A4E8
	public JSONNode WriteQuaternion(Quaternion aRot) { }

	// RVA: 0x138BAB0 Offset: 0x138BAB0 VA: 0x138BAB0
	public Rect ReadRect(Rect aDefault) { }

	// RVA: 0x138AFA0 Offset: 0x138AFA0 VA: 0x138AFA0
	public Rect ReadRect() { }

	// RVA: 0x138A7C0 Offset: 0x138A7C0 VA: 0x138A7C0
	public JSONNode WriteRect(Rect aRect) { }

	// RVA: 0x138BCEC Offset: 0x138BCEC VA: 0x138BCEC
	public RectOffset ReadRectOffset(RectOffset aDefault) { }

	// RVA: 0x138AFC8 Offset: 0x138AFC8 VA: 0x138AFC8
	public RectOffset ReadRectOffset() { }

	// RVA: 0x138AACC Offset: 0x138AACC VA: 0x138AACC
	public JSONNode WriteRectOffset(RectOffset aRect) { }

	// RVA: 0x138BF44 Offset: 0x138BF44 VA: 0x138BF44
	public Matrix4x4 ReadMatrix() { }

	// RVA: 0x138C054 Offset: 0x138C054 VA: 0x138C054
	public JSONNode WriteMatrix(Matrix4x4 aMatrix) { }

	// RVA: 0x13866DC Offset: 0x13866DC VA: 0x13866DC
	protected void .ctor() { }

	// RVA: 0x138C104 Offset: 0x138C104 VA: 0x138C104
	private static void .cctor() { }
}

// Namespace: 
