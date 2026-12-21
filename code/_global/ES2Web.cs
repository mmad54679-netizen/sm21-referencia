// namespace: (global)
// kind: class
// source: dump.cs lines 415065-415361

public class ES2Web // TypeDefIndex: 7686
{
	// Fields
	public bool isDone; // 0x10
	public bool isError; // 0x11
	public string error; // 0x18
	public string errorCode; // 0x20
	public ES2Web.HashType hashType; // 0x28
	public ES2Settings settings; // 0x30
	public UnityWebRequest www; // 0x38
	public Encoding encoding; // 0x40
	private byte[] _data; // 0x48

	// Properties
	public byte[] data { get; }
	public string text { get; }
	public string[] filenames { get; }
	public float progress { get; }
	public float uploadProgress { get; }
	public float downloadProgress { get; }

	// Methods

	// RVA: 0x2230998 Offset: 0x2230998 VA: 0x2230998
	public byte[] get_data() { }

	// RVA: 0x22309A0 Offset: 0x22309A0 VA: 0x22309A0
	public string get_text() { }

	// RVA: 0x22309D4 Offset: 0x22309D4 VA: 0x22309D4
	public string[] get_filenames() { }

	// RVA: 0x2230A98 Offset: 0x2230A98 VA: 0x2230A98
	public float get_progress() { }

	// RVA: 0x2230AB4 Offset: 0x2230AB4 VA: 0x2230AB4
	public float get_uploadProgress() { }

	// RVA: 0x2230AD0 Offset: 0x2230AD0 VA: 0x2230AD0
	public float get_downloadProgress() { }

	// RVA: 0x2230AEC Offset: 0x2230AEC VA: 0x2230AEC
	public void .ctor(string identifier) { }

	// RVA: 0x2230B80 Offset: 0x2230B80 VA: 0x2230B80
	public void .ctor(string identifier, ES2Settings settings) { }

	[IteratorStateMachineAttribute] // RVA: 0xE33F54 Offset: 0xE33F54 VA: 0xE33F54
	// RVA: 0x2230C10 Offset: 0x2230C10 VA: 0x2230C10
	protected IEnumerator SendWebRequest(UnityWebRequest webRequest) { }

