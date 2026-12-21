// namespace: (global)
// kind: class
// source: dump.cs lines 368966-368983

private sealed class ExpressionBinder.PfnBindUnaOp : MulticastDelegate // TypeDefIndex: 6534
{
	// Methods

	// RVA: 0x20BDCA8 Offset: 0x20BDCA8 VA: 0x20BDCA8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20BDCB8 Offset: 0x20BDCB8 VA: 0x20BDCB8 Slot: 12
	public virtual Expr Invoke(ExpressionKind ek, EXPRFLAG flags, Expr op) { }

	// RVA: 0x20BDF70 Offset: 0x20BDF70 VA: 0x20BDF70 Slot: 13
	public virtual IAsyncResult BeginInvoke(ExpressionKind ek, EXPRFLAG flags, Expr op, AsyncCallback callback, object object) { }

	// RVA: 0x20BE028 Offset: 0x20BE028 VA: 0x20BE028 Slot: 14
	public virtual Expr EndInvoke(IAsyncResult result) { }
}

// Namespace: 
