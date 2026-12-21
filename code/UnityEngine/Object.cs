// namespace: UnityEngine
// kind: class
// source: dump.cs lines 273820-274038

public class Object // TypeDefIndex: 4005
{
	// Fields
	private IntPtr m_CachedPtr; // 0x10
	internal static int OffsetOfInstanceIDInCPlusPlusObject; // 0x0
	private const string objectIsNullMessage = "The Object you want to instantiate is null.";
	private const string cloneDestroyedMessage = "Instantiate failed because the clone was destroyed during creation. This can happen if DestroyImmediate is called in MonoBehaviour.Awake.";

	// Properties
	public string name { get; set; }
	public HideFlags hideFlags { get; set; }

	// Methods

	// RVA: 0x24DB240 Offset: 0x24DB240 VA: 0x24DB240
	public int GetInstanceID() { }

	// RVA: 0x24DB3AC Offset: 0x24DB3AC VA: 0x24DB3AC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x24DB3B4 Offset: 0x24DB3B4 VA: 0x24DB3B4 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x24DB590 Offset: 0x24DB590 VA: 0x24DB590
	public static bool op_Implicit(Object exists) { }

	// RVA: 0x24DB4C8 Offset: 0x24DB4C8 VA: 0x24DB4C8
	private static bool CompareBaseObjects(Object lhs, Object rhs) { }

	// RVA: 0x24DB604 Offset: 0x24DB604 VA: 0x24DB604
	private static bool IsNativeObjectAlive(Object o) { }

	// RVA: 0x24DB658 Offset: 0x24DB658 VA: 0x24DB658
	private IntPtr GetCachedPtr() { }

	// RVA: 0x24D739C Offset: 0x24D739C VA: 0x24D739C
	public string get_name() { }

	// RVA: 0x24DB6A0 Offset: 0x24DB6A0 VA: 0x24DB6A0
	public void set_name(string value) { }

