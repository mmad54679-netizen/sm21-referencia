using UnityEngine;

public class AsyncImageController : MonoBehaviour
{
	public static AsyncImageController instance;

	public Texture2D defaultBadge;

	private Texture2D homeBadge;

	private Texture2D awayBadge;

	public Texture2D HomeBadge
	{
		get
		{
			throw null;
		}
	}

	public Texture2D AwayBadge
	{
		get
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	public void LoadHomeBadge(short clubID)
	{
		throw null;
	}

	public void LoadAwayBadge(short clubID)
	{
		throw null;
	}

	public AsyncImageController()
	{
		throw null;
	}
}
