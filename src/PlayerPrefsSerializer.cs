using System.Runtime.Serialization.Formatters.Binary;

public abstract class PlayerPrefsSerializer
{
	private static BinaryFormatter bf;

	public static void Save(string prefKey, object serializableObject)
	{
		throw null;
	}

	public static T Load<T>(string prefKey)
	{
		throw null;
	}

	protected PlayerPrefsSerializer()
	{
		throw null;
	}

	static PlayerPrefsSerializer()
	{
		throw null;
	}
}
