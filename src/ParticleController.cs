using UnityEngine;

public class ParticleController : MonoBehaviour
{
	public enum ParticleTarget
	{
		CASH,
		COINS,
		TOKEN,
		MANAGER,
		VIP,
		BOOSTFITNESS,
		BOOSTMORALE,
		BOOSTINJURY,
		BOOSTSUSPENSION,
		BOOSTMAINSCREEN
	}

	private ParticleSystem pSystem;

	private ParticleSystem.Particle[] particles;

	public Transform pointToMoveTo;

	private float timer;

	private float lerpT;

	public ParticleTarget target;

	private void Start()
	{
		throw null;
	}

	private void LateUpdate()
	{
		throw null;
	}

	public ParticleController()
	{
		throw null;
	}
}