	[IteratorStateMachineAttribute] // RVA: 0xE33FB8 Offset: 0xE33FB8 VA: 0xE33FB8
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93960 Offset: 0x1C93960 VA: 0x1C93960
	|-ES2Web.Upload<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE3401C Offset: 0xE3401C VA: 0xE3401C
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(T[] param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93ABC Offset: 0x1C93ABC VA: 0x1C93ABC
	|-ES2Web.Upload<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE34080 Offset: 0xE34080 VA: 0xE34080
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(T[,] param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93A48 Offset: 0x1C93A48 VA: 0x1C93A48
	|-ES2Web.Upload<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE340E4 Offset: 0xE340E4 VA: 0xE340E4
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(T[,,] param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C939D4 Offset: 0x1C939D4 VA: 0x1C939D4
	|-ES2Web.Upload<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE34148 Offset: 0xE34148 VA: 0xE34148
	// RVA: -1 Offset: -1
	public IEnumerator Upload<TKey, TValue>(Dictionary<TKey, TValue> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9371C Offset: 0x1C9371C VA: 0x1C9371C
	|-ES2Web.Upload<object, object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE341AC Offset: 0xE341AC VA: 0xE341AC
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(List<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93804 Offset: 0x1C93804 VA: 0x1C93804
	|-ES2Web.Upload<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE34210 Offset: 0xE34210 VA: 0xE34210
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(HashSet<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93790 Offset: 0x1C93790 VA: 0x1C93790
	|-ES2Web.Upload<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE34274 Offset: 0xE34274 VA: 0xE34274
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(Queue<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93878 Offset: 0x1C93878 VA: 0x1C93878
	|-ES2Web.Upload<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE342D8 Offset: 0xE342D8 VA: 0xE342D8
	// RVA: -1 Offset: -1
	public IEnumerator Upload<T>(Stack<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C938EC Offset: 0x1C938EC VA: 0x1C938EC
	|-ES2Web.Upload<object>
	*/

	// RVA: 0x2230CB8 Offset: 0x2230CB8 VA: 0x2230CB8
	public IEnumerator UploadRaw(string data) { }

	[IteratorStateMachineAttribute] // RVA: 0xE3433C Offset: 0xE3433C VA: 0xE3433C
	// RVA: 0x2230D04 Offset: 0x2230D04 VA: 0x2230D04
	public IEnumerator UploadRaw(byte[] data) { }

	[IteratorStateMachineAttribute] // RVA: 0xE343A0 Offset: 0xE343A0 VA: 0xE343A0
	// RVA: 0x2230DAC Offset: 0x2230DAC VA: 0x2230DAC
	public IEnumerator UploadImage(Texture2D tex) { }

	[IteratorStateMachineAttribute] // RVA: 0xE34404 Offset: 0xE34404 VA: 0xE34404
	// RVA: 0x2230E54 Offset: 0x2230E54 VA: 0x2230E54
	public IEnumerator UploadFile(string file) { }

	// RVA: 0x2230EFC Offset: 0x2230EFC VA: 0x2230EFC
	public Texture2D LoadImage() { }

	// RVA: 0x2230FFC Offset: 0x2230FFC VA: 0x2230FFC
	public byte[] LoadRaw() { }

	// RVA: -1 Offset: -1
	public T Load<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1944D94 Offset: 0x1944D94 VA: 0x1944D94
	|-ES2Web.Load<object>
	*/

	// RVA: -1 Offset: -1
	public void Load<T>(string tag, T c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928970 Offset: 0x1928970 VA: 0x1928970
	|-ES2Web.Load<object>
	*/

	// RVA: -1 Offset: -1
	public T[] LoadArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F533C4 Offset: 0x1F533C4 VA: 0x1F533C4
	|-ES2Web.LoadArray<object>
	*/

	// RVA: -1 Offset: -1
	public void LoadArray<T>(string tag, T[] c) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928AB4 Offset: 0x1928AB4 VA: 0x1928AB4
	|-ES2Web.LoadArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,] Load2DArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4FC40 Offset: 0x1F4FC40 VA: 0x1F4FC40
	|-ES2Web.Load2DArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,,] Load3DArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4EAB8 Offset: 0x1F4EAB8 VA: 0x1F4EAB8
	|-ES2Web.Load3DArray<object>
	*/

	// RVA: -1 Offset: -1
	public Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DDDEC Offset: 0x18DDDEC VA: 0x18DDDEC
	|-ES2Web.LoadDictionary<object, object>
	*/

	// RVA: -1 Offset: -1
	public List<T> LoadList<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C90FD8 Offset: 0x1C90FD8 VA: 0x1C90FD8
	|-ES2Web.LoadList<object>
	*/

	// RVA: -1 Offset: -1
	public HashSet<T> LoadHashSet<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DE89C Offset: 0x18DE89C VA: 0x18DE89C
	|-ES2Web.LoadHashSet<object>
	*/

	// RVA: -1 Offset: -1
	public Queue<T> LoadQueue<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C929E4 Offset: 0x1C929E4 VA: 0x1C929E4
	|-ES2Web.LoadQueue<object>
	*/

	// RVA: -1 Offset: -1
	public Stack<T> LoadStack<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C935D8 Offset: 0x1C935D8 VA: 0x1C935D8
	|-ES2Web.LoadStack<object>
	*/

	// RVA: 0x2231020 Offset: 0x2231020 VA: 0x2231020
	public void SaveToFile(string identifier) { }

	// RVA: 0x223109C Offset: 0x223109C VA: 0x223109C
	public void SaveToFile(string identifier, ES2Settings settings) { }

	// RVA: 0x2231138 Offset: 0x2231138 VA: 0x2231138
	public void AppendToFile(string identifier) { }

	// RVA: 0x22311B0 Offset: 0x22311B0 VA: 0x22311B0
	public void AppendToFile(string identifier, ES2Settings settings) { }

	[IteratorStateMachineAttribute] // RVA: 0xE34468 Offset: 0xE34468 VA: 0xE34468
	// RVA: 0x223124C Offset: 0x223124C VA: 0x223124C
	public IEnumerator DownloadFilenames() { }

	// RVA: 0x22312E8 Offset: 0x22312E8 VA: 0x22312E8
	public string[] GetFilenames() { }

	[IteratorStateMachineAttribute] // RVA: 0xE344CC Offset: 0xE344CC VA: 0xE344CC
	// RVA: 0x2231384 Offset: 0x2231384 VA: 0x2231384
	public IEnumerator Download() { }

	[IteratorStateMachineAttribute] // RVA: 0xE34530 Offset: 0xE34530 VA: 0xE34530
	// RVA: 0x2231420 Offset: 0x2231420 VA: 0x2231420
	public IEnumerator Delete() { }

	// RVA: 0x22314BC Offset: 0x22314BC VA: 0x22314BC
	public string[] GetTags() { }

	// RVA: 0x22315D0 Offset: 0x22315D0 VA: 0x22315D0
	private WWWForm CreateUploadForm(byte[] data) { }

	// RVA: 0x2231788 Offset: 0x2231788 VA: 0x2231788
	private WWWForm CreateDownloadForm() { }

	// RVA: 0x2231848 Offset: 0x2231848 VA: 0x2231848
	private WWWForm CreateGetFilesForm() { }

	// RVA: 0x22318C0 Offset: 0x22318C0 VA: 0x22318C0
	private void CheckWWWUsage() { }

	// RVA: 0x2230F6C Offset: 0x2230F6C VA: 0x2230F6C
	private void CheckDownloadUsage() { }

	// RVA: 0x2231950 Offset: 0x2231950 VA: 0x2231950
	private bool getError() { }

	// RVA: 0x2231670 Offset: 0x2231670 VA: 0x2231670
	private WWWForm CreateForm() { }

	// RVA: 0x2231B7C Offset: 0x2231B7C VA: 0x2231B7C
	private static string StringToMD5(string str) { }
}

// Namespace: 
