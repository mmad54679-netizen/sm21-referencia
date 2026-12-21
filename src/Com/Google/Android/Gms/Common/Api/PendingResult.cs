using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common.Api;

public class PendingResult<R> : JavaObjWrapper where R : Result
{
	private const string CLASS_NAME = "com/google/android/gms/common/api/PendingResult";

	public PendingResult(IntPtr ptr)
	{
		throw null;
	}

	public PendingResult()
	{
		throw null;
	}

	public R await(long arg_long_1, object arg_object_2)
	{
		throw null;
	}

	public R await()
	{
		throw null;
	}

	public bool isCanceled()
	{
		throw null;
	}

	public void cancel()
	{
		throw null;
	}

	public void setResultCallback(ResultCallback<R> arg_ResultCallback_1)
	{
		throw null;
	}

	public void setResultCallback(ResultCallback<R> arg_ResultCallback_1, long arg_long_2, object arg_object_3)
	{
		throw null;
	}
}