	[TypeInferenceRuleAttribute] // RVA: 0xDB9328 Offset: 0xDB9328 VA: 0xDB9328
	// RVA: 0x24DB784 Offset: 0x24DB784 VA: 0x24DB784
	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation) { }

	[TypeInferenceRuleAttribute] // RVA: 0xDB933C Offset: 0xDB933C VA: 0xDB933C
	// RVA: 0x24DBA50 Offset: 0x24DBA50 VA: 0x24DBA50
	public static Object Instantiate(Object original) { }

	[TypeInferenceRuleAttribute] // RVA: 0xDB9350 Offset: 0xDB9350 VA: 0xDB9350
	// RVA: 0x24DBB7C Offset: 0x24DBB7C VA: 0x24DBB7C
	public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace) { }

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17247E0 Offset: 0x17247E0 VA: 0x17247E0
	|-Object.Instantiate<ObiActorBlueprint>
	|-Object.Instantiate<TMP_Dropdown.DropdownItem>
	|-Object.Instantiate<Canvas>
	|-Object.Instantiate<GUISkin>
	|-Object.Instantiate<GameObject>
	|-Object.Instantiate<Material>
	|-Object.Instantiate<Mesh>
	|-Object.Instantiate<RectTransform>
	|-Object.Instantiate<VolumeComponent>
	|-Object.Instantiate<Transform>
	|-Object.Instantiate<Button>
	|-Object.Instantiate<Dropdown.DropdownItem>
	|-Object.Instantiate<object>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724A60 Offset: 0x1724A60 VA: 0x1724A60
	|-Object.Instantiate<GameObject>
	|-Object.Instantiate<object>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original, Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724908 Offset: 0x1724908 VA: 0x1724908
	|-Object.Instantiate<GameObject>
	|-Object.Instantiate<Transform>
	|-Object.Instantiate<Text>
	|-Object.Instantiate<Toggle>
	|-Object.Instantiate<object>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724990 Offset: 0x1724990 VA: 0x1724990
	|-Object.Instantiate<GameObject>
	|-Object.Instantiate<RectTransform>
	|-Object.Instantiate<Transform>
	|-Object.Instantiate<object>
	*/

	[NativeMethodAttribute] // RVA: 0xDB9364 Offset: 0xDB9364 VA: 0xDB9364
	// RVA: 0x24DBD2C Offset: 0x24DBD2C VA: 0x24DBD2C
	public static void Destroy(Object obj, float t) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB93A8 Offset: 0xDB93A8 VA: 0xDB93A8
	// RVA: 0x24DBD7C Offset: 0x24DBD7C VA: 0x24DBD7C
	public static void Destroy(Object obj) { }

	[NativeMethodAttribute] // RVA: 0xDB93B8 Offset: 0xDB93B8 VA: 0xDB93B8
	// RVA: 0x24DBE04 Offset: 0x24DBE04 VA: 0x24DBE04
	public static void DestroyImmediate(Object obj, bool allowDestroyingAssets) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB93FC Offset: 0xDB93FC VA: 0xDB93FC
	// RVA: 0x24DBE54 Offset: 0x24DBE54 VA: 0x24DBE54
	public static void DestroyImmediate(Object obj) { }

	[FreeFunctionAttribute] // RVA: 0xDB940C Offset: 0xDB940C VA: 0xDB940C
	[TypeInferenceRuleAttribute] // RVA: 0xDB940C Offset: 0xDB940C VA: 0xDB940C
	// RVA: 0x24DBEDC Offset: 0x24DBEDC VA: 0x24DBEDC
	public static Object[] FindObjectsOfType(Type type) { }

	[FreeFunctionAttribute] // RVA: 0xDB945C Offset: 0xDB945C VA: 0xDB945C
	// RVA: 0x24DBF1C Offset: 0x24DBF1C VA: 0x24DBF1C
	public static void DontDestroyOnLoad(Object target) { }

	// RVA: 0x24DBF5C Offset: 0x24DBF5C VA: 0x24DBF5C
	public HideFlags get_hideFlags() { }

	// RVA: 0x24D9634 Offset: 0x24D9634 VA: 0x24D9634
	public void set_hideFlags(HideFlags value) { }

	// RVA: -1 Offset: -1
	public static T[] FindObjectsOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5C684 Offset: 0x1F5C684 VA: 0x1F5C684
	|-Object.FindObjectsOfType<Billboard>
	|-Object.FindObjectsOfType<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindObjectOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17246F8 Offset: 0x17246F8 VA: 0x17246F8
	|-Object.FindObjectOfType<ChallengeSelectScreen>
	|-Object.FindObjectOfType<ES2AutoSaveManager>
	|-Object.FindObjectOfType<MoreButton>
	|-Object.FindObjectOfType<EventSystem>
	|-Object.FindObjectOfType<DebugUpdater>
	|-Object.FindObjectOfType<DebugUIHandlerPersistentCanvas>
	|-Object.FindObjectOfType<object>
	*/

	// RVA: 0x24DB924 Offset: 0x24DB924 VA: 0x24DB924
	private static void CheckNullArgument(object arg, string message) { }

	[TypeInferenceRuleAttribute] // RVA: 0xDB9494 Offset: 0xDB9494 VA: 0xDB9494
	// RVA: 0x24DBF9C Offset: 0x24DBF9C VA: 0x24DBF9C
	public static Object FindObjectOfType(Type type) { }

	// RVA: 0x24DC040 Offset: 0x24DC040 VA: 0x24DC040 Slot: 3
	public override string ToString() { }

	// RVA: 0x24D93E8 Offset: 0x24D93E8 VA: 0x24D93E8
	public static bool op_Equality(Object x, Object y) { }

	// RVA: 0x24DC104 Offset: 0x24DC104 VA: 0x24DC104
	public static bool op_Inequality(Object x, Object y) { }

	[NativeMethodAttribute] // RVA: 0xDB94A8 Offset: 0xDB94A8 VA: 0xDB94A8
	// RVA: 0x24DB378 Offset: 0x24DB378 VA: 0x24DB378
	private static int GetOffsetOfInstanceIDInCPlusPlusObject() { }

	[FreeFunctionAttribute] // RVA: 0xDB94EC Offset: 0xDB94EC VA: 0xDB94EC
	// RVA: 0x24DBB3C Offset: 0x24DBB3C VA: 0x24DBB3C
	private static Object Internal_CloneSingle(Object data) { }

	[FreeFunctionAttribute] // RVA: 0xDB9524 Offset: 0xDB9524 VA: 0xDB9524
	// RVA: 0x24DBCD4 Offset: 0x24DBCD4 VA: 0x24DBCD4
	private static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays) { }

	[FreeFunctionAttribute] // RVA: 0xDB955C Offset: 0xDB955C VA: 0xDB955C
	// RVA: 0x24DB9A8 Offset: 0x24DB9A8 VA: 0x24DB9A8
	private static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot) { }

	[FreeFunctionAttribute] // RVA: 0xDB9594 Offset: 0xDB9594 VA: 0xDB9594
	// RVA: 0x24DC0C4 Offset: 0x24DC0C4 VA: 0x24DC0C4
	private static string ToString(Object obj) { }

	[FreeFunctionAttribute] // RVA: 0xDB95CC Offset: 0xDB95CC VA: 0xDB95CC
	// RVA: 0x24DB660 Offset: 0x24DB660 VA: 0x24DB660
	private static string GetName(Object obj) { }

	[FreeFunctionAttribute] // RVA: 0xDB9604 Offset: 0xDB9604 VA: 0xDB9604
	// RVA: 0x24DB734 Offset: 0x24DB734 VA: 0x24DB734
	private static void SetName(Object obj, string name) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDB963C Offset: 0xDB963C VA: 0xDB963C
	[FreeFunctionAttribute] // RVA: 0xDB963C Offset: 0xDB963C VA: 0xDB963C
	// RVA: 0x24DC1DC Offset: 0x24DC1DC VA: 0x24DC1DC
	internal static Object FindObjectFromInstanceID(int instanceID) { }

	// RVA: 0x24D06CC Offset: 0x24D06CC VA: 0x24D06CC
	public void .ctor() { }

	// RVA: 0x24DC21C Offset: 0x24DC21C VA: 0x24DC21C
	private static void .cctor() { }

	// RVA: 0x24DC184 Offset: 0x24DC184 VA: 0x24DC184
	private static Object Internal_InstantiateSingle_Injected(Object data, ref Vector3 pos, ref Quaternion rot) { }
}

// Namespace: UnityEngine
