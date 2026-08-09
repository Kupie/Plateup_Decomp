using System;
using System.IO;
using System.Threading.Tasks;
using Platforms;
using Platforms.BackCompatibility;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000007 RID: 7
	public static class Persistence
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002088 File Offset: 0x00000288
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
		private static void InitOnLoad()
		{
			Platform platform = Platform.Current;
			SaveStorage<Nothing> saveStorage = new SaveStorage<Nothing>(platform, "Profile");
			SaveStorage<ProgressInfo> saveStorage2 = new SaveStorage<ProgressInfo>(platform, "Progress");
			SaveStorage<Nothing>[] array = new SaveStorage<Nothing>[5];
			for (int i = 0; i < array.Length; i++)
			{
				string text = Path.Combine("Full", (i + 1).ToString());
				array[i] = new SaveStorage<Nothing>(platform, text);
			}
			Persistence.Profile = new ProfileSaveSystem(saveStorage);
			Persistence.Progress = new PackProgressionSaveSystem(saveStorage2);
			Persistence.FullWorld = new FullWorldSaveSystem(array, Persistence.Progress);
			PostLoadingInstructionManager.RegisterPostLoadingTasks(InstructionGroup.Dependent, new ValueTuple<Func<Task>, string>[]
			{
				new ValueTuple<Func<Task>, string>(new Func<Task>(ImportFileSystemInMemorySave.ConvertOldData), "Convert FSIM")
			});
			PostLoadingInstructionManager.RegisterPostLoadingTasks(InstructionGroup.LoadFiles, new ValueTuple<Func<Task>, string>[]
			{
				new ValueTuple<Func<Task>, string>(new Func<Task>(Persistence.Profile.Initialise), "Profile Persistence"),
				new ValueTuple<Func<Task>, string>(new Func<Task>(Persistence.Progress.Initialise), "Progress Persistence"),
				new ValueTuple<Func<Task>, string>(new Func<Task>(Persistence.FullWorld.Initialise), "FullWorld Persistence")
			});
			if (PlatformSettings.UseFileForPreferences)
			{
				Persistence.PreferencesFile = new SaveStorage<Nothing>(platform, "Preferences");
				InstructionGroup instructionGroup = InstructionGroup.LoadFiles;
				ValueTuple<Func<Task>, string>[] array2 = new ValueTuple<Func<Task>, string>[1];
				array2[0] = new ValueTuple<Func<Task>, string>(async delegate
				{
					await Persistence.PreferencesFile.Initialise(null);
				}, "Preferences");
				PostLoadingInstructionManager.RegisterPostLoadingTasks(instructionGroup, array2);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002204 File Offset: 0x00000404
		public static async Task PostInit()
		{
			await ImportFileSystemInMemorySave.ConvertOldData();
			await Task.WhenAll(new Task[]
			{
				Persistence.Profile.Initialise(),
				Persistence.Progress.Initialise(),
				Persistence.FullWorld.Initialise()
			});
		}

		// Token: 0x0400000B RID: 11
		private const int MultiSaveCount = 5;

		// Token: 0x0400000C RID: 12
		public static ProfileSaveSystem Profile;

		// Token: 0x0400000D RID: 13
		public static PackProgressionSaveSystem Progress;

		// Token: 0x0400000E RID: 14
		public static FullWorldSaveSystem FullWorld;

		// Token: 0x0400000F RID: 15
		public static SaveStorage<Nothing> PreferencesFile;
	}
}
