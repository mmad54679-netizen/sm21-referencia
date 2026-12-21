// namespace: (global)
// kind: class
// source: dump.cs lines 416479-417844

public class ES2Reader : IDisposable // TypeDefIndex: 7705
{
	// Fields
	[EditorBrowsableAttribute] // RVA: 0xE2BE44 Offset: 0xE2BE44 VA: 0xE2BE44
	public ES2Stream stream; // 0x10
	public ES2Settings settings; // 0x18
	[EditorBrowsableAttribute] // RVA: 0xE2BE58 Offset: 0xE2BE58 VA: 0xE2BE58
	private ES2CachedFile cachedFile; // 0x20
	[EditorBrowsableAttribute] // RVA: 0xE2BE6C Offset: 0xE2BE6C VA: 0xE2BE6C
	public ES2Tag currentTag; // 0x28
	public BinaryReader reader; // 0x50

	// Properties
	public int Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T Read<T>(ES2Type es2type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193EA7C Offset: 0x193EA7C VA: 0x193EA7C
	|-ES2Reader.Read<ButtonInfo>
	|
	|-RVA: 0x193EC10 Offset: 0x193EC10 VA: 0x193EC10
	|-ES2Reader.Read<CompStatsInfo>
	|
	|-RVA: 0x193EDA0 Offset: 0x193EDA0 VA: 0x193EDA0
	|-ES2Reader.Read<CupTeamsInfo>
	|
	|-RVA: 0x193F004 Offset: 0x193F004 VA: 0x193F004
	|-ES2Reader.Read<bool>
	|
	|-RVA: 0x193F26C Offset: 0x193F26C VA: 0x193F26C
	|-ES2Reader.Read<byte>
	|
	|-RVA: 0x193F4CC Offset: 0x193F4CC VA: 0x193F4CC
	|-ES2Reader.Read<DateTime>
	|
	|-RVA: 0x193F72C Offset: 0x193F72C VA: 0x193F72C
	|-ES2Reader.Read<double>
	|
	|-RVA: 0x193F98C Offset: 0x193F98C VA: 0x193F98C
	|-ES2Reader.Read<short>
	|
	|-RVA: 0x193FBEC Offset: 0x193FBEC VA: 0x193FBEC
	|-ES2Reader.Read<int>
	|
	|-RVA: 0x193FE4C Offset: 0x193FE4C VA: 0x193FE4C
	|-ES2Reader.Read<Int32Enum>
	|
	|-RVA: 0x19400AC Offset: 0x19400AC VA: 0x19400AC
	|-ES2Reader.Read<long>
	|
	|-RVA: 0x194030C Offset: 0x194030C VA: 0x194030C
	|-ES2Reader.Read<object>
	|
	|-RVA: 0x1940650 Offset: 0x1940650 VA: 0x1940650
	|-ES2Reader.Read<sbyte>
	|
	|-RVA: 0x19408B0 Offset: 0x19408B0 VA: 0x19408B0
	|-ES2Reader.Read<float>
	|
	|-RVA: 0x1940B10 Offset: 0x1940B10 VA: 0x1940B10
	|-ES2Reader.Read<ushort>
	|
	|-RVA: 0x1940CA0 Offset: 0x1940CA0 VA: 0x1940CA0
	|-ES2Reader.Read<BoneWeight>
	|
	|-RVA: 0x1940F40 Offset: 0x1940F40 VA: 0x1940F40
	|-ES2Reader.Read<Bounds>
	|
	|-RVA: 0x19410F8 Offset: 0x19410F8 VA: 0x19410F8
	|-ES2Reader.Read<Color32>
	|
	|-RVA: 0x1941354 Offset: 0x1941354 VA: 0x1941354
	|-ES2Reader.Read<Color>
	|
	|-RVA: 0x19414EC Offset: 0x19414EC VA: 0x19414EC
	|-ES2Reader.Read<GradientAlphaKey>
	|
	|-RVA: 0x1941678 Offset: 0x1941678 VA: 0x1941678
	|-ES2Reader.Read<GradientColorKey>
	|
	|-RVA: 0x1941830 Offset: 0x1941830 VA: 0x1941830
	|-ES2Reader.Read<Matrix4x4>
	|
	|-RVA: 0x1941ABC Offset: 0x1941ABC VA: 0x1941ABC
	|-ES2Reader.Read<Quaternion>
	|
	|-RVA: 0x1941E18 Offset: 0x1941E18 VA: 0x1941E18
	|-ES2Reader.Read<Rect>
	|
	|-RVA: 0x1942080 Offset: 0x1942080 VA: 0x1942080
	|-ES2Reader.Read<Vector2>
	|
	|-RVA: 0x19422DC Offset: 0x19422DC VA: 0x19422DC
	|-ES2Reader.Read<Vector3>
	|
	|-RVA: 0x1942634 Offset: 0x1942634 VA: 0x1942634
	|-ES2Reader.Read<Vector4>
	*/

	// RVA: -1 Offset: -1
	public void Read<T>(ES2Type es2type, T c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1927D04 Offset: 0x1927D04 VA: 0x1927D04
	|-ES2Reader.Read<object>
	*/

	// RVA: -1 Offset: -1
	public T[] ReadArray<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5120C Offset: 0x1F5120C VA: 0x1F5120C
	|-ES2Reader.ReadArray<float>
	|
	|-RVA: 0x1F503A0 Offset: 0x1F503A0 VA: 0x1F503A0
	|-ES2Reader.ReadArray<bool>
	|
	|-RVA: 0x1F50590 Offset: 0x1F50590 VA: 0x1F50590
	|-ES2Reader.ReadArray<byte>
	|
	|-RVA: 0x1F5077C Offset: 0x1F5077C VA: 0x1F5077C
	|-ES2Reader.ReadArray<double>
	|
	|-RVA: 0x1F50968 Offset: 0x1F50968 VA: 0x1F50968
	|-ES2Reader.ReadArray<short>
	|
	|-RVA: 0x1F50B54 Offset: 0x1F50B54 VA: 0x1F50B54
	|-ES2Reader.ReadArray<int>
	|
	|-RVA: 0x1F50D40 Offset: 0x1F50D40 VA: 0x1F50D40
	|-ES2Reader.ReadArray<object>
	|
	|-RVA: 0x1F51020 Offset: 0x1F51020 VA: 0x1F51020
	|-ES2Reader.ReadArray<sbyte>
	|
	|-RVA: 0x1F513F8 Offset: 0x1F513F8 VA: 0x1F513F8
	|-ES2Reader.ReadArray<BoneWeight>
	|
	|-RVA: 0x1F51530 Offset: 0x1F51530 VA: 0x1F51530
	|-ES2Reader.ReadArray<Color32>
	|
	|-RVA: 0x1F5164C Offset: 0x1F5164C VA: 0x1F5164C
	|-ES2Reader.ReadArray<GradientAlphaKey>
	|
	|-RVA: 0x1F5176C Offset: 0x1F5176C VA: 0x1F5176C
	|-ES2Reader.ReadArray<GradientColorKey>
	|
	|-RVA: 0x1F51984 Offset: 0x1F51984 VA: 0x1F51984
	|-ES2Reader.ReadArray<Matrix4x4>
	|
	|-RVA: 0x1F51ACC Offset: 0x1F51ACC VA: 0x1F51ACC
	|-ES2Reader.ReadArray<Vector2>
	|
	|-RVA: 0x1F51BEC Offset: 0x1F51BEC VA: 0x1F51BEC
	|-ES2Reader.ReadArray<Vector3>
	|
	|-RVA: 0x1F51D0C Offset: 0x1F51D0C VA: 0x1F51D0C
	|-ES2Reader.ReadArray<Vector4>
	*/

	// RVA: -1 Offset: -1
	public void ReadArray<T>(ES2Type type, T[] c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928030 Offset: 0x1928030 VA: 0x1928030
	|-ES2Reader.ReadArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,] Read2DArray<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4F1C8 Offset: 0x1F4F1C8 VA: 0x1F4F1C8
	|-ES2Reader.Read2DArray<int>
	|
	|-RVA: 0x1F4F52C Offset: 0x1F4F52C VA: 0x1F4F52C
	|-ES2Reader.Read2DArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,,] Read3DArray<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4E46C Offset: 0x1F4E46C VA: 0x1F4E46C
	|-ES2Reader.Read3DArray<object>
	*/

	// RVA: -1 Offset: -1
	public Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>(ES2Type keyType, ES2Type valueType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DA60C Offset: 0x18DA60C VA: 0x18DA60C
	|-ES2Reader.ReadDictionary<CompStatsInfo, object>
	|
	|-RVA: 0x18DA86C Offset: 0x18DA86C VA: 0x18DA86C
	|-ES2Reader.ReadDictionary<byte, bool>
	|
	|-RVA: 0x18DAACC Offset: 0x18DAACC VA: 0x18DAACC
	|-ES2Reader.ReadDictionary<byte, byte>
	|
	|-RVA: 0x18DAD2C Offset: 0x18DAD2C VA: 0x18DAD2C
	|-ES2Reader.ReadDictionary<byte, object>
	|
	|-RVA: 0x18DAF8C Offset: 0x18DAF8C VA: 0x18DAF8C
	|-ES2Reader.ReadDictionary<short, double>
	|
	|-RVA: 0x18DB1E8 Offset: 0x18DB1E8 VA: 0x18DB1E8
	|-ES2Reader.ReadDictionary<short, short>
	|
	|-RVA: 0x18DB448 Offset: 0x18DB448 VA: 0x18DB448
	|-ES2Reader.ReadDictionary<short, object>
	|
	|-RVA: 0x18DB6A8 Offset: 0x18DB6A8 VA: 0x18DB6A8
	|-ES2Reader.ReadDictionary<int, DateTime>
	|
	|-RVA: 0x18DB908 Offset: 0x18DB908 VA: 0x18DB908
	|-ES2Reader.ReadDictionary<int, double>
	|
	|-RVA: 0x18DBB64 Offset: 0x18DBB64 VA: 0x18DBB64
	|-ES2Reader.ReadDictionary<int, short>
	|
	|-RVA: 0x18DBDC4 Offset: 0x18DBDC4 VA: 0x18DBDC4
	|-ES2Reader.ReadDictionary<int, int>
	|
	|-RVA: 0x18DC024 Offset: 0x18DC024 VA: 0x18DC024
	|-ES2Reader.ReadDictionary<int, object>
	|
	|-RVA: 0x18DC284 Offset: 0x18DC284 VA: 0x18DC284
	|-ES2Reader.ReadDictionary<int, float>
	|
	|-RVA: 0x18DC4E0 Offset: 0x18DC4E0 VA: 0x18DC4E0
	|-ES2Reader.ReadDictionary<object, short>
	|
	|-RVA: 0x18DC740 Offset: 0x18DC740 VA: 0x18DC740
	|-ES2Reader.ReadDictionary<object, object>
	*/

	// RVA: -1 Offset: -1
	public List<T> ReadList<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x13449A8 Offset: 0x13449A8 VA: 0x13449A8
	|-ES2Reader.ReadList<ButtonInfo>
	|
	|-RVA: 0x1344BA8 Offset: 0x1344BA8 VA: 0x1344BA8
	|-ES2Reader.ReadList<CupTeamsInfo>
	|
	|-RVA: 0x1344DAC Offset: 0x1344DAC VA: 0x1344DAC
	|-ES2Reader.ReadList<byte>
	|
	|-RVA: 0x1344FA0 Offset: 0x1344FA0 VA: 0x1344FA0
	|-ES2Reader.ReadList<DateTime>
	|
	|-RVA: 0x1345194 Offset: 0x1345194 VA: 0x1345194
	|-ES2Reader.ReadList<short>
	|
	|-RVA: 0x1345388 Offset: 0x1345388 VA: 0x1345388
	|-ES2Reader.ReadList<int>
	|
	|-RVA: 0x1C908B4 Offset: 0x1C908B4 VA: 0x1C908B4
	|-ES2Reader.ReadList<Int32Enum>
	|
	|-RVA: 0x1C90AA8 Offset: 0x1C90AA8 VA: 0x1C90AA8
	|-ES2Reader.ReadList<object>
	|
	|-RVA: 0x1C90D90 Offset: 0x1C90D90 VA: 0x1C90D90
	|-ES2Reader.ReadList<sbyte>
	*/

	// RVA: -1 Offset: -1
	public void ReadList<T>(ES2Type type, List<T> c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192869C Offset: 0x192869C VA: 0x192869C
	|-ES2Reader.ReadList<object>
	*/

	// RVA: -1 Offset: -1
	public HashSet<T> ReadHashSet<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DE684 Offset: 0x18DE684 VA: 0x18DE684
	|-ES2Reader.ReadHashSet<object>
	*/

	// RVA: -1 Offset: -1
	public Queue<T> ReadQueue<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C927CC Offset: 0x1C927CC VA: 0x1C927CC
	|-ES2Reader.ReadQueue<object>
	*/

	// RVA: -1 Offset: -1
	public Stack<T> ReadStack<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C933C0 Offset: 0x1C933C0 VA: 0x1C933C0
	|-ES2Reader.ReadStack<object>
	*/

	// RVA: 0x2227108 Offset: 0x2227108 VA: 0x2227108
	public Array ReadSystemArray(ES2Type type) { }

	[EditorBrowsableAttribute] // RVA: 0xE34594 Offset: 0xE34594 VA: 0xE34594
	// RVA: 0x22272A8 Offset: 0x22272A8 VA: 0x22272A8
	public ICollection ReadICollection(Type collectionType, ES2Type type) { }

	// RVA: 0x2227458 Offset: 0x2227458 VA: 0x2227458
	public IDictionary ReadIDictionary(Type dictionaryType, ES2Type keyType, ES2Type valueType) { }

	// RVA: -1 Offset: -1
	private T ReadEncrypted<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19427CC Offset: 0x19427CC VA: 0x19427CC
	|-ES2Reader.ReadEncrypted<ButtonInfo>
	|
	|-RVA: 0x194290C Offset: 0x194290C VA: 0x194290C
	|-ES2Reader.ReadEncrypted<CompStatsInfo>
	|
	|-RVA: 0x1942A40 Offset: 0x1942A40 VA: 0x1942A40
	|-ES2Reader.ReadEncrypted<CupTeamsInfo>
	|
	|-RVA: 0x1942B74 Offset: 0x1942B74 VA: 0x1942B74
	|-ES2Reader.ReadEncrypted<bool>
	|
	|-RVA: 0x1942CA8 Offset: 0x1942CA8 VA: 0x1942CA8
	|-ES2Reader.ReadEncrypted<byte>
	|
	|-RVA: 0x1942DDC Offset: 0x1942DDC VA: 0x1942DDC
	|-ES2Reader.ReadEncrypted<DateTime>
	|
	|-RVA: 0x1942F10 Offset: 0x1942F10 VA: 0x1942F10
	|-ES2Reader.ReadEncrypted<double>
	|
	|-RVA: 0x194304C Offset: 0x194304C VA: 0x194304C
	|-ES2Reader.ReadEncrypted<short>
	|
	|-RVA: 0x1943180 Offset: 0x1943180 VA: 0x1943180
	|-ES2Reader.ReadEncrypted<int>
	|
	|-RVA: 0x19432B4 Offset: 0x19432B4 VA: 0x19432B4
	|-ES2Reader.ReadEncrypted<Int32Enum>
	|
	|-RVA: 0x19433E8 Offset: 0x19433E8 VA: 0x19433E8
	|-ES2Reader.ReadEncrypted<long>
	|
	|-RVA: 0x194351C Offset: 0x194351C VA: 0x194351C
	|-ES2Reader.ReadEncrypted<object>
	|
	|-RVA: 0x1943650 Offset: 0x1943650 VA: 0x1943650
	|-ES2Reader.ReadEncrypted<sbyte>
	|
	|-RVA: 0x1943784 Offset: 0x1943784 VA: 0x1943784
	|-ES2Reader.ReadEncrypted<float>
	|
	|-RVA: 0x19438C0 Offset: 0x19438C0 VA: 0x19438C0
	|-ES2Reader.ReadEncrypted<ushort>
	|
	|-RVA: 0x19439F4 Offset: 0x19439F4 VA: 0x19439F4
	|-ES2Reader.ReadEncrypted<BoneWeight>
	|
	|-RVA: 0x1943B4C Offset: 0x1943B4C VA: 0x1943B4C
	|-ES2Reader.ReadEncrypted<Bounds>
	|
	|-RVA: 0x1943CB4 Offset: 0x1943CB4 VA: 0x1943CB4
	|-ES2Reader.ReadEncrypted<Color32>
	|
	|-RVA: 0x1943DE8 Offset: 0x1943DE8 VA: 0x1943DE8
	|-ES2Reader.ReadEncrypted<Color>
	|
	|-RVA: 0x1943F50 Offset: 0x1943F50 VA: 0x1943F50
	|-ES2Reader.ReadEncrypted<GradientAlphaKey>
	|
	|-RVA: 0x1944098 Offset: 0x1944098 VA: 0x1944098
	|-ES2Reader.ReadEncrypted<GradientColorKey>
	|
	|-RVA: 0x1944200 Offset: 0x1944200 VA: 0x1944200
	|-ES2Reader.ReadEncrypted<Matrix4x4>
	|
	|-RVA: 0x194436C Offset: 0x194436C VA: 0x194436C
	|-ES2Reader.ReadEncrypted<Quaternion>
	|
	|-RVA: 0x19444D4 Offset: 0x19444D4 VA: 0x19444D4
	|-ES2Reader.ReadEncrypted<Rect>
	|
	|-RVA: 0x194463C Offset: 0x194463C VA: 0x194463C
	|-ES2Reader.ReadEncrypted<Vector2>
	|
	|-RVA: 0x1944784 Offset: 0x1944784 VA: 0x1944784
	|-ES2Reader.ReadEncrypted<Vector3>
	|
	|-RVA: 0x19448E0 Offset: 0x19448E0 VA: 0x19448E0
	|-ES2Reader.ReadEncrypted<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void ReadEncrypted<T>(ES2Type type, T c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928300 Offset: 0x1928300 VA: 0x1928300
	|-ES2Reader.ReadEncrypted<object>
	*/

	// RVA: -1 Offset: -1
	private T[] ReadEncryptedArray<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F51E30 Offset: 0x1F51E30 VA: 0x1F51E30
	|-ES2Reader.ReadEncryptedArray<bool>
	|
	|-RVA: 0x1F51F64 Offset: 0x1F51F64 VA: 0x1F51F64
	|-ES2Reader.ReadEncryptedArray<byte>
	|
	|-RVA: 0x1F52098 Offset: 0x1F52098 VA: 0x1F52098
	|-ES2Reader.ReadEncryptedArray<double>
	|
	|-RVA: 0x1F521CC Offset: 0x1F521CC VA: 0x1F521CC
	|-ES2Reader.ReadEncryptedArray<short>
	|
	|-RVA: 0x1F52300 Offset: 0x1F52300 VA: 0x1F52300
	|-ES2Reader.ReadEncryptedArray<int>
	|
	|-RVA: 0x1F52434 Offset: 0x1F52434 VA: 0x1F52434
	|-ES2Reader.ReadEncryptedArray<object>
	|
	|-RVA: 0x1F52568 Offset: 0x1F52568 VA: 0x1F52568
	|-ES2Reader.ReadEncryptedArray<sbyte>
	|
	|-RVA: 0x1F5269C Offset: 0x1F5269C VA: 0x1F5269C
	|-ES2Reader.ReadEncryptedArray<float>
	|
	|-RVA: 0x1F527D0 Offset: 0x1F527D0 VA: 0x1F527D0
	|-ES2Reader.ReadEncryptedArray<BoneWeight>
	|
	|-RVA: 0x1F52904 Offset: 0x1F52904 VA: 0x1F52904
	|-ES2Reader.ReadEncryptedArray<Color32>
	|
	|-RVA: 0x1F52A38 Offset: 0x1F52A38 VA: 0x1F52A38
	|-ES2Reader.ReadEncryptedArray<GradientAlphaKey>
	|
	|-RVA: 0x1F52B6C Offset: 0x1F52B6C VA: 0x1F52B6C
	|-ES2Reader.ReadEncryptedArray<GradientColorKey>
	|
	|-RVA: 0x1F52CA0 Offset: 0x1F52CA0 VA: 0x1F52CA0
	|-ES2Reader.ReadEncryptedArray<Matrix4x4>
	|
	|-RVA: 0x1F52DD4 Offset: 0x1F52DD4 VA: 0x1F52DD4
	|-ES2Reader.ReadEncryptedArray<Vector2>
	|
	|-RVA: 0x1F52F08 Offset: 0x1F52F08 VA: 0x1F52F08
	|-ES2Reader.ReadEncryptedArray<Vector3>
	|
	|-RVA: 0x1F5303C Offset: 0x1F5303C VA: 0x1F5303C
	|-ES2Reader.ReadEncryptedArray<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void ReadEncryptedArray<T>(ES2Type type, T[] c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928434 Offset: 0x1928434 VA: 0x1928434
	|-ES2Reader.ReadEncryptedArray<object>
	*/

	// RVA: -1 Offset: -1
	private T[,] ReadEncrypted2DArray<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4F8B4 Offset: 0x1F4F8B4 VA: 0x1F4F8B4
	|-ES2Reader.ReadEncrypted2DArray<int>
	|
	|-RVA: 0x1F4F9E8 Offset: 0x1F4F9E8 VA: 0x1F4F9E8
	|-ES2Reader.ReadEncrypted2DArray<object>
	*/

	// RVA: -1 Offset: -1
	private T[,,] ReadEncrypted3DArray<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4E860 Offset: 0x1F4E860 VA: 0x1F4E860
	|-ES2Reader.ReadEncrypted3DArray<object>
	*/

	// RVA: -1 Offset: -1
	private Dictionary<TKey, TValue> ReadEncryptedDictionary<TKey, TValue>(ES2Type keyType, ES2Type valueType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DC9CC Offset: 0x18DC9CC VA: 0x18DC9CC
	|-ES2Reader.ReadEncryptedDictionary<CompStatsInfo, object>
	|
	|-RVA: 0x18DCB10 Offset: 0x18DCB10 VA: 0x18DCB10
	|-ES2Reader.ReadEncryptedDictionary<byte, bool>
	|
	|-RVA: 0x18DCC54 Offset: 0x18DCC54 VA: 0x18DCC54
	|-ES2Reader.ReadEncryptedDictionary<byte, byte>
	|
	|-RVA: 0x18DCD98 Offset: 0x18DCD98 VA: 0x18DCD98
	|-ES2Reader.ReadEncryptedDictionary<byte, object>
	|
	|-RVA: 0x18DCEDC Offset: 0x18DCEDC VA: 0x18DCEDC
	|-ES2Reader.ReadEncryptedDictionary<short, double>
	|
	|-RVA: 0x18DD020 Offset: 0x18DD020 VA: 0x18DD020
	|-ES2Reader.ReadEncryptedDictionary<short, short>
	|
	|-RVA: 0x18DD164 Offset: 0x18DD164 VA: 0x18DD164
	|-ES2Reader.ReadEncryptedDictionary<short, object>
	|
	|-RVA: 0x18DD2A8 Offset: 0x18DD2A8 VA: 0x18DD2A8
	|-ES2Reader.ReadEncryptedDictionary<int, DateTime>
	|
	|-RVA: 0x18DD3EC Offset: 0x18DD3EC VA: 0x18DD3EC
	|-ES2Reader.ReadEncryptedDictionary<int, double>
	|
	|-RVA: 0x18DD530 Offset: 0x18DD530 VA: 0x18DD530
	|-ES2Reader.ReadEncryptedDictionary<int, short>
	|
	|-RVA: 0x18DD674 Offset: 0x18DD674 VA: 0x18DD674
	|-ES2Reader.ReadEncryptedDictionary<int, int>
	|
	|-RVA: 0x18DD7B8 Offset: 0x18DD7B8 VA: 0x18DD7B8
	|-ES2Reader.ReadEncryptedDictionary<int, object>
	|
	|-RVA: 0x18DD8FC Offset: 0x18DD8FC VA: 0x18DD8FC
	|-ES2Reader.ReadEncryptedDictionary<int, float>
	|
	|-RVA: 0x18DDA40 Offset: 0x18DDA40 VA: 0x18DDA40
	|-ES2Reader.ReadEncryptedDictionary<object, short>
	|
	|-RVA: 0x18DDB84 Offset: 0x18DDB84 VA: 0x18DDB84
	|-ES2Reader.ReadEncryptedDictionary<object, object>
	*/

	// RVA: -1 Offset: -1
	private List<T> ReadEncryptedList<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1343E04 Offset: 0x1343E04 VA: 0x1343E04
	|-ES2Reader.ReadEncryptedList<ButtonInfo>
	|
	|-RVA: 0x1343F38 Offset: 0x1343F38 VA: 0x1343F38
	|-ES2Reader.ReadEncryptedList<CupTeamsInfo>
	|
	|-RVA: 0x134406C Offset: 0x134406C VA: 0x134406C
	|-ES2Reader.ReadEncryptedList<byte>
	|
	|-RVA: 0x13441A0 Offset: 0x13441A0 VA: 0x13441A0
	|-ES2Reader.ReadEncryptedList<DateTime>
	|
	|-RVA: 0x13442D4 Offset: 0x13442D4 VA: 0x13442D4
	|-ES2Reader.ReadEncryptedList<short>
	|
	|-RVA: 0x1344408 Offset: 0x1344408 VA: 0x1344408
	|-ES2Reader.ReadEncryptedList<int>
	|
	|-RVA: 0x134453C Offset: 0x134453C VA: 0x134453C
	|-ES2Reader.ReadEncryptedList<Int32Enum>
	|
	|-RVA: 0x1344670 Offset: 0x1344670 VA: 0x1344670
	|-ES2Reader.ReadEncryptedList<object>
	|
	|-RVA: 0x13447A4 Offset: 0x13447A4 VA: 0x13447A4
	|-ES2Reader.ReadEncryptedList<sbyte>
	*/

	// RVA: -1 Offset: -1
	private void ReadEncryptedList<T>(ES2Type type, List<T> c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928568 Offset: 0x1928568 VA: 0x1928568
	|-ES2Reader.ReadEncryptedList<object>
	*/

	// RVA: -1 Offset: -1
	private HashSet<T> ReadEncryptedHashSet<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DE480 Offset: 0x18DE480 VA: 0x18DE480
	|-ES2Reader.ReadEncryptedHashSet<object>
	*/

	// RVA: -1 Offset: -1
	private Queue<T> ReadEncryptedQueue<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C924A4 Offset: 0x1C924A4 VA: 0x1C924A4
	|-ES2Reader.ReadEncryptedQueue<object>
	*/

	// RVA: -1 Offset: -1
	private Stack<T> ReadEncryptedStack<T>(ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93098 Offset: 0x1C93098 VA: 0x1C93098
	|-ES2Reader.ReadEncryptedStack<object>
	*/

	// RVA: 0x222C560 Offset: 0x222C560 VA: 0x222C560
	private Array ReadEncryptedSystemArray(ES2Type type) { }

	// RVA: 0x222C7DC Offset: 0x222C7DC VA: 0x222C7DC
	private ICollection ReadEncryptedICollection(Type collectionType, ES2Type type) { }

	// RVA: 0x222C9C4 Offset: 0x222C9C4 VA: 0x222C9C4
	private IDictionary ReadEncryptedIDictionary(Type dictionaryType, ES2Type keyType, ES2Type valueType) { }

	// RVA: 0x222CC60 Offset: 0x222CC60 VA: 0x222CC60
	protected void ProcessHeader(ES2Keys.Key expectedCollectionType, ES2Type expectedValue, ES2Type expectedKey, string tag) { }

	// RVA: 0x222D1F0 Offset: 0x222D1F0 VA: 0x222D1F0
	protected void ProcessHeader(ES2Keys.Key expectedCollectionType, ES2Type expectedValue, ES2Type expectedKey) { }

	[EditorBrowsableAttribute] // RVA: 0xE345A8 Offset: 0xE345A8 VA: 0xE345A8
	// RVA: 0x222CF78 Offset: 0x222CF78 VA: 0x222CF78
	public ES2Header ReadHeader() { }

	[EditorBrowsableAttribute] // RVA: 0xE345BC Offset: 0xE345BC VA: 0xE345BC
	// RVA: 0x222D438 Offset: 0x222D438 VA: 0x222D438
	public bool Next() { }

	[EditorBrowsableAttribute] // RVA: 0xE345D0 Offset: 0xE345D0 VA: 0xE345D0
	// RVA: 0x222D5E4 Offset: 0x222D5E4 VA: 0x222D5E4
	public void Skip() { }

	// RVA: 0x222D618 Offset: 0x222D618 VA: 0x222D618
	protected bool WriteBytesBeforeTag(string tag, ES2Writer writer) { }

	// RVA: 0x222D6E8 Offset: 0x222D6E8 VA: 0x222D6E8
	protected bool WriteRemainingBytes(ES2Writer writer) { }

	// RVA: 0x222D81C Offset: 0x222D81C VA: 0x222D81C
	protected bool WriteBytesBeforeTagLowMemory(string tag, ES2Writer writer) { }

	// RVA: 0x222D9E4 Offset: 0x222D9E4 VA: 0x222D9E4
	protected bool WriteRemainingBytesLowMemory(ES2Writer writer) { }

	[EditorBrowsableAttribute] // RVA: 0xE345E4 Offset: 0xE345E4 VA: 0xE345E4
	// RVA: 0x222DBB8 Offset: 0x222DBB8 VA: 0x222DBB8
	public bool RenameTag(string oldTag, string newTag, ES2Writer writer) { }

	// RVA: 0x222DE3C Offset: 0x222DE3C VA: 0x222DE3C
	protected bool DeleteTag(string tag, ES2Writer writer) { }

	// RVA: 0x222DFF8 Offset: 0x222DFF8 VA: 0x222DFF8
	protected void WriteCurrentTag(ES2Writer writer) { }

	[EditorBrowsableAttribute] // RVA: 0xE345F8 Offset: 0xE345F8 VA: 0xE345F8
	// RVA: 0x222E078 Offset: 0x222E078 VA: 0x222E078
	public bool DeleteTags(ICollection<string> tags, ES2Writer writer) { }

	[EditorBrowsableAttribute] // RVA: 0xE3460C Offset: 0xE3460C VA: 0xE3460C
	// RVA: 0x22297B4 Offset: 0x22297B4 VA: 0x22297B4
	public string[] GetTags() { }

	[EditorBrowsableAttribute] // RVA: 0xE34620 Offset: 0xE34620 VA: 0xE34620
	// RVA: 0x222E410 Offset: 0x222E410 VA: 0x222E410
	public byte[] ReadMeshSettings() { }

	// RVA: 0x222E458 Offset: 0x222E458 VA: 0x222E458
	private byte[] GetDecryptedBytes() { }

	// RVA: 0x222CBE8 Offset: 0x222CBE8 VA: 0x222CBE8
	private ES2Reader GetEncryptedReader() { }

	// RVA: 0x222DF1C Offset: 0x222DF1C VA: 0x222DF1C
	public int get_Length() { }

	[EditorBrowsableAttribute] // RVA: 0xE34634 Offset: 0xE34634 VA: 0xE34634
	// RVA: 0x222DF4C Offset: 0x222DF4C VA: 0x222DF4C
	public void Reset() { }

	// RVA: 0x222E5E4 Offset: 0x222E5E4 VA: 0x222E5E4 Slot: 4
	public void Dispose() { }

	[EditorBrowsableAttribute] // RVA: 0xE34648 Offset: 0xE34648 VA: 0xE34648
	// RVA: 0x221EE7C Offset: 0x221EE7C VA: 0x221EE7C
	public void CacheFile() { }

	[EditorBrowsableAttribute] // RVA: 0xE3465C Offset: 0xE3465C VA: 0xE3465C
	// RVA: 0x222CE74 Offset: 0x222CE74 VA: 0x222CE74
	public bool ScanToTag(string tag) { }

	[EditorBrowsableAttribute] // RVA: 0xE34670 Offset: 0xE34670 VA: 0xE34670
	// RVA: 0x222E604 Offset: 0x222E604 VA: 0x222E604
	public bool ScanToTag() { }

	// RVA: 0x2229688 Offset: 0x2229688 VA: 0x2229688
	public bool TagExists(string tag) { }

	[EditorBrowsableAttribute] // RVA: 0xE34684 Offset: 0xE34684 VA: 0xE34684
	// RVA: 0x22293D0 Offset: 0x22293D0 VA: 0x22293D0
	public bool TagExists() { }

	// RVA: 0x221E274 Offset: 0x221E274 VA: 0x221E274
	public byte[] ReadRaw() { }

	// RVA: -1 Offset: -1
	public T Read<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x194023C Offset: 0x194023C VA: 0x194023C
	|-ES2Reader.Read<AchievementsTracker>
	|-ES2Reader.Read<CareerEntryList>
	|-ES2Reader.Read<ChallengeLimitation>
	|-ES2Reader.Read<ClubConfidence>
	|-ES2Reader.Read<ClubMessage>
	|-ES2Reader.Read<ClubObjectivesList>
	|-ES2Reader.Read<ConcernsTriggerClubResults>
	|-ES2Reader.Read<ConcernsTriggerClubStatus>
	|-ES2Reader.Read<ConcernsTriggerColourCode>
	|-ES2Reader.Read<ConcernsTriggerContractWage>
	|-ES2Reader.Read<ConcernsTriggerGameTime>
	|-ES2Reader.Read<ConcernsTriggerPlayerForm>
	|-ES2Reader.Read<ConcernsTriggerSquadStatus>
	|-ES2Reader.Read<ContractInfo>
	|-ES2Reader.Read<Cup>
	|-ES2Reader.Read<FacilityManager>
	|-ES2Reader.Read<FacilityUnlock>
	|-ES2Reader.Read<FirstFixtureDetails>
	|-ES2Reader.Read<Fixture>
	|-ES2Reader.Read<FixtureSetList>
	|-ES2Reader.Read<GameDaysElapsedShort>
	|-ES2Reader.Read<JobApplicationManager>
	|-ES2Reader.Read<LeagueEconomy>
	|-ES2Reader.Read<MainChallenge>
	|-ES2Reader.Read<ManagedClubProfile>
	|-ES2Reader.Read<MatchMessage>
	|-ES2Reader.Read<MessageCup>
	|-ES2Reader.Read<MessageFixture>
	|-ES2Reader.Read<PlayerConcernClubResults>
	|-ES2Reader.Read<PlayerConcernClubStatus>
	|-ES2Reader.Read<PlayerConcernColourCode>
	|-ES2Reader.Read<PlayerConcernContractWage>
	|-ES2Reader.Read<PlayerConcernGameTime>
	|-ES2Reader.Read<PlayerConcernPlayerForm>
	|-ES2Reader.Read<PlayerConcernPlayerFormExtra>
	|-ES2Reader.Read<PlayerConcernSquadStatus>
	|-ES2Reader.Read<PlayerConcernSquadStatusExtra>
	|-ES2Reader.Read<PlayerConcernsManagedClub>
	|-ES2Reader.Read<PlayerConcernsManager>
	|-ES2Reader.Read<PlayerConcernsPromiseManager>
	|-ES2Reader.Read<PlayerConcernsScheduler>
	|-ES2Reader.Read<PlayerHiddenAttributes>
	|-ES2Reader.Read<PlayerMessage>
	|-ES2Reader.Read<PlayerRespawnProfile>
	|-ES2Reader.Read<PlayerTeamCohesion>
	|-ES2Reader.Read<Schedule>
	|-ES2Reader.Read<ScoutSearch>
	|-ES2Reader.Read<Season>
	|-ES2Reader.Read<Sponsor>
	|-ES2Reader.Read<TacticAction>
	|-ES2Reader.Read<TacticInfo>
	|-ES2Reader.Read<TasklistManager>
	|-ES2Reader.Read<TrainingManager>
	|-ES2Reader.Read<TrainingReportSummary>
	|-ES2Reader.Read<Transfers>
	|-ES2Reader.Read<Sprite>
	|-ES2Reader.Read<UsersChallenge>
	|-ES2Reader.Read<YouthManager>
	|-ES2Reader.Read<cInstructions>
	|-ES2Reader.Read<cTactics>
	|-ES2Reader.Read<object>
	|-ES2Reader.Read<string>
	|-ES2Reader.Read<Mesh>
	|-ES2Reader.Read<Texture2D>
	|
	|-RVA: 0x193FD7C Offset: 0x193FD7C VA: 0x193FD7C
	|-ES2Reader.Read<AwardType>
	|-ES2Reader.Read<ChallengeLimitations>
	|-ES2Reader.Read<ChallengeOptional>
	|-ES2Reader.Read<ChallengeOptionalModifier>
	|-ES2Reader.Read<ChallengeSubType>
	|-ES2Reader.Read<ChallengeType>
	|-ES2Reader.Read<ClubObjectiveLength>
	|-ES2Reader.Read<ClubObjectiveSubType>
	|-ES2Reader.Read<ClubObjectiveType>
	|-ES2Reader.Read<ConcernReasonType>
	|-ES2Reader.Read<ContinentalCompStatus>
	|-ES2Reader.Read<ContinentalWinnersQualifyStatus>
	|-ES2Reader.Read<CupTypeID>
	|-ES2Reader.Read<MessageButtonType>
	|-ES2Reader.Read<MessageID>
	|-ES2Reader.Read<MessageSubType>
	|-ES2Reader.Read<PlayerPromise.PlayerPromiseStatus>
	|-ES2Reader.Read<ResponseEffectID>
	|-ES2Reader.Read<Sponsor.PaymentType>
	|-ES2Reader.Read<TaskType>
	|-ES2Reader.Read<Training.TrainingSession>
	|-ES2Reader.Read<Int32Enum>
	|
	|-RVA: 0x193F19C Offset: 0x193F19C VA: 0x193F19C
	|-ES2Reader.Read<byte>
	|
	|-RVA: 0x193F3FC Offset: 0x193F3FC VA: 0x193F3FC
	|-ES2Reader.Read<DateTime>
	|
	|-RVA: 0x193F65C Offset: 0x193F65C VA: 0x193F65C
	|-ES2Reader.Read<double>
	|
	|-RVA: 0x193F8BC Offset: 0x193F8BC VA: 0x193F8BC
	|-ES2Reader.Read<short>
	|
	|-RVA: 0x1940580 Offset: 0x1940580 VA: 0x1940580
	|-ES2Reader.Read<sbyte>
	|
	|-RVA: 0x1940A40 Offset: 0x1940A40 VA: 0x1940A40
	|-ES2Reader.Read<ushort>
	|
	|-RVA: 0x193EF34 Offset: 0x193EF34 VA: 0x193EF34
	|-ES2Reader.Read<bool>
	|
	|-RVA: 0x193FB1C Offset: 0x193FB1C VA: 0x193FB1C
	|-ES2Reader.Read<int>
	|
	|-RVA: 0x193FFDC Offset: 0x193FFDC VA: 0x193FFDC
	|-ES2Reader.Read<long>
	|
	|-RVA: 0x19407E0 Offset: 0x19407E0 VA: 0x19407E0
	|-ES2Reader.Read<float>
	|
	|-RVA: 0x1940E4C Offset: 0x1940E4C VA: 0x1940E4C
	|-ES2Reader.Read<Bounds>
	|
	|-RVA: 0x1941284 Offset: 0x1941284 VA: 0x1941284
	|-ES2Reader.Read<Color>
	|
	|-RVA: 0x19419EC Offset: 0x19419EC VA: 0x19419EC
	|-ES2Reader.Read<Quaternion>
	|
	|-RVA: 0x1941D48 Offset: 0x1941D48 VA: 0x1941D48
	|-ES2Reader.Read<Rect>
	|
	|-RVA: 0x1941FB0 Offset: 0x1941FB0 VA: 0x1941FB0
	|-ES2Reader.Read<Vector2>
	|
	|-RVA: 0x194220C Offset: 0x194220C VA: 0x194220C
	|-ES2Reader.Read<Vector3>
	|
	|-RVA: 0x1942564 Offset: 0x1942564 VA: 0x1942564
	|-ES2Reader.Read<Vector4>
	*/

	// RVA: -1 Offset: -1
	public void Read<T>(T c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1927F58 Offset: 0x1927F58 VA: 0x1927F58
	|-ES2Reader.Read<object>
	|-ES2Reader.Read<Mesh>
	*/

	// RVA: -1 Offset: -1
	public T[] ReadArray<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F50C70 Offset: 0x1F50C70 VA: 0x1F50C70
	|-ES2Reader.ReadArray<FormationPosData>
	|-ES2Reader.ReadArray<ManagedClub>
	|-ES2Reader.ReadArray<MatchBanHistory>
	|-ES2Reader.ReadArray<StadiumPiece>
	|-ES2Reader.ReadArray<string>
	|-ES2Reader.ReadArray<Team>
	|-ES2Reader.ReadArray<object>
	|-ES2Reader.ReadArray<Transform>
	|
	|-RVA: 0x1F502D0 Offset: 0x1F502D0 VA: 0x1F502D0
	|-ES2Reader.ReadArray<bool>
	|
	|-RVA: 0x1F504C0 Offset: 0x1F504C0 VA: 0x1F504C0
	|-ES2Reader.ReadArray<byte>
	|
	|-RVA: 0x1F506AC Offset: 0x1F506AC VA: 0x1F506AC
	|-ES2Reader.ReadArray<double>
	|
	|-RVA: 0x1F50898 Offset: 0x1F50898 VA: 0x1F50898
	|-ES2Reader.ReadArray<short>
	|
	|-RVA: 0x1F50A84 Offset: 0x1F50A84 VA: 0x1F50A84
	|-ES2Reader.ReadArray<int>
	|
	|-RVA: 0x1F50F50 Offset: 0x1F50F50 VA: 0x1F50F50
	|-ES2Reader.ReadArray<sbyte>
	|
	|-RVA: 0x1F5113C Offset: 0x1F5113C VA: 0x1F5113C
	|-ES2Reader.ReadArray<float>
	|
	|-RVA: 0x1F51328 Offset: 0x1F51328 VA: 0x1F51328
	|-ES2Reader.ReadArray<BoneWeight>
	|
	|-RVA: 0x1F518B4 Offset: 0x1F518B4 VA: 0x1F518B4
	|-ES2Reader.ReadArray<Matrix4x4>
	*/

	// RVA: -1 Offset: -1
	public void ReadArray<T>(T[] c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928228 Offset: 0x1928228 VA: 0x1928228
	|-ES2Reader.ReadArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,] Read2DArray<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4F0F8 Offset: 0x1F4F0F8 VA: 0x1F4F0F8
	|-ES2Reader.Read2DArray<int>
	|
	|-RVA: 0x1F4F45C Offset: 0x1F4F45C VA: 0x1F4F45C
	|-ES2Reader.Read2DArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,,] Read3DArray<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4E39C Offset: 0x1F4E39C VA: 0x1F4E39C
	|-ES2Reader.Read3DArray<PlayerNationalityProfile>
	|-ES2Reader.Read3DArray<object>
	*/

	// RVA: -1 Offset: -1
	public Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16B2454 Offset: 0x16B2454 VA: 0x16B2454
	|-ES2Reader.ReadDictionary<CompStatsInfo, CompetitionStatsContainer>
	|-ES2Reader.ReadDictionary<CompStatsInfo, object>
	|
	|-RVA: 0x18DA778 Offset: 0x18DA778 VA: 0x18DA778
	|-ES2Reader.ReadDictionary<byte, bool>
	|
	|-RVA: 0x18DA9D8 Offset: 0x18DA9D8 VA: 0x18DA9D8
	|-ES2Reader.ReadDictionary<byte, byte>
	|
	|-RVA: 0x18DAC38 Offset: 0x18DAC38 VA: 0x18DAC38
	|-ES2Reader.ReadDictionary<byte, string>
	|-ES2Reader.ReadDictionary<byte, object>
	|
	|-RVA: 0x18DB354 Offset: 0x18DB354 VA: 0x18DB354
	|-ES2Reader.ReadDictionary<short, CareerEntry>
	|-ES2Reader.ReadDictionary<short, Club>
	|-ES2Reader.ReadDictionary<short, ListInt>
	|-ES2Reader.ReadDictionary<short, PlayerSquad>
	|-ES2Reader.ReadDictionary<short, StatContainer>
	|-ES2Reader.ReadDictionary<short, TrophyList>
	|-ES2Reader.ReadDictionary<short, object>
	|
	|-RVA: 0x18DAE98 Offset: 0x18DAE98 VA: 0x18DAE98
	|-ES2Reader.ReadDictionary<short, double>
	|
	|-RVA: 0x18DB0F4 Offset: 0x18DB0F4 VA: 0x18DB0F4
	|-ES2Reader.ReadDictionary<short, short>
	|
	|-RVA: 0x18DBF30 Offset: 0x18DBF30 VA: 0x18DBF30
	|-ES2Reader.ReadDictionary<int, ArrayInt>
	|-ES2Reader.ReadDictionary<int, Association>
	|-ES2Reader.ReadDictionary<int, AssociationSeasonLogList>
	|-ES2Reader.ReadDictionary<int, AwardsContainer>
	|-ES2Reader.ReadDictionary<int, CoachReport>
	|-ES2Reader.ReadDictionary<int, ContinentalComp>
	|-ES2Reader.ReadDictionary<int, CountryData>
	|-ES2Reader.ReadDictionary<int, CupData>
	|-ES2Reader.ReadDictionary<int, CustomFormation>
	|-ES2Reader.ReadDictionary<int, LeagueData>
	|-ES2Reader.ReadDictionary<int, LeagueFinances>
	|-ES2Reader.ReadDictionary<int, ManagedAttributesList>
	|-ES2Reader.ReadDictionary<int, ManagedRatingList>
	|-ES2Reader.ReadDictionary<int, ManagerData>
	|-ES2Reader.ReadDictionary<int, MatchBanHistoryArray>
	|-ES2Reader.ReadDictionary<int, PlayerCareerStats>
	|-ES2Reader.ReadDictionary<int, PlayerData>
	|-ES2Reader.ReadDictionary<int, PlayerShortlist>
	|-ES2Reader.ReadDictionary<int, PlayerStatusInfo>
	|-ES2Reader.ReadDictionary<int, PlayerTrainingAttributeReportList>
	|-ES2Reader.ReadDictionary<int, Scout>
	|-ES2Reader.ReadDictionary<int, ScoutedAttributesPlayer>
	|-ES2Reader.ReadDictionary<int, StadiumData>
	|-ES2Reader.ReadDictionary<int, Staff>
	|-ES2Reader.ReadDictionary<int, TrainingPlayer>
	|-ES2Reader.ReadDictionary<int, YouthPredictedRatings>
	|-ES2Reader.ReadDictionary<int, object>
	|
	|-RVA: 0x18DB5B4 Offset: 0x18DB5B4 VA: 0x18DB5B4
	|-ES2Reader.ReadDictionary<int, DateTime>
	|
	|-RVA: 0x18DB814 Offset: 0x18DB814 VA: 0x18DB814
	|-ES2Reader.ReadDictionary<int, double>
	|
	|-RVA: 0x18DBA70 Offset: 0x18DBA70 VA: 0x18DBA70
	|-ES2Reader.ReadDictionary<int, short>
	|
	|-RVA: 0x18DBCD0 Offset: 0x18DBCD0 VA: 0x18DBCD0
	|-ES2Reader.ReadDictionary<int, int>
	|
	|-RVA: 0x18DC190 Offset: 0x18DC190 VA: 0x18DC190
	|-ES2Reader.ReadDictionary<int, float>
	|
	|-RVA: 0x18DC64C Offset: 0x18DC64C VA: 0x18DC64C
	|-ES2Reader.ReadDictionary<string, CareerEntryList>
	|-ES2Reader.ReadDictionary<string, SeasonHistory>
	|-ES2Reader.ReadDictionary<string, SeasonStatsContainer>
	|-ES2Reader.ReadDictionary<object, object>
	|
	|-RVA: 0x18DC3EC Offset: 0x18DC3EC VA: 0x18DC3EC
	|-ES2Reader.ReadDictionary<string, short>
	|-ES2Reader.ReadDictionary<object, short>
	*/

	// RVA: -1 Offset: -1
	public List<T> ReadList<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C909D8 Offset: 0x1C909D8 VA: 0x1C909D8
	|-ES2Reader.ReadList<BalanceSheet>
	|-ES2Reader.ReadList<CareerEntry>
	|-ES2Reader.ReadList<ChosenLeague>
	|-ES2Reader.ReadList<ClubObjectivesData>
	|-ES2Reader.ReadList<ClubRating>
	|-ES2Reader.ReadList<ConcernsQueueJob>
	|-ES2Reader.ReadList<ContinentalCompAssocInfo>
	|-ES2Reader.ReadList<ContinentalRound>
	|-ES2Reader.ReadList<ContinentalSeasonLogDictionary>
	|-ES2Reader.ReadList<Cup>
	|-ES2Reader.ReadList<CupGroup>
	|-ES2Reader.ReadList<DebugConfidenceData>
	|-ES2Reader.ReadList<EngineQuick_TmStats>
	|-ES2Reader.ReadList<FacilityUnlock>
	|-ES2Reader.ReadList<Fixture>
	|-ES2Reader.ReadList<FixtureSet>
	|-ES2Reader.ReadList<FormationPosData>
	|-ES2Reader.ReadList<LoanBid>
	|-ES2Reader.ReadList<Manager>
	|-ES2Reader.ReadList<ManagerTraitLevel>
	|-ES2Reader.ReadList<MatchMessage>
	|-ES2Reader.ReadList<Message>
	|-ES2Reader.ReadList<MessageResponse>
	|-ES2Reader.ReadList<OptionalChallenge>
	|-ES2Reader.ReadList<PendingTransfer>
	|-ES2Reader.ReadList<PlayerMessage>
	|-ES2Reader.ReadList<PlayerPromise>
	|-ES2Reader.ReadList<PlayerTrainingAttributeReport>
	|-ES2Reader.ReadList<PromiseResponseOption>
	|-ES2Reader.ReadList<PromotionLog>
	|-ES2Reader.ReadList<ScheduledMessage>
	|-ES2Reader.ReadList<ScoutSearch>
	|-ES2Reader.ReadList<ScoutSearchPlayer>
	|-ES2Reader.ReadList<SeasonLog>
	|-ES2Reader.ReadList<Sponsor>
	|-ES2Reader.ReadList<TasklistTask>
	|-ES2Reader.ReadList<TrainingPlayerChanges>
	|-ES2Reader.ReadList<TransferBid>
	|-ES2Reader.ReadList<Trophy>
	|-ES2Reader.ReadList<Turn>
	|-ES2Reader.ReadList<UsersManagerTraits>
	|-ES2Reader.ReadList<object>
	|-ES2Reader.ReadList<string>
	|
	|-RVA: 0x13448D8 Offset: 0x13448D8 VA: 0x13448D8
	|-ES2Reader.ReadList<ButtonInfo>
	|
	|-RVA: 0x1C907E4 Offset: 0x1C907E4 VA: 0x1C907E4
	|-ES2Reader.ReadList<ClubConfidenceConstants.ConfidenceHighlight>
	|-ES2Reader.ReadList<Training.TrainingSession>
	|-ES2Reader.ReadList<Int32Enum>
	|
	|-RVA: 0x1344AD8 Offset: 0x1344AD8 VA: 0x1344AD8
	|-ES2Reader.ReadList<CupTeamsInfo>
	|
	|-RVA: 0x1344CDC Offset: 0x1344CDC VA: 0x1344CDC
	|-ES2Reader.ReadList<byte>
	|
	|-RVA: 0x1344ED0 Offset: 0x1344ED0 VA: 0x1344ED0
	|-ES2Reader.ReadList<DateTime>
	|
	|-RVA: 0x13450C4 Offset: 0x13450C4 VA: 0x13450C4
	|-ES2Reader.ReadList<short>
	|
	|-RVA: 0x13452B8 Offset: 0x13452B8 VA: 0x13452B8
	|-ES2Reader.ReadList<int>
	|
	|-RVA: 0x1C90CC0 Offset: 0x1C90CC0 VA: 0x1C90CC0
	|-ES2Reader.ReadList<sbyte>
	*/

	// RVA: -1 Offset: -1
	public void ReadList<T>(List<T> c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928794 Offset: 0x1928794 VA: 0x1928794
	|-ES2Reader.ReadList<object>
	*/

	// RVA: -1 Offset: -1
	public HashSet<T> ReadHashSet<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DE5B4 Offset: 0x18DE5B4 VA: 0x18DE5B4
	|-ES2Reader.ReadHashSet<object>
	*/

	// RVA: -1 Offset: -1
	public Queue<T> ReadQueue<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C926FC Offset: 0x1C926FC VA: 0x1C926FC
	|-ES2Reader.ReadQueue<object>
	*/

	// RVA: -1 Offset: -1
	public Stack<T> ReadStack<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C932F0 Offset: 0x1C932F0 VA: 0x1C932F0
	|-ES2Reader.ReadStack<object>
	*/

	// RVA: -1 Offset: -1
	public T Read<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x194048C Offset: 0x194048C VA: 0x194048C
	|-ES2Reader.Read<object>
	|
	|-RVA: 0x1941C54 Offset: 0x1941C54 VA: 0x1941C54
	|-ES2Reader.Read<Quaternion>
	|
	|-RVA: 0x1942470 Offset: 0x1942470 VA: 0x1942470
	|-ES2Reader.Read<Vector3>
	*/

	// RVA: -1 Offset: -1
	public void Read<T>(string tag, T c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1927E54 Offset: 0x1927E54 VA: 0x1927E54
	|-ES2Reader.Read<ES2AutoSaveManager>
	|-ES2Reader.Read<object>
	*/

	// RVA: -1 Offset: -1
	public T[] ReadArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F50E5C Offset: 0x1F50E5C VA: 0x1F50E5C
	|-ES2Reader.ReadArray<object>
	*/

	// RVA: -1 Offset: -1
	public void ReadArray<T>(string tag, T[] c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928124 Offset: 0x1928124 VA: 0x1928124
	|-ES2Reader.ReadArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,] Read2DArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4F7C0 Offset: 0x1F4F7C0 VA: 0x1F4F7C0
	|-ES2Reader.Read2DArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,,] Read3DArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4E76C Offset: 0x1F4E76C VA: 0x1F4E76C
	|-ES2Reader.Read3DArray<object>
	*/

	// RVA: -1 Offset: -1
	public Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DC8AC Offset: 0x18DC8AC VA: 0x18DC8AC
	|-ES2Reader.ReadDictionary<object, object>
	*/

	// RVA: -1 Offset: -1
	public List<T> ReadList<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C90BCC Offset: 0x1C90BCC VA: 0x1C90BCC
	|-ES2Reader.ReadList<object>
	*/

	// RVA: -1 Offset: -1
	public void ReadList<T>(string tag, List<T> c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192886C Offset: 0x192886C VA: 0x192886C
	|-ES2Reader.ReadList<object>
	*/

	// RVA: -1 Offset: -1
	public HashSet<T> ReadHashSet<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DE7A8 Offset: 0x18DE7A8 VA: 0x18DE7A8
	|-ES2Reader.ReadHashSet<object>
	*/

	// RVA: -1 Offset: -1
	public Queue<T> ReadQueue<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C928F0 Offset: 0x1C928F0 VA: 0x1C928F0
	|-ES2Reader.ReadQueue<object>
	*/

	// RVA: -1 Offset: -1
	public Stack<T> ReadStack<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C934E4 Offset: 0x1C934E4 VA: 0x1C934E4
	|-ES2Reader.ReadStack<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34698 Offset: 0xE34698 VA: 0xE34698
	// RVA: 0x221E7D0 Offset: 0x221E7D0 VA: 0x221E7D0
	public ES2Data ReadAll() { }

	[EditorBrowsableAttribute] // RVA: 0xE346AC Offset: 0xE346AC VA: 0xE346AC
	// RVA: 0x222E620 Offset: 0x222E620 VA: 0x222E620
	public object ReadObject() { }

	// RVA: 0x222E918 Offset: 0x222E918 VA: 0x222E918
	public void ReadObject(object obj) { }

	// RVA: 0x221E514 Offset: 0x221E514 VA: 0x221E514
	public object ReadObject(string tag) { }

	// RVA: 0x222E9F8 Offset: 0x222E9F8 VA: 0x222E9F8
	public void ReadObject(string tag, object obj) { }

	// RVA: 0x222EA60 Offset: 0x222EA60 VA: 0x222EA60
	public void ReadComponent(GameObject go) { }

	// RVA: 0x222EBBC Offset: 0x222EBBC VA: 0x222EBBC
	public void ReadComponent(string tag, GameObject go) { }

	[EditorBrowsableAttribute] // RVA: 0xE346C0 Offset: 0xE346C0 VA: 0xE346C0
	// RVA: 0x222EC24 Offset: 0x222EC24 VA: 0x222EC24
	public Dictionary<string, ES2Header> ReadAllHeaders() { }

	[EditorBrowsableAttribute] // RVA: 0xE346D4 Offset: 0xE346D4 VA: 0xE346D4
	// RVA: -1 Offset: -1
	public T ReadProperty<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1944A48 Offset: 0x1944A48 VA: 0x1944A48
	|-ES2Reader.ReadProperty<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE346E8 Offset: 0xE346E8 VA: 0xE346E8
	// RVA: -1 Offset: -1
	public T ReadProperty<T>(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1944B6C Offset: 0x1944B6C VA: 0x1944B6C
	|-ES2Reader.ReadProperty<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE346FC Offset: 0xE346FC VA: 0xE346FC
	// RVA: -1 Offset: -1
	public T[] ReadPropertyArray<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53170 Offset: 0x1F53170 VA: 0x1F53170
	|-ES2Reader.ReadPropertyArray<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34710 Offset: 0xE34710 VA: 0xE34710
	// RVA: -1 Offset: -1
	public T[] ReadPropertyArray<T>(T[] obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53294 Offset: 0x1F53294 VA: 0x1F53294
	|-ES2Reader.ReadPropertyArray<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34724 Offset: 0xE34724 VA: 0xE34724
	// RVA: -1 Offset: -1
	public T[,] ReadProperty2DArray<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4FB1C Offset: 0x1F4FB1C VA: 0x1F4FB1C
	|-ES2Reader.ReadProperty2DArray<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34738 Offset: 0xE34738 VA: 0xE34738
	// RVA: -1 Offset: -1
	public T[,,] ReadProperty3DArray<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4E994 Offset: 0x1F4E994 VA: 0x1F4E994
	|-ES2Reader.ReadProperty3DArray<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE3474C Offset: 0xE3474C VA: 0xE3474C
	// RVA: -1 Offset: -1
	public List<T> ReadPropertyList<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C90EB4 Offset: 0x1C90EB4 VA: 0x1C90EB4
	|-ES2Reader.ReadPropertyList<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34760 Offset: 0xE34760 VA: 0xE34760
	// RVA: -1 Offset: -1
	public Queue<T> ReadPropertyQueue<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C925D8 Offset: 0x1C925D8 VA: 0x1C925D8
	|-ES2Reader.ReadPropertyQueue<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34774 Offset: 0xE34774 VA: 0xE34774
	// RVA: -1 Offset: -1
	public Stack<T> ReadPropertyStack<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C931CC Offset: 0x1C931CC VA: 0x1C931CC
	|-ES2Reader.ReadPropertyStack<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34788 Offset: 0xE34788 VA: 0xE34788
	// RVA: -1 Offset: -1
	public Dictionary<TKey, TValue> ReadPropertyDictionary<TKey, TValue>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DDCC8 Offset: 0x18DDCC8 VA: 0x18DDCC8
	|-ES2Reader.ReadPropertyDictionary<object, object>
	*/

	// RVA: 0x222C678 Offset: 0x222C678 VA: 0x222C678
	private static int[] GetMultidimensionalIndices(Array a, int idx) { }

	// RVA: 0x222ED10 Offset: 0x222ED10 VA: 0x222ED10
	public static ES2Reader Create(string identifier) { }

	// RVA: 0x2224058 Offset: 0x2224058 VA: 0x2224058
	public static ES2Reader Create(string identifier, ES2Settings settings) { }

	// RVA: 0x221E214 Offset: 0x221E214 VA: 0x221E214
	public static ES2Reader Create(ES2Settings settings) { }

	// RVA: 0x222E574 Offset: 0x222E574 VA: 0x222E574
	public static ES2Reader Create(byte[] bytes, ES2Settings settings) { }

	// RVA: 0x222ED70 Offset: 0x222ED70 VA: 0x222ED70
	public void .ctor(ES2Settings settings) { }

	// RVA: 0x22295C8 Offset: 0x22295C8 VA: 0x22295C8
	public void .ctor(byte[] bytes, ES2Settings settings) { }
}

// Namespace: 
