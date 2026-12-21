// namespace: System.Data
// kind: class
// source: dump.cs lines 325976-326696

internal abstract class RBTree<K> : IEnumerable // TypeDefIndex: 5399
{
	// Fields
	private RBTree.TreePage<K>[] _pageTable; // 0x0
	private int[] _pageTableMap; // 0x0
	private int _inUsePageCount; // 0x0
	private int _nextFreePageLine; // 0x0
	public int root; // 0x0
	private int _version; // 0x0
	private int _inUseNodeCount; // 0x0
	private int _inUseSatelliteTreeCount; // 0x0
	private readonly TreeAccessMethod _accessMethod; // 0x0

	// Properties
	public int Count { get; }
	public bool HasDuplicates { get; }
	public K Item { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract int CompareNode(K record1, K record2);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-RBTree<object>.CompareNode
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract int CompareSateliteTreeNode(K record1, K record2);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-RBTree<object>.CompareSateliteTreeNode
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(TreeAccessMethod accessMethod) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289E1C0 Offset: 0x289E1C0 VA: 0x289E1C0
	|-RBTree<DataRow>..ctor
	|-RBTree<object>..ctor
	|
	|-RVA: 0x2898AF0 Offset: 0x2898AF0 VA: 0x2898AF0
	|-RBTree<int>..ctor
	*/

	// RVA: -1 Offset: -1
	private void InitTree() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898B44 Offset: 0x2898B44 VA: 0x2898B44
	|-RBTree<int>.InitTree
	|
	|-RVA: 0x289E214 Offset: 0x289E214 VA: 0x289E214
	|-RBTree<object>.InitTree
	*/

	// RVA: -1 Offset: -1
	private void FreePage(RBTree.TreePage<K> page) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898CB8 Offset: 0x2898CB8 VA: 0x2898CB8
	|-RBTree<int>.FreePage
	|
	|-RVA: 0x289E388 Offset: 0x289E388 VA: 0x289E388
	|-RBTree<object>.FreePage
	*/

	// RVA: -1 Offset: -1
	private RBTree.TreePage<K> AllocPage(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898D50 Offset: 0x2898D50 VA: 0x2898D50
	|-RBTree<int>.AllocPage
	|
	|-RVA: 0x289E420 Offset: 0x289E420 VA: 0x289E420
	|-RBTree<object>.AllocPage
	*/

	// RVA: -1 Offset: -1
	private void MarkPageFull(RBTree.TreePage<K> page) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2899024 Offset: 0x2899024 VA: 0x2899024
	|-RBTree<int>.MarkPageFull
	|
	|-RVA: 0x289E6F4 Offset: 0x289E6F4 VA: 0x289E6F4
	|-RBTree<object>.MarkPageFull
	*/

	// RVA: -1 Offset: -1
	private void MarkPageFree(RBTree.TreePage<K> page) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28990CC Offset: 0x28990CC VA: 0x28990CC
	|-RBTree<int>.MarkPageFree
	|
	|-RVA: 0x289E79C Offset: 0x289E79C VA: 0x289E79C
	|-RBTree<object>.MarkPageFree
	*/

	// RVA: -1 Offset: -1
	private static int GetIntValueFromBitMap(uint bitMap) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2899174 Offset: 0x2899174 VA: 0x2899174
	|-RBTree<int>.GetIntValueFromBitMap
	|
	|-RVA: 0x289E844 Offset: 0x289E844 VA: 0x289E844
	|-RBTree<object>.GetIntValueFromBitMap
	*/

	// RVA: -1 Offset: -1
	private void FreeNode(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28991D4 Offset: 0x28991D4 VA: 0x28991D4
	|-RBTree<int>.FreeNode
	|
	|-RVA: 0x289E8A4 Offset: 0x289E8A4 VA: 0x289E8A4
	|-RBTree<object>.FreeNode
	*/

	// RVA: -1 Offset: -1
	private int GetIndexOfPageWithFreeSlot(bool allocatedPage) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2899340 Offset: 0x2899340 VA: 0x2899340
	|-RBTree<int>.GetIndexOfPageWithFreeSlot
	|
	|-RVA: 0x289EA18 Offset: 0x289EA18 VA: 0x289EA18
	|-RBTree<object>.GetIndexOfPageWithFreeSlot
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289EB9C Offset: 0x289EB9C VA: 0x289EB9C
	|-RBTree<DataRow>.get_Count
	|-RBTree<object>.get_Count
	|
	|-RVA: 0x28994C4 Offset: 0x28994C4 VA: 0x28994C4
	|-RBTree<int>.get_Count
	*/

	// RVA: -1 Offset: -1
	public bool get_HasDuplicates() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28994D0 Offset: 0x28994D0 VA: 0x28994D0
	|-RBTree<int>.get_HasDuplicates
	|
	|-RVA: 0x289EBA8 Offset: 0x289EBA8 VA: 0x289EBA8
	|-RBTree<object>.get_HasDuplicates
	*/

	// RVA: -1 Offset: -1
	private int GetNewNode(K key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28994E0 Offset: 0x28994E0 VA: 0x28994E0
	|-RBTree<int>.GetNewNode
	|
	|-RVA: 0x289EBB8 Offset: 0x289EBB8 VA: 0x289EBB8
	|-RBTree<object>.GetNewNode
	*/

	// RVA: -1 Offset: -1
	private int Successor(int x_id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2899708 Offset: 0x2899708 VA: 0x2899708
	|-RBTree<int>.Successor
	|
	|-RVA: 0x289EDF0 Offset: 0x289EDF0 VA: 0x289EDF0
	|-RBTree<object>.Successor
	*/

	// RVA: -1 Offset: -1
	private bool Successor(ref int nodeId, ref int mainTreeNodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2899800 Offset: 0x2899800 VA: 0x2899800
	|-RBTree<int>.Successor
	|
	|-RVA: 0x289EEE8 Offset: 0x289EEE8 VA: 0x289EEE8
	|-RBTree<object>.Successor
	*/

	// RVA: -1 Offset: -1
	private int Minimum(int x_id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2899968 Offset: 0x2899968 VA: 0x2899968
	|-RBTree<int>.Minimum
	|
	|-RVA: 0x289F050 Offset: 0x289F050 VA: 0x289F050
	|-RBTree<object>.Minimum
	*/

	// RVA: -1 Offset: -1
	private int LeftRotate(int root_id, int x_id, int mainTreeNode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28999F4 Offset: 0x28999F4 VA: 0x28999F4
	|-RBTree<int>.LeftRotate
	|
	|-RVA: 0x289F0DC Offset: 0x289F0DC VA: 0x289F0DC
	|-RBTree<object>.LeftRotate
	*/

	// RVA: -1 Offset: -1
	private int RightRotate(int root_id, int x_id, int mainTreeNode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2899E8C Offset: 0x2899E8C VA: 0x2899E8C
	|-RBTree<int>.RightRotate
	|
	|-RVA: 0x289F574 Offset: 0x289F574 VA: 0x289F574
	|-RBTree<object>.RightRotate
	*/

	// RVA: -1 Offset: -1
	private int RBInsert(int root_id, int x_id, int mainTreeNodeID, int position, bool append) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289A324 Offset: 0x289A324 VA: 0x289A324
	|-RBTree<int>.RBInsert
	|
	|-RVA: 0x289FA0C Offset: 0x289FA0C VA: 0x289FA0C
	|-RBTree<object>.RBInsert
	*/

	// RVA: -1 Offset: -1
	public void UpdateNodeKey(K currentKey, K newKey) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289B170 Offset: 0x289B170 VA: 0x289B170
	|-RBTree<int>.UpdateNodeKey
	|
	|-RVA: 0x28A0860 Offset: 0x28A0860 VA: 0x28A0860
	|-RBTree<object>.UpdateNodeKey
	*/

	// RVA: -1 Offset: -1
	public K DeleteByIndex(int i) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289B224 Offset: 0x289B224 VA: 0x289B224
	|-RBTree<int>.DeleteByIndex
	|
	|-RVA: 0x28A0914 Offset: 0x28A0914 VA: 0x28A0914
	|-RBTree<object>.DeleteByIndex
	*/

	// RVA: -1 Offset: -1
	public int RBDelete(int z_id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A09A8 Offset: 0x28A09A8 VA: 0x28A09A8
	|-RBTree<DataRow>.RBDelete
	|-RBTree<object>.RBDelete
	|
	|-RVA: 0x289B2B8 Offset: 0x289B2B8 VA: 0x289B2B8
	|-RBTree<int>.RBDelete
	*/

	// RVA: -1 Offset: -1
	private int RBDeleteX(int root_id, int z_id, int mainTreeNodeID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289B2EC Offset: 0x289B2EC VA: 0x289B2EC
	|-RBTree<int>.RBDeleteX
	|
	|-RVA: 0x28A09DC Offset: 0x28A09DC VA: 0x28A09DC
	|-RBTree<object>.RBDeleteX
	*/

	// RVA: -1 Offset: -1
	private int RBDeleteFixup(int root_id, int x_id, int px_id, int mainTreeNodeID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289BF58 Offset: 0x289BF58 VA: 0x289BF58
	|-RBTree<int>.RBDeleteFixup
	|
	|-RVA: 0x28A1648 Offset: 0x28A1648 VA: 0x28A1648
	|-RBTree<object>.RBDeleteFixup
	*/

	// RVA: -1 Offset: -1
	private int SearchSubTree(int root_id, K key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289C80C Offset: 0x289C80C VA: 0x289C80C
	|-RBTree<int>.SearchSubTree
	|
	|-RVA: 0x28A1EFC Offset: 0x28A1EFC VA: 0x28A1EFC
	|-RBTree<object>.SearchSubTree
	*/

	// RVA: -1 Offset: -1
	public K get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2008 Offset: 0x28A2008 VA: 0x28A2008
	|-RBTree<DataRow>.get_Item
	|-RBTree<object>.get_Item
	|
	|-RVA: 0x289C918 Offset: 0x289C918 VA: 0x289C918
	|-RBTree<int>.get_Item
	*/

	// RVA: -1 Offset: -1
	private RBTree.NodePath<K> GetNodeByKey(K key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289C96C Offset: 0x289C96C VA: 0x289C96C
	|-RBTree<int>.GetNodeByKey
	|
	|-RVA: 0x28A205C Offset: 0x28A205C VA: 0x28A205C
	|-RBTree<object>.GetNodeByKey
	*/

	// RVA: -1 Offset: -1
	public int GetIndexByKey(K key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289CA90 Offset: 0x289CA90 VA: 0x289CA90
	|-RBTree<int>.GetIndexByKey
	|
	|-RVA: 0x28A214C Offset: 0x28A214C VA: 0x28A214C
	|-RBTree<object>.GetIndexByKey
	*/

	// RVA: -1 Offset: -1
	public int GetIndexByNode(int node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289CAF8 Offset: 0x289CAF8 VA: 0x289CAF8
	|-RBTree<int>.GetIndexByNode
	|
	|-RVA: 0x28A21B4 Offset: 0x28A21B4 VA: 0x28A21B4
	|-RBTree<object>.GetIndexByNode
	*/

	// RVA: -1 Offset: -1
	private int GetIndexByNodePath(RBTree.NodePath<K> path) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289CC00 Offset: 0x289CC00 VA: 0x289CC00
	|-RBTree<int>.GetIndexByNodePath
	|
	|-RVA: 0x28A22BC Offset: 0x28A22BC VA: 0x28A22BC
	|-RBTree<object>.GetIndexByNodePath
	*/

	// RVA: -1 Offset: -1
	private int ComputeIndexByNode(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289CCB0 Offset: 0x289CCB0 VA: 0x289CCB0
	|-RBTree<int>.ComputeIndexByNode
	|
	|-RVA: 0x28A236C Offset: 0x28A236C VA: 0x28A236C
	|-RBTree<object>.ComputeIndexByNode
	*/

	// RVA: -1 Offset: -1
	private int ComputeIndexWithSatelliteByNode(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289CDB4 Offset: 0x289CDB4 VA: 0x289CDB4
	|-RBTree<int>.ComputeIndexWithSatelliteByNode
	|
	|-RVA: 0x28A2470 Offset: 0x28A2470 VA: 0x28A2470
	|-RBTree<object>.ComputeIndexWithSatelliteByNode
	*/

	// RVA: -1 Offset: -1
	private RBTree.NodePath<K> GetNodeByIndex(int userIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289CF1C Offset: 0x289CF1C VA: 0x289CF1C
	|-RBTree<int>.GetNodeByIndex
	|
	|-RVA: 0x28A25D8 Offset: 0x28A25D8 VA: 0x28A25D8
	|-RBTree<object>.GetNodeByIndex
	*/

	// RVA: -1 Offset: -1
	private int ComputeNodeByIndex(int index, out int satelliteRootId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289D010 Offset: 0x289D010 VA: 0x289D010
	|-RBTree<int>.ComputeNodeByIndex
	|
	|-RVA: 0x28A26CC Offset: 0x28A26CC VA: 0x28A26CC
	|-RBTree<object>.ComputeNodeByIndex
	*/

	// RVA: -1 Offset: -1
	private int ComputeNodeByIndex(int x_id, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289D21C Offset: 0x289D21C VA: 0x289D21C
	|-RBTree<int>.ComputeNodeByIndex
	|
	|-RVA: 0x28A28D8 Offset: 0x28A28D8 VA: 0x28A28D8
	|-RBTree<object>.ComputeNodeByIndex
	*/

	// RVA: -1 Offset: -1
	public int Insert(K item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289D2DC Offset: 0x289D2DC VA: 0x289D2DC
	|-RBTree<int>.Insert
	|
	|-RVA: 0x28A2998 Offset: 0x28A2998 VA: 0x28A2998
	|-RBTree<object>.Insert
	*/

	// RVA: -1 Offset: -1
	public int Add(K item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2A08 Offset: 0x28A2A08 VA: 0x28A2A08
	|-RBTree<DataRow>.Add
	|-RBTree<object>.Add
	|
	|-RVA: 0x289D34C Offset: 0x289D34C VA: 0x289D34C
	|-RBTree<int>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2A78 Offset: 0x28A2A78 VA: 0x28A2A78
	|-RBTree<DataRow>.GetEnumerator
	|-RBTree<object>.GetEnumerator
	|
	|-RVA: 0x289D3BC Offset: 0x289D3BC VA: 0x289D3BC
	|-RBTree<int>.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public int IndexOf(int nodeId, K item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2ADC Offset: 0x28A2ADC VA: 0x28A2ADC
	|-RBTree<DataRow>.IndexOf
	|-RBTree<object>.IndexOf
	|
	|-RVA: 0x289D41C Offset: 0x289D41C VA: 0x289D41C
	|-RBTree<int>.IndexOf
	*/

	// RVA: -1 Offset: -1
	public int Insert(int position, K item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2BE8 Offset: 0x28A2BE8 VA: 0x28A2BE8
	|-RBTree<DataRow>.Insert
	|-RBTree<object>.Insert
	|
	|-RVA: 0x289D584 Offset: 0x289D584 VA: 0x289D584
	|-RBTree<int>.Insert
	*/

	// RVA: -1 Offset: -1
	public int InsertAt(int position, K item, bool append) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289D5AC Offset: 0x289D5AC VA: 0x289D5AC
	|-RBTree<int>.InsertAt
	|
	|-RVA: 0x28A2C10 Offset: 0x28A2C10 VA: 0x28A2C10
	|-RBTree<object>.InsertAt
	*/

	// RVA: -1 Offset: -1
	public void RemoveAt(int position) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2C98 Offset: 0x28A2C98 VA: 0x28A2C98
	|-RBTree<DataRow>.RemoveAt
	|-RBTree<object>.RemoveAt
	|
	|-RVA: 0x289D634 Offset: 0x289D634 VA: 0x289D634
	|-RBTree<int>.RemoveAt
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2CBC Offset: 0x28A2CBC VA: 0x28A2CBC
	|-RBTree<DataRow>.Clear
	|-RBTree<object>.Clear
	|
	|-RVA: 0x289D658 Offset: 0x289D658 VA: 0x289D658
	|-RBTree<int>.Clear
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2D00 Offset: 0x28A2D00 VA: 0x28A2D00
	|-RBTree<DataRow>.CopyTo
	|-RBTree<object>.CopyTo
	|
	|-RVA: 0x289D69C Offset: 0x289D69C VA: 0x289D69C
	|-RBTree<int>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(K[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A2E88 Offset: 0x28A2E88 VA: 0x28A2E88
	|-RBTree<DataRow>.CopyTo
	|-RBTree<object>.CopyTo
	|
	|-RVA: 0x289D858 Offset: 0x289D858 VA: 0x289D858
	|-RBTree<int>.CopyTo
	*/

	// RVA: -1 Offset: -1
	private void SetRight(int nodeId, int rightNodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DA0C Offset: 0x289DA0C VA: 0x289DA0C
	|-RBTree<int>.SetRight
	|
	|-RVA: 0x28A303C Offset: 0x28A303C VA: 0x28A303C
	|-RBTree<object>.SetRight
	*/

	// RVA: -1 Offset: -1
	private void SetLeft(int nodeId, int leftNodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DA70 Offset: 0x289DA70 VA: 0x289DA70
	|-RBTree<int>.SetLeft
	|
	|-RVA: 0x28A30A4 Offset: 0x28A30A4 VA: 0x28A30A4
	|-RBTree<object>.SetLeft
	*/

	// RVA: -1 Offset: -1
	private void SetParent(int nodeId, int parentNodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DAD4 Offset: 0x289DAD4 VA: 0x289DAD4
	|-RBTree<int>.SetParent
	|
	|-RVA: 0x28A310C Offset: 0x28A310C VA: 0x28A310C
	|-RBTree<object>.SetParent
	*/

	// RVA: -1 Offset: -1
	private void SetColor(int nodeId, RBTree.NodeColor<K> color) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DB38 Offset: 0x289DB38 VA: 0x289DB38
	|-RBTree<int>.SetColor
	|
	|-RVA: 0x28A3174 Offset: 0x28A3174 VA: 0x28A3174
	|-RBTree<object>.SetColor
	*/

	// RVA: -1 Offset: -1
	private void SetKey(int nodeId, K key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DB9C Offset: 0x289DB9C VA: 0x289DB9C
	|-RBTree<int>.SetKey
	|
	|-RVA: 0x28A31DC Offset: 0x28A31DC VA: 0x28A31DC
	|-RBTree<object>.SetKey
	*/

	// RVA: -1 Offset: -1
	private void SetNext(int nodeId, int nextNodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DC00 Offset: 0x289DC00 VA: 0x289DC00
	|-RBTree<int>.SetNext
	|
	|-RVA: 0x28A3244 Offset: 0x28A3244 VA: 0x28A3244
	|-RBTree<object>.SetNext
	*/

	// RVA: -1 Offset: -1
	private void SetSubTreeSize(int nodeId, int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DC64 Offset: 0x289DC64 VA: 0x289DC64
	|-RBTree<int>.SetSubTreeSize
	|
	|-RVA: 0x28A32AC Offset: 0x28A32AC VA: 0x28A32AC
	|-RBTree<object>.SetSubTreeSize
	*/

	// RVA: -1 Offset: -1
	private void IncreaseSize(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DCC8 Offset: 0x289DCC8 VA: 0x289DCC8
	|-RBTree<int>.IncreaseSize
	|
	|-RVA: 0x28A3314 Offset: 0x28A3314 VA: 0x28A3314
	|-RBTree<object>.IncreaseSize
	*/

	// RVA: -1 Offset: -1
	private void RecomputeSize(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DD34 Offset: 0x289DD34 VA: 0x289DD34
	|-RBTree<int>.RecomputeSize
	|
	|-RVA: 0x28A3384 Offset: 0x28A3384 VA: 0x28A3384
	|-RBTree<object>.RecomputeSize
	*/

	// RVA: -1 Offset: -1
	private void DecreaseSize(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DE98 Offset: 0x289DE98 VA: 0x289DE98
	|-RBTree<int>.DecreaseSize
	|
	|-RVA: 0x28A34EC Offset: 0x28A34EC VA: 0x28A34EC
	|-RBTree<object>.DecreaseSize
	*/

	// RVA: -1 Offset: -1
	public int Right(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DF04 Offset: 0x289DF04 VA: 0x289DF04
	|-RBTree<int>.Right
	|
	|-RVA: 0x28A355C Offset: 0x28A355C VA: 0x28A355C
	|-RBTree<object>.Right
	*/

	// RVA: -1 Offset: -1
	public int Left(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DF68 Offset: 0x289DF68 VA: 0x289DF68
	|-RBTree<int>.Left
	|
	|-RVA: 0x28A35C4 Offset: 0x28A35C4 VA: 0x28A35C4
	|-RBTree<object>.Left
	*/

	// RVA: -1 Offset: -1
	public int Parent(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289DFCC Offset: 0x289DFCC VA: 0x289DFCC
	|-RBTree<int>.Parent
	|
	|-RVA: 0x28A362C Offset: 0x28A362C VA: 0x28A362C
	|-RBTree<object>.Parent
	*/

	// RVA: -1 Offset: -1
	private RBTree.NodeColor<K> color(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289E030 Offset: 0x289E030 VA: 0x289E030
	|-RBTree<int>.color
	|
	|-RVA: 0x28A3694 Offset: 0x28A3694 VA: 0x28A3694
	|-RBTree<object>.color
	*/

	// RVA: -1 Offset: -1
	public int Next(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289E094 Offset: 0x289E094 VA: 0x289E094
	|-RBTree<int>.Next
	|
	|-RVA: 0x28A36FC Offset: 0x28A36FC VA: 0x28A36FC
	|-RBTree<object>.Next
	*/

	// RVA: -1 Offset: -1
	public int SubTreeSize(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289E0F8 Offset: 0x289E0F8 VA: 0x289E0F8
	|-RBTree<int>.SubTreeSize
	|
	|-RVA: 0x28A3764 Offset: 0x28A3764 VA: 0x28A3764
	|-RBTree<object>.SubTreeSize
	*/

	// RVA: -1 Offset: -1
	public K Key(int nodeId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289E15C Offset: 0x289E15C VA: 0x289E15C
	|-RBTree<int>.Key
	|
	|-RVA: 0x28A37CC Offset: 0x28A37CC VA: 0x28A37CC
	|-RBTree<object>.Key
	*/
}

// Namespace: 
