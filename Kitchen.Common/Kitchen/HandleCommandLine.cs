using System;
using System.Linq;
using System.Threading.Tasks;
using Kitchen.NetworkSupport;
using KitchenData;
using Platforms;

namespace Kitchen
{
	// Token: 0x02000328 RID: 808
	public static class HandleCommandLine
	{
		// Token: 0x060009C7 RID: 2503 RVA: 0x0002B3AC File Offset: 0x000295AC
		public static Locale ParseForLocale(string[] args = null)
		{
			if (args == null)
			{
				args = Environment.GetCommandLineArgs();
			}
			for (int i = 0; i < args.Length - 1; i++)
			{
				if (!(args[i] != "-lang"))
				{
					string text = args[i + 1];
					foreach (Locale locale in Enum.GetValues(typeof(Locale)).Cast<Locale>())
					{
						if (locale.ToString().ToLower() == text.ToLower())
						{
							return locale;
						}
					}
				}
			}
			Locale locale2;
			if (Enum.TryParse<Locale>(Platform.Current.GetLocale(), out locale2))
			{
				return locale2;
			}
			return Locale.Default;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0002B470 File Offset: 0x00029670
		public static async Task<INetworkTarget> ParseForConnectionTarget(string[] args = null)
		{
			if (args == null)
			{
				args = Environment.GetCommandLineArgs();
			}
			for (int i = 0; i < args.Length - 1; i++)
			{
				if (!(args[i] != "-join"))
				{
					return await NetworkServices.CreateTargetFromJoinCode(JoinCode.CreateFromRemote(args[i + 1]));
				}
			}
			return null;
		}

		// Token: 0x040008A6 RID: 2214
		public const string JOIN_COMMAND_KEY = "-join";
	}
}
