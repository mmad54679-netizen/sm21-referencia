// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244122-244190

internal class BlockExpressionList : IList<Expression>, ICollection<Expression>, IEnumerable<Expression>, IEnumerable // TypeDefIndex: 3179
{
	// Fields
	private readonly BlockExpression _block; // 0x10
	private readonly Expression _arg0; // 0x18

	// Properties
	public Expression Item { get; set; }
	public int Count { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA5B4 Offset: 0xDAA5B4 VA: 0xDAA5B4
	public bool IsReadOnly { get; }

	// Methods

	// RVA: 0x22C0C88 Offset: 0x22C0C88 VA: 0x22C0C88
	internal void .ctor(BlockExpression provider, Expression arg0) { }

	// RVA: 0x22C0CC0 Offset: 0x22C0CC0 VA: 0x22C0CC0 Slot: 6
	public int IndexOf(Expression item) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7F64 Offset: 0xDA7F64 VA: 0xDA7F64
	// RVA: 0x22C0D54 Offset: 0x22C0D54 VA: 0x22C0D54 Slot: 7
	public void Insert(int index, Expression item) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7F74 Offset: 0xDA7F74 VA: 0xDA7F74
	// RVA: 0x22C0D98 Offset: 0x22C0D98 VA: 0x22C0D98 Slot: 8
	public void RemoveAt(int index) { }

	// RVA: 0x22C0DDC Offset: 0x22C0DDC VA: 0x22C0DDC Slot: 4
	public Expression get_Item(int index) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7F84 Offset: 0xDA7F84 VA: 0xDA7F84
	// RVA: 0x22C0E08 Offset: 0x22C0E08 VA: 0x22C0E08 Slot: 5
	public void set_Item(int index, Expression value) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7F94 Offset: 0xDA7F94 VA: 0xDA7F94
	// RVA: 0x22C0E4C Offset: 0x22C0E4C VA: 0x22C0E4C Slot: 11
	public void Add(Expression item) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7FA4 Offset: 0xDA7FA4 VA: 0xDA7FA4
	// RVA: 0x22C0E90 Offset: 0x22C0E90 VA: 0x22C0E90 Slot: 12
	public void Clear() { }

	// RVA: 0x22C0ED4 Offset: 0x22C0ED4 VA: 0x22C0ED4 Slot: 13
	public bool Contains(Expression item) { }

	// RVA: 0x22C0EF0 Offset: 0x22C0EF0 VA: 0x22C0EF0 Slot: 14
	public void CopyTo(Expression[] array, int index) { }

	// RVA: 0x22C108C Offset: 0x22C108C VA: 0x22C108C Slot: 9
	public int get_Count() { }

	// RVA: 0x22C10AC Offset: 0x22C10AC VA: 0x22C10AC Slot: 10
	public bool get_IsReadOnly() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7FB4 Offset: 0xDA7FB4 VA: 0xDA7FB4
	// RVA: 0x22C10F0 Offset: 0x22C10F0 VA: 0x22C10F0 Slot: 15
	public bool Remove(Expression item) { }

	[IteratorStateMachineAttribute] // RVA: 0xDA7FC4 Offset: 0xDA7FC4 VA: 0xDA7FC4
	// RVA: 0x22C1134 Offset: 0x22C1134 VA: 0x22C1134 Slot: 16
	public IEnumerator<Expression> GetEnumerator() { }

	// RVA: 0x22C11D0 Offset: 0x22C11D0 VA: 0x22C11D0 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA5614 Offset: 0xDA5614 VA: 0xDA5614
