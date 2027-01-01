using Storm.Api.Launchers;
using Storm.Api.Logs.Appenders;

namespace Storm.Api.Sample;

public class Program
{
	public static void Main(string[] args)
	{
		DefaultLauncherOptions.UseVault = false;
		DefaultLauncherOptions.SetDatabaseDebug = false;
		// The few OrmLite tables of this sample fit in the free quota of ServiceStack.
		DefaultLauncherOptions.SkipOrmLiteLicenseCheck = true;
		TimestampLogAppender.DefaultTimestampFieldName = "@timestamp";

		DefaultLauncher<Startup>.RunWebHost(args);
	}
}