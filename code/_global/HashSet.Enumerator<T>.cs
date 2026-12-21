// namespace: (global)
// kind: struct
// source: dump.cs lines 260514-260643

public struct HashSet.Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 3740
{
	// Fields
	private HashSet<T> _set; // 0x0
	private int _index; // 0x0
	private int _version; // 0x0
	private T _current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(HashSet<T> set) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF608A8 Offset: 0xF608A8 VA: 0xF608A8
	|-HashSet.Enumerator<int>..ctor
	|
	|-RVA: 0xF608F0 Offset: 0xF608F0 VA: 0xF608F0
	|-HashSet.Enumerator<Int32Enum>..ctor
	|
	|-RVA: 0xF60938 Offset: 0xF60938 VA: 0xF60938
	|-HashSet.Enumerator<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF60960 Offset: 0xF60960 VA: 0xF60960
	|-HashSet.Enumerator<BillboardText>.Dispose
	|-HashSet.Enumerator<LabelScopeInfo>.Dispose
	|-HashSet.Enumerator<ParameterExpression>.Dispose
	|-HashSet.Enumerator<object>.Dispose
	|-HashSet.Enumerator<string>.Dispose
	|-HashSet.Enumerator<Object>.Dispose
	|-HashSet.Enumerator<Product>.Dispose
	|-HashSet.Enumerator<ProductDefinition>.Dispose
	|-HashSet.Enumerator<IClippable>.Dispose
	|-HashSet.Enumerator<MaskableGraphic>.Dispose
	|-HashSet.Enumerator<Text>.Dispose
	|
	|-RVA: 0xF608CC Offset: 0xF608CC VA: 0xF608CC
	|-HashSet.Enumerator<int>.Dispose
	|
	|-RVA: 0xF60914 Offset: 0xF60914 VA: 0xF60914
	|-HashSet.Enumerator<Int32Enum>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF60964 Offset: 0xF60964 VA: 0xF60964
	|-HashSet.Enumerator<BillboardText>.MoveNext
	|-HashSet.Enumerator<LabelScopeInfo>.MoveNext
	|-HashSet.Enumerator<ParameterExpression>.MoveNext
	|-HashSet.Enumerator<object>.MoveNext
	|-HashSet.Enumerator<string>.MoveNext
	|-HashSet.Enumerator<Object>.MoveNext
	|-HashSet.Enumerator<Product>.MoveNext
	|-HashSet.Enumerator<ProductDefinition>.MoveNext
	|-HashSet.Enumerator<IClippable>.MoveNext
	|-HashSet.Enumerator<MaskableGraphic>.MoveNext
	|-HashSet.Enumerator<Text>.MoveNext
	|
	|-RVA: 0xF608D0 Offset: 0xF608D0 VA: 0xF608D0
	|-HashSet.Enumerator<int>.MoveNext
	|
	|-RVA: 0xF60918 Offset: 0xF60918 VA: 0xF60918
	|-HashSet.Enumerator<Int32Enum>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF6096C Offset: 0xF6096C VA: 0xF6096C
	|-HashSet.Enumerator<BillboardText>.get_Current
	|-HashSet.Enumerator<string>.get_Current
	|-HashSet.Enumerator<Object>.get_Current
	|-HashSet.Enumerator<Product>.get_Current
	|-HashSet.Enumerator<ProductDefinition>.get_Current
	|-HashSet.Enumerator<IClippable>.get_Current
	|-HashSet.Enumerator<MaskableGraphic>.get_Current
	|-HashSet.Enumerator<Text>.get_Current
	|-HashSet.Enumerator<LabelScopeInfo>.get_Current
	|-HashSet.Enumerator<ParameterExpression>.get_Current
	|-HashSet.Enumerator<object>.get_Current
	|
	|-RVA: 0xF608D8 Offset: 0xF608D8 VA: 0xF608D8
	|-HashSet.Enumerator<int>.get_Current
	|
	|-RVA: 0xF60920 Offset: 0xF60920 VA: 0xF60920
	|-HashSet.Enumerator<Int32Enum>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF608E0 Offset: 0xF608E0 VA: 0xF608E0
	|-HashSet.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF60928 Offset: 0xF60928 VA: 0xF60928
	|-HashSet.Enumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF60974 Offset: 0xF60974 VA: 0xF60974
	|-HashSet.Enumerator<object>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF608E8 Offset: 0xF608E8 VA: 0xF608E8
	|-HashSet.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF60930 Offset: 0xF60930 VA: 0xF60930
	|-HashSet.Enumerator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF6097C Offset: 0xF6097C VA: 0xF6097C
	|-HashSet.Enumerator<object>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: System.Collections.Generic
