using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal abstract class BaseReferenceHolder : IDisposable
{
	private static Dictionary<HandleRef, BaseReferenceHolder> _refs;

	private HandleRef mSelfPointer;

	protected bool IsDisposed()
	{
		throw null;
	}

	protected HandleRef SelfPtr()
	{
		throw null;
	}

	public BaseReferenceHolder(IntPtr pointer)
	{
		throw null;
	}

	protected abstract void CallDispose(HandleRef selfPointer);

	~BaseReferenceHolder()
	{
		throw null;
	}

	public void Dispose()
	{
		throw null;
	}

	internal IntPtr AsPointer()
	{
		throw null;
	}

	private void Dispose(bool fromFinalizer)
	{
		throw null;
	}

	internal void ReferToMe()
	{
		throw null;
	}

	internal void ForgetMe()
	{
		throw null;
	}

	static BaseReferenceHolder()
	{
		throw null;
	}
}
