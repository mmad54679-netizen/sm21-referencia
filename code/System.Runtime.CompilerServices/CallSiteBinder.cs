// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 257054-257120

public abstract class CallSiteBinder // TypeDefIndex: 3678
{
	// Fields
	internal Dictionary<Type, object> Cache; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA6B6C Offset: 0xDA6B6C VA: 0xDA6B6C
	private static readonly LabelTarget <UpdateLabel>k__BackingField; // 0x0

	// Properties
	public static LabelTarget UpdateLabel { get; }

	// Methods

	// RVA: 0x2B3802C Offset: 0x2B3802C VA: 0x2B3802C
	protected void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA99B4 Offset: 0xDA99B4 VA: 0xDA99B4
	// RVA: 0x2B38034 Offset: 0x2B38034 VA: 0x2B38034
	public static LabelTarget get_UpdateLabel() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract Expression Bind(object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel);

	// RVA: -1 Offset: -1 Slot: 5
	public virtual T BindDelegate<T>(CallSite<T> site, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723028 Offset: 0x1723028 VA: 0x1723028
	|-CallSiteBinder.BindDelegate<object>
	*/

	// RVA: -1 Offset: -1
	internal T BindCore<T>(CallSite<T> site, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1722ED0 Offset: 0x1722ED0 VA: 0x1722ED0
	|-CallSiteBinder.BindCore<object>
	*/

	// RVA: -1 Offset: -1
	protected void CacheTarget<T>(T target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C5D98C Offset: 0x1C5D98C VA: 0x1C5D98C
	|-CallSiteBinder.CacheTarget<object>
	*/

	// RVA: -1 Offset: -1
	private static Expression<T> Stitch<T>(Expression binding, CallSiteBinder.LambdaSignature<T> signature) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB8F58 Offset: 0x1FB8F58 VA: 0x1FB8F58
	|-CallSiteBinder.Stitch<object>
	*/

	// RVA: -1 Offset: -1
	internal RuleCache<T> GetRuleCache<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191FCC8 Offset: 0x191FCC8 VA: 0x191FCC8
	|-CallSiteBinder.GetRuleCache<object>
	*/

	// RVA: 0x2B3809C Offset: 0x2B3809C VA: 0x2B3809C
	private static void .cctor() { }
}

// Namespace: 
