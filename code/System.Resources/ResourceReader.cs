// namespace: System.Resources
// kind: class
// source: dump.cs lines 61556-61655

public sealed class ResourceReader : IResourceReader, IEnumerable, IDisposable // TypeDefIndex: 492
{
	// Fields
	private BinaryReader _store; // 0x10
	internal Dictionary<string, ResourceLocator> _resCache; // 0x18
	private long _nameSectionOffset; // 0x20
	private long _dataSectionOffset; // 0x28
	private int[] _nameHashes; // 0x30
	private int* _nameHashesPtr; // 0x38
	private int[] _namePositions; // 0x40
	private int* _namePositionsPtr; // 0x48
	private RuntimeType[] _typeTable; // 0x50
	private int[] _typeNamePositions; // 0x58
	private BinaryFormatter _objFormatter; // 0x60
	private int _numResources; // 0x68
	private UnmanagedMemoryStream _ums; // 0x70
	private int _version; // 0x78

	// Methods

	// RVA: 0x23E7758 Offset: 0x23E7758 VA: 0x23E7758
	internal void .ctor(Stream stream, Dictionary<string, ResourceLocator> resCache) { }

	// RVA: 0x23E79A8 Offset: 0x23E79A8 VA: 0x23E79A8 Slot: 4
	public void Close() { }

	// RVA: 0x23E7A3C Offset: 0x23E7A3C VA: 0x23E7A3C Slot: 7
	public void Dispose() { }

	// RVA: 0x23E79F0 Offset: 0x23E79F0 VA: 0x23E79F0
	private void Dispose(bool disposing) { }

	// RVA: 0x23E7A84 Offset: 0x23E7A84 VA: 0x23E7A84
	internal static int ReadUnalignedI4(int* p) { }

	// RVA: 0x23E7A8C Offset: 0x23E7A8C VA: 0x23E7A8C
	private void SkipString() { }

	// RVA: 0x23E7B64 Offset: 0x23E7B64 VA: 0x23E7B64
	private int GetNameHash(int index) { }

	// RVA: 0x23E7BB4 Offset: 0x23E7BB4 VA: 0x23E7BB4
	private int GetNamePosition(int index) { }

	// RVA: 0x23E7D08 Offset: 0x23E7D08 VA: 0x23E7D08 Slot: 6
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x23E7D0C Offset: 0x23E7D0C VA: 0x23E7D0C Slot: 5
	public IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x23E7E0C Offset: 0x23E7E0C VA: 0x23E7E0C
	internal ResourceReader.ResourceEnumerator GetEnumeratorInternal() { }

	// RVA: 0x23E7E7C Offset: 0x23E7E7C VA: 0x23E7E7C
	internal int FindPosForResource(string name) { }

	// RVA: 0x23E8240 Offset: 0x23E8240 VA: 0x23E8240
	private bool CompareStringEqualsName(string name) { }

	// RVA: 0x23E8458 Offset: 0x23E8458 VA: 0x23E8458
	private string AllocateStringForNameIndex(int index, out int dataOffset) { }

	// RVA: 0x23E8D0C Offset: 0x23E8D0C VA: 0x23E8D0C
	private object GetValueForNameIndex(int index) { }

	// RVA: 0x23E921C Offset: 0x23E921C VA: 0x23E921C
	internal string LoadString(int pos) { }

	// RVA: 0x23E9838 Offset: 0x23E9838 VA: 0x23E9838
	internal object LoadObject(int pos) { }

	// RVA: 0x23E9870 Offset: 0x23E9870 VA: 0x23E9870
	internal object LoadObject(int pos, out ResourceTypeCode typeCode) { }

	// RVA: 0x23E8FAC Offset: 0x23E8FAC VA: 0x23E8FAC
	internal object LoadObjectV1(int pos) { }

	// RVA: 0x23E9910 Offset: 0x23E9910 VA: 0x23E9910
	private object _LoadObjectV1(int pos) { }

	// RVA: 0x23E90E0 Offset: 0x23E90E0 VA: 0x23E90E0
	internal object LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	// RVA: 0x23EA260 Offset: 0x23EA260 VA: 0x23EA260
	private object _LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	// RVA: 0x23EA078 Offset: 0x23EA078 VA: 0x23EA078
	private object DeserializeObject(int typeIndex) { }

	// RVA: 0x23E7838 Offset: 0x23E7838 VA: 0x23E7838
	private void ReadResources() { }

	// RVA: 0x23EA8C8 Offset: 0x23EA8C8 VA: 0x23EA8C8
	private void _ReadResources() { }

	// RVA: 0x23E94D8 Offset: 0x23E94D8 VA: 0x23E94D8
	private RuntimeType FindType(int typeIndex) { }
}

// Namespace: 
