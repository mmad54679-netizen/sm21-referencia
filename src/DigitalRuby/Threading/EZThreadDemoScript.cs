using UnityEngine;
using UnityEngine.UI;

namespace DigitalRuby.Threading;

public class EZThreadDemoScript : MonoBehaviour
{
	public GameObject CircleSync;

	public GameObject CircleNonSync;

	public Text BackgroundResultLabel;

	private Vector3 circleSyncScale;

	private float circleSyncMultiplier;

	private Vector3 circleNonSyncScale;

	private float circleNonSyncMultiplier;

	private void ScaleCircle(ref Vector3 scale, ref float multiplier)
	{
		throw null;
	}

	private void ScaleSyncThread()
	{
		throw null;
	}

	private void ScaleNonSyncThread()
	{
		throw null;
	}

	private object CalculateRandomNumberInBackgroundThread()
	{
		throw null;
	}

	private void CalculateRandomNumberInBackgroundCompletionOnMainThread(object result)
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void ReloadScene()
	{
		throw null;
	}

	public void CalculateRandomNumberInBackground()
	{
		throw null;
	}

	public EZThreadDemoScript()
	{
		throw null;
	}
}
