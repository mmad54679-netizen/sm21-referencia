// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 259929-260503

public class HashSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback // TypeDefIndex: 3738
{
	// Fields
	private const int Lower31BitMask = 2147483647;
	private const int StackAllocThreshold = 100;
	private const int ShrinkThreshold = 3;
	private const string CapacityName = "Capacity";
	private const string ElementsName = "Elements";
	private const string ComparerName = "Comparer";
	private const string VersionName = "Version";
	private int[] _buckets; // 0x0
	private HashSet.Slot<T>[] _slots; // 0x0
	private int _count; // 0x0
	private int _lastIndex; // 0x0
	private int _freeList; // 0x0
	private IEqualityComparer<T> _comparer; // 0x0
	private int _version; // 0x0
	private SerializationInfo _siInfo; // 0x0

	// Properties
	public int Count { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	public IEqualityComparer<T> Comparer { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2975B10 Offset: 0x2975B10 VA: 0x2975B10
	|-HashSet<BillboardText>..ctor
	|-HashSet<CanvasCandle>..ctor
	|-HashSet<CanvasCandleGraphic>..ctor
	|-HashSet<ScrollableAxisChart>..ctor
	|-HashSet<CType>..ctor
	|-HashSet<SymbolTable.NameHashKey>..ctor
	|-HashSet<Name>..ctor
	|-HashSet<Action<RenderTargetIdentifier, CommandBuffer>>..ctor
	|-HashSet<BindingRestrictions>..ctor
	|-HashSet<LabelScopeInfo>..ctor
	|-HashSet<ParameterExpression>..ctor
	|-HashSet<object>..ctor
	|-HashSet<string>..ctor
	|-HashSet<Type>..ctor
	|-HashSet<AndroidJavaObject>..ctor
	|-HashSet<GameObject>..ctor
	|-HashSet<Object>..ctor
	|-HashSet<PlayableDirector>..ctor
	|-HashSet<ProductDescription>..ctor
	|-HashSet<Product>..ctor
	|-HashSet<ProductDefinition>..ctor
	|-HashSet<RTHandle>..ctor
	|-HashSet<IClippable>..ctor
	|-HashSet<MaskableGraphic>..ctor
	|-HashSet<Text>..ctor
	|
	|-RVA: 0x29739A0 Offset: 0x29739A0 VA: 0x29739A0
	|-HashSet<Types.ParticipantStatus>..ctor
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x2971830 Offset: 0x2971830 VA: 0x2971830
	|-HashSet<int>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2971888 Offset: 0x2971888 VA: 0x2971888
	|-HashSet<int>..ctor
	|
	|-RVA: 0x29739F8 Offset: 0x29739F8 VA: 0x29739F8
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x2975B68 Offset: 0x2975B68 VA: 0x2975B68
	|-HashSet<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29718F4 Offset: 0x29718F4 VA: 0x29718F4
	|-HashSet<int>..ctor
	|
	|-RVA: 0x2973A64 Offset: 0x2973A64 VA: 0x2973A64
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x2975BD4 Offset: 0x2975BD4 VA: 0x2975BD4
	|-HashSet<ParameterExpression>..ctor
	|-HashSet<object>..ctor
	|-HashSet<ProductDefinition>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection, IEqualityComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x297195C Offset: 0x297195C VA: 0x297195C
	|-HashSet<int>..ctor
	|
	|-RVA: 0x2973ACC Offset: 0x2973ACC VA: 0x2973ACC
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x2975C3C Offset: 0x2975C3C VA: 0x2975C3C
	|-HashSet<object>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2971BD0 Offset: 0x2971BD0 VA: 0x2971BD0
	|-HashSet<int>..ctor
	|
	|-RVA: 0x2973D40 Offset: 0x2973D40 VA: 0x2973D40
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x2975EB0 Offset: 0x2975EB0 VA: 0x2975EB0
	|-HashSet<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private void CopyFrom(HashSet<T> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2971C04 Offset: 0x2971C04 VA: 0x2971C04
	|-HashSet<int>.CopyFrom
	|
	|-RVA: 0x2973D74 Offset: 0x2973D74 VA: 0x2973D74
	|-HashSet<Int32Enum>.CopyFrom
	|
	|-RVA: 0x2975EE4 Offset: 0x2975EE4 VA: 0x2975EE4
	|-HashSet<object>.CopyFrom
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<T>.Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2971E04 Offset: 0x2971E04 VA: 0x2971E04
	|-HashSet<int>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x2973F74 Offset: 0x2973F74 VA: 0x2973F74
	|-HashSet<Int32Enum>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x29760E4 Offset: 0x29760E4 VA: 0x29760E4
	|-HashSet<object>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2976108 Offset: 0x2976108 VA: 0x2976108
	|-HashSet<BillboardText>.Clear
	|-HashSet<object>.Clear
	|-HashSet<RTHandle>.Clear
	|-HashSet<IClippable>.Clear
	|-HashSet<MaskableGraphic>.Clear
	|
	|-RVA: 0x2971E28 Offset: 0x2971E28 VA: 0x2971E28
	|-HashSet<int>.Clear
	|
	|-RVA: 0x2973F98 Offset: 0x2973F98 VA: 0x2973F98
	|-HashSet<Int32Enum>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2976174 Offset: 0x2976174 VA: 0x2976174
	|-HashSet<ScrollableAxisChart>.Contains
	|-HashSet<SymbolTable.NameHashKey>.Contains
	|-HashSet<LabelScopeInfo>.Contains
	|-HashSet<object>.Contains
	|-HashSet<string>.Contains
	|-HashSet<GameObject>.Contains
	|-HashSet<Object>.Contains
	|-HashSet<PlayableDirector>.Contains
	|-HashSet<RTHandle>.Contains
	|
	|-RVA: 0x2974004 Offset: 0x2974004 VA: 0x2974004
	|-HashSet<Types.ParticipantStatus>.Contains
	|-HashSet<Int32Enum>.Contains
	|
	|-RVA: 0x2971E94 Offset: 0x2971E94 VA: 0x2971E94
	|-HashSet<int>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2972028 Offset: 0x2972028 VA: 0x2972028
	|-HashSet<int>.CopyTo
	|
	|-RVA: 0x2974198 Offset: 0x2974198 VA: 0x2974198
	|-HashSet<Int32Enum>.CopyTo
	|
	|-RVA: 0x29762FC Offset: 0x29762FC VA: 0x29762FC
	|-HashSet<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2976324 Offset: 0x2976324 VA: 0x2976324
	|-HashSet<CanvasCandle>.Remove
	|-HashSet<CanvasCandleGraphic>.Remove
	|-HashSet<ScrollableAxisChart>.Remove
	|-HashSet<Action<RenderTargetIdentifier, CommandBuffer>>.Remove
	|-HashSet<object>.Remove
	|-HashSet<string>.Remove
	|-HashSet<GameObject>.Remove
	|-HashSet<Object>.Remove
	|-HashSet<PlayableDirector>.Remove
	|-HashSet<ProductDefinition>.Remove
	|-HashSet<RTHandle>.Remove
	|-HashSet<IClippable>.Remove
	|-HashSet<MaskableGraphic>.Remove
	|-HashSet<Text>.Remove
	|
	|-RVA: 0x2972050 Offset: 0x2972050 VA: 0x2972050
	|-HashSet<int>.Remove
	|
	|-RVA: 0x29741C0 Offset: 0x29741C0 VA: 0x29741C0
	|-HashSet<Int32Enum>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29765C8 Offset: 0x29765C8 VA: 0x29765C8
	|-HashSet<CanvasCandle>.get_Count
	|-HashSet<CanvasCandleGraphic>.get_Count
	|-HashSet<object>.get_Count
	|-HashSet<string>.get_Count
	|-HashSet<Product>.get_Count
	|-HashSet<ProductDefinition>.get_Count
	|-HashSet<RTHandle>.get_Count
	|-HashSet<Text>.get_Count
	|
	|-RVA: 0x2972308 Offset: 0x2972308 VA: 0x2972308
	|-HashSet<int>.get_Count
	|
	|-RVA: 0x2974478 Offset: 0x2974478 VA: 0x2974478
	|-HashSet<Int32Enum>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2972310 Offset: 0x2972310 VA: 0x2972310
	|-HashSet<int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x2974480 Offset: 0x2974480 VA: 0x2974480
	|-HashSet<Int32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x29765D0 Offset: 0x29765D0 VA: 0x29765D0
	|-HashSet<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1
	public HashSet.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29765D8 Offset: 0x29765D8 VA: 0x29765D8
	|-HashSet<BillboardText>.GetEnumerator
	|-HashSet<Action<RenderTargetIdentifier, CommandBuffer>>.GetEnumerator
	|-HashSet<string>.GetEnumerator
	|-HashSet<Object>.GetEnumerator
	|-HashSet<Product>.GetEnumerator
	|-HashSet<ProductDefinition>.GetEnumerator
	|-HashSet<IClippable>.GetEnumerator
	|-HashSet<MaskableGraphic>.GetEnumerator
	|-HashSet<Text>.GetEnumerator
	|-HashSet<LabelScopeInfo>.GetEnumerator
	|-HashSet<ParameterExpression>.GetEnumerator
	|-HashSet<object>.GetEnumerator
	|
	|-RVA: 0x2972318 Offset: 0x2972318 VA: 0x2972318
	|-HashSet<int>.GetEnumerator
	|
	|-RVA: 0x2974488 Offset: 0x2974488 VA: 0x2974488
	|-HashSet<Int32Enum>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x297233C Offset: 0x297233C VA: 0x297233C
	|-HashSet<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29744AC Offset: 0x29744AC VA: 0x29744AC
	|-HashSet<Int32Enum>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x29765FC Offset: 0x29765FC VA: 0x29765FC
	|-HashSet<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x297239C Offset: 0x297239C VA: 0x297239C
	|-HashSet<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x297450C Offset: 0x297450C VA: 0x297450C
	|-HashSet<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x297665C Offset: 0x297665C VA: 0x297665C
	|-HashSet<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29723FC Offset: 0x29723FC VA: 0x29723FC
	|-HashSet<int>.GetObjectData
	|
	|-RVA: 0x297456C Offset: 0x297456C VA: 0x297456C
	|-HashSet<Int32Enum>.GetObjectData
	|
	|-RVA: 0x29766BC Offset: 0x29766BC VA: 0x29766BC
	|-HashSet<object>.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public virtual void OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29725EC Offset: 0x29725EC VA: 0x29725EC
	|-HashSet<int>.OnDeserialization
	|
	|-RVA: 0x297475C Offset: 0x297475C VA: 0x297475C
	|-HashSet<Int32Enum>.OnDeserialization
	|
	|-RVA: 0x29768AC Offset: 0x29768AC VA: 0x29768AC
	|-HashSet<object>.OnDeserialization
	*/

	// RVA: -1 Offset: -1 Slot: 18
	public bool Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2976B6C Offset: 0x2976B6C VA: 0x2976B6C
	|-HashSet<BillboardText>.Add
	|-HashSet<CanvasCandle>.Add
	|-HashSet<CanvasCandleGraphic>.Add
	|-HashSet<ScrollableAxisChart>.Add
	|-HashSet<CType>.Add
	|-HashSet<SymbolTable.NameHashKey>.Add
	|-HashSet<Name>.Add
	|-HashSet<Action<RenderTargetIdentifier, CommandBuffer>>.Add
	|-HashSet<BindingRestrictions>.Add
	|-HashSet<LabelScopeInfo>.Add
	|-HashSet<ParameterExpression>.Add
	|-HashSet<object>.Add
	|-HashSet<string>.Add
	|-HashSet<Type>.Add
	|-HashSet<AndroidJavaObject>.Add
	|-HashSet<GameObject>.Add
	|-HashSet<Object>.Add
	|-HashSet<PlayableDirector>.Add
	|-HashSet<ProductDescription>.Add
	|-HashSet<Product>.Add
	|-HashSet<ProductDefinition>.Add
	|-HashSet<RTHandle>.Add
	|-HashSet<IClippable>.Add
	|-HashSet<MaskableGraphic>.Add
	|-HashSet<Text>.Add
	|
	|-RVA: 0x2974A1C Offset: 0x2974A1C VA: 0x2974A1C
	|-HashSet<Types.ParticipantStatus>.Add
	|-HashSet<Int32Enum>.Add
	|
	|-RVA: 0x29728AC Offset: 0x29728AC VA: 0x29728AC
	|-HashSet<int>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public void UnionWith(IEnumerable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29728D0 Offset: 0x29728D0 VA: 0x29728D0
	|-HashSet<int>.UnionWith
	|
	|-RVA: 0x2974A40 Offset: 0x2974A40 VA: 0x2974A40
	|-HashSet<Int32Enum>.UnionWith
	|
	|-RVA: 0x2976B90 Offset: 0x2976B90 VA: 0x2976B90
	|-HashSet<object>.UnionWith
	|-HashSet<Product>.UnionWith
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2972BB0 Offset: 0x2972BB0 VA: 0x2972BB0
	|-HashSet<int>.CopyTo
	|
	|-RVA: 0x2974D20 Offset: 0x2974D20 VA: 0x2974D20
	|-HashSet<Int32Enum>.CopyTo
	|
	|-RVA: 0x2976E70 Offset: 0x2976E70 VA: 0x2976E70
	|-HashSet<object>.CopyTo
	|-HashSet<RTHandle>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array, int arrayIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2972BDC Offset: 0x2972BDC VA: 0x2972BDC
	|-HashSet<int>.CopyTo
	|
	|-RVA: 0x2974D4C Offset: 0x2974D4C VA: 0x2974D4C
	|-HashSet<Int32Enum>.CopyTo
	|
	|-RVA: 0x2976E9C Offset: 0x2976E9C VA: 0x2976E9C
	|-HashSet<object>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public int RemoveWhere(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2972DFC Offset: 0x2972DFC VA: 0x2972DFC
	|-HashSet<int>.RemoveWhere
	|
	|-RVA: 0x2974F6C Offset: 0x2974F6C VA: 0x2974F6C
	|-HashSet<Int32Enum>.RemoveWhere
	|
	|-RVA: 0x29770BC Offset: 0x29770BC VA: 0x29770BC
	|-HashSet<object>.RemoveWhere
	|-HashSet<string>.RemoveWhere
	*/

	// RVA: -1 Offset: -1
	public IEqualityComparer<T> get_Comparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2972F4C Offset: 0x2972F4C VA: 0x2972F4C
	|-HashSet<int>.get_Comparer
	|
	|-RVA: 0x29750BC Offset: 0x29750BC VA: 0x29750BC
	|-HashSet<Int32Enum>.get_Comparer
	|
	|-RVA: 0x297720C Offset: 0x297720C VA: 0x297720C
	|-HashSet<object>.get_Comparer
	*/

	// RVA: -1 Offset: -1
	public void TrimExcess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2972F54 Offset: 0x2972F54 VA: 0x2972F54
	|-HashSet<int>.TrimExcess
	|
	|-RVA: 0x29750C4 Offset: 0x29750C4 VA: 0x29750C4
	|-HashSet<Int32Enum>.TrimExcess
	|
	|-RVA: 0x2977214 Offset: 0x2977214 VA: 0x2977214
	|-HashSet<object>.TrimExcess
	*/

	// RVA: -1 Offset: -1
	private void Initialize(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2973120 Offset: 0x2973120 VA: 0x2973120
	|-HashSet<int>.Initialize
	|
	|-RVA: 0x2975290 Offset: 0x2975290 VA: 0x2975290
	|-HashSet<Int32Enum>.Initialize
	|
	|-RVA: 0x29773CC Offset: 0x29773CC VA: 0x29773CC
	|-HashSet<object>.Initialize
	*/

	// RVA: -1 Offset: -1
	private void IncreaseCapacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29731E8 Offset: 0x29731E8 VA: 0x29731E8
	|-HashSet<int>.IncreaseCapacity
	|
	|-RVA: 0x2975358 Offset: 0x2975358 VA: 0x2975358
	|-HashSet<Int32Enum>.IncreaseCapacity
	|
	|-RVA: 0x2977494 Offset: 0x2977494 VA: 0x2977494
	|-HashSet<object>.IncreaseCapacity
	*/

	// RVA: -1 Offset: -1
	private void SetCapacity(int newSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29732C4 Offset: 0x29732C4 VA: 0x29732C4
	|-HashSet<int>.SetCapacity
	|
	|-RVA: 0x2975434 Offset: 0x2975434 VA: 0x2975434
	|-HashSet<Int32Enum>.SetCapacity
	|
	|-RVA: 0x2977570 Offset: 0x2977570 VA: 0x2977570
	|-HashSet<object>.SetCapacity
	*/

	// RVA: -1 Offset: -1
	private bool AddIfNotPresent(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2973400 Offset: 0x2973400 VA: 0x2973400
	|-HashSet<int>.AddIfNotPresent
	|
	|-RVA: 0x2975570 Offset: 0x2975570 VA: 0x2975570
	|-HashSet<Int32Enum>.AddIfNotPresent
	|
	|-RVA: 0x29776AC Offset: 0x29776AC VA: 0x29776AC
	|-HashSet<object>.AddIfNotPresent
	*/

	// RVA: -1 Offset: -1
	private void AddValue(int index, int hashCode, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2973724 Offset: 0x2973724 VA: 0x2973724
	|-HashSet<int>.AddValue
	|
	|-RVA: 0x2975894 Offset: 0x2975894 VA: 0x2975894
	|-HashSet<Int32Enum>.AddValue
	|
	|-RVA: 0x29779A0 Offset: 0x29779A0 VA: 0x29779A0
	|-HashSet<object>.AddValue
	*/

	// RVA: -1 Offset: -1
	private static bool AreEqualityComparersEqual(HashSet<T> set1, HashSet<T> set2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2973800 Offset: 0x2973800 VA: 0x2973800
	|-HashSet<int>.AreEqualityComparersEqual
	|
	|-RVA: 0x2975970 Offset: 0x2975970 VA: 0x2975970
	|-HashSet<Int32Enum>.AreEqualityComparersEqual
	|
	|-RVA: 0x2977A70 Offset: 0x2977A70 VA: 0x2977A70
	|-HashSet<object>.AreEqualityComparersEqual
	*/

	// RVA: -1 Offset: -1
	private int InternalGetHashCode(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x29738E8 Offset: 0x29738E8 VA: 0x29738E8
	|-HashSet<int>.InternalGetHashCode
	|
	|-RVA: 0x2975A58 Offset: 0x2975A58 VA: 0x2975A58
	|-HashSet<Int32Enum>.InternalGetHashCode
	|
	|-RVA: 0x2977B58 Offset: 0x2977B58 VA: 0x2977B58
	|-HashSet<object>.InternalGetHashCode
	*/
}

// Namespace: 
