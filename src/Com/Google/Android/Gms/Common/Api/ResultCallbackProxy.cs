using Google.Developers;
using UnityEngine;

namespace Com.Google.Android.Gms.Common.Api;

public abstract class ResultCallbackProxy<R> : JavaInterfaceProxy, ResultCallback<R> where R : Result
{
	private const string CLASS_NAME = "com/google/android/gms/common/api/ResultCallback";

	public ResultCallbackProxy()
	{
		throw null;
	}

	public abstract void OnResult(R arg_Result_1);

	public void onResult(R arg_Result_1)
	{
		throw null;
	}

	public void onResult(AndroidJavaObject arg_Result_1)
	{
		throw null;
	}
}
