using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200013D RID: 317
	public class DebuggingMainMenu : MainMenuSubmenu
	{
		// Token: 0x06000388 RID: 904 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
		public DebuggingMainMenu(Transform container, ModuleList module_list)
			: base(container, module_list)
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000F12A File Offset: 0x0000D32A
		public override void Setup(int player_id)
		{
			this.DrawMainPage(player_id);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000F133 File Offset: 0x0000D333
		private void Write(object txt)
		{
			this.ResultLabel.SetLabel(txt.ToString());
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000F148 File Offset: 0x0000D348
		private void StartNewPage(int player_id, bool main_page = true)
		{
			this.ModuleList.Clear();
			this.ResultLabel = this.AddInfoText("info text");
			if (!main_page)
			{
				this.AddButton("Back", delegate(int i)
				{
					this.DrawMainPage(player_id);
				}, 0, 1f, 0.2f);
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		private void DrawMainPage(int player_id)
		{
			DebuggingMainMenu.<>c__DisplayClass5_0 CS$<>8__locals1 = new DebuggingMainMenu.<>c__DisplayClass5_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.player_id = player_id;
			this.StartNewPage(CS$<>8__locals1.player_id, true);
			if (PlatformSettings.IsSwitch)
			{
				this.AddButton("Switch Specific", delegate(int i)
				{
					CS$<>8__locals1.<>4__this.DrawPageSwitch(CS$<>8__locals1.player_id);
				}, 0, 1f, 0.2f);
			}
			if (Platform.Current.SupportsLeaderboards)
			{
				this.AddButton("Leaderboards", delegate(int i)
				{
					CS$<>8__locals1.<>4__this.DrawPageLeaderboards(CS$<>8__locals1.player_id);
				}, 0, 1f, 0.2f);
			}
			this.AddButton("Open software keyboard", delegate(int i)
			{
				DebuggingMainMenu.<>c__DisplayClass5_0.<<DrawMainPage>b__2>d <<DrawMainPage>b__2>d;
				<<DrawMainPage>b__2>d.<>4__this = CS$<>8__locals1;
				<<DrawMainPage>b__2>d.<>t__builder = AsyncVoidMethodBuilder.Create();
				<<DrawMainPage>b__2>d.<>1__state = -1;
				AsyncVoidMethodBuilder <>t__builder = <<DrawMainPage>b__2>d.<>t__builder;
				<>t__builder.Start<DebuggingMainMenu.<>c__DisplayClass5_0.<<DrawMainPage>b__2>d>(ref <<DrawMainPage>b__2>d);
			}, 0, 1f, 0.2f);
			this.AddButton("Get DLCs", delegate(int i)
			{
				CS$<>8__locals1.<>4__this.ResultLabel.SetLabel(string.Format("Has DLC: {0}", Platform.Current.HasDLC(4293)));
			}, 0, 1f, 0.2f);
			this.AddButton("Controller Check", delegate(int i)
			{
				CS$<>8__locals1.<>4__this.TestControllers(CS$<>8__locals1.player_id);
			}, 0, 1f, 0.2f);
			this.AddButton("Grant Achievement", delegate(int i)
			{
				Platform.Current.UnlockAchievement("OH_NO", new List<PlatformUser> { InputSourceIdentifier.Default.GetPlatformUser(Players.Main.Get(CS$<>8__locals1.player_id).ID) });
			}, 0, 1f, 0.2f);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		private void DrawPageLeaderboards(int player_id)
		{
			this.StartNewPage(player_id, false);
			this.AddButton("Submit leaderboard", delegate(int i)
			{
				Platform.Current.SubmitScore(SpeedrunHelpers.GetCurrentLeaderboard(), 124);
			}, 0, 1f, 0.2f);
			this.AddButton("Get Best leaderboard", async delegate(int i)
			{
				ValueTuple<int, float> valueTuple = await Platform.Current.GetScore(SpeedrunHelpers.GetCurrentLeaderboard(), 0, false, false);
				this.ResultLabel.SetLabel(string.Format("{0} / {1}", valueTuple.Item1, valueTuple.Item2));
			}, 0, 1f, 0.2f);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000F32E File Offset: 0x0000D52E
		private void DrawPageSwitch(int player_id)
		{
			this.StartNewPage(player_id, false);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000F338 File Offset: 0x0000D538
		public void TestControllers(int main_user)
		{
			Dictionary<int, ControllerType> localPlayerControllersDebug = InputSourceIdentifier.Default.GetLocalPlayerControllersDebug();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<int, ControllerType> keyValuePair in localPlayerControllersDebug)
			{
				string text = ((main_user == keyValuePair.Key) ? "!" : "");
				string text2 = (InputSourceIdentifier.Default.IsPlayerDisconnected(keyValuePair.Key) ? "x" : "");
				string bindingName = InputSourceIdentifier.Default.GetBindingName(keyValuePair.Key, Controls.Interact1);
				string tmpicon = GameData.Main.GlobalLocalisation.ControllerIcons.GetTMPIcon(keyValuePair.Value, bindingName);
				ControllerPathMap mapByControl = GameData.Main.GlobalLocalisation.ControllerIcons.GetMapByControl(keyValuePair.Value, bindingName);
				stringBuilder.AppendLine(string.Format("{0} ({1}{2}): {3}/{4}/{5}/{6}", new object[] { keyValuePair.Key, text, text2, keyValuePair.Value, bindingName, mapByControl.Button, tmpicon }));
			}
			this.ResultLabel.SetLabel(stringBuilder.ToString());
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000F488 File Offset: 0x0000D688
		public async void TestKeyboard()
		{
			bool needed = PlatformSettings.UseSoftwareKeyboard;
			Task<ValueTuple<bool, string>> result = Platform.Current.OpenSoftwareKeyboard("Title", 10, "placeholder");
			int ticks = 0;
			while (!result.IsCompleted)
			{
				int num = ticks;
				ticks = num + 1;
				await Task.Delay(100);
			}
			this.ResultLabel.SetLabel(string.Format("SWKB Result {0}, {1} (needed: {2})", ticks.ToString(), result.Result.Item2, needed));
		}

		// Token: 0x04000344 RID: 836
		public LabelElement ResultLabel;
	}
}
