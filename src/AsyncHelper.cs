using System;
using System.Threading.Tasks;

public static class AsyncHelper
{
	private static readonly TaskFactory _taskFactory;

	public static TResult RunSync<TResult>(Func<Task<TResult>> func)
	{
		throw null;
	}

	public static void RunSync(Func<Task> func)
	{
		throw null;
	}

	static AsyncHelper()
	{
		throw null;
	}
}
