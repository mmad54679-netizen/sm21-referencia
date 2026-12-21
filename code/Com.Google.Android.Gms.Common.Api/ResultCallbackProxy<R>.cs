// namespace: Com.Google.Android.Gms.Common.Api
// kind: class
// source: dump.cs lines 556268-556310

public abstract class ResultCallbackProxy<R> : JavaInterfaceProxy, ResultCallback<R> // TypeDefIndex: 11029
{
	// Fields
	private const string CLASS_NAME = "com/google/android/gms/common/api/ResultCallback";

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2044688 Offset: 0x2044688 VA: 0x2044688
	|-ResultCallbackProxy<Stats_LoadPlayerStatsResultObject>..ctor
	|-ResultCallbackProxy<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void OnResult(R arg_Result_1);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ResultCallbackProxy<object>.OnResult
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void onResult(R arg_Result_1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20446E4 Offset: 0x20446E4 VA: 0x20446E4
	|-ResultCallbackProxy<Stats_LoadPlayerStatsResultObject>.onResult
	|-ResultCallbackProxy<object>.onResult
	*/

	// RVA: -1 Offset: -1
	public void onResult(AndroidJavaObject arg_Result_1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2044700 Offset: 0x2044700 VA: 0x2044700
	|-ResultCallbackProxy<object>.onResult
	*/
}

// Namespace: Com.Google.Android.Gms.Common.Api
