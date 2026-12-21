// namespace: (global)
// kind: class
// source: dump.cs lines 368948-368965

private sealed class ExpressionBinder.PfnBindBinOp : MulticastDelegate // TypeDefIndex: 6533
{
	// Methods

	// RVA: 0x20BD8F8 Offset: 0x20BD8F8 VA: 0x20BD8F8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20BD908 Offset: 0x20BD908 VA: 0x20BD908 Slot: 12
	public virtual Expr Invoke(ExpressionKind ek, EXPRFLAG flags, Expr op1, Expr op2) { }

	// RVA: 0x20BDBE0 Offset: 0x20BDBE0 VA: 0x20BDBE0 Slot: 13
	public virtual IAsyncResult BeginInvoke(ExpressionKind ek, EXPRFLAG flags, Expr op1, Expr op2, AsyncCallback callback, object object) { }

	// RVA: 0x20BDC9C Offset: 0x20BDC9C VA: 0x20BDC9C Slot: 14
	public virtual Expr EndInvoke(IAsyncResult result) { }
}

// Namespace: 
