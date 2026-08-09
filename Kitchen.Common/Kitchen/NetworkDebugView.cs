using System;
using System.Collections.Generic;
using System.Text;
using Kitchen.NetworkSupport;
using LiveSplit;
using Platforms;
using TMPro;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200015B RID: 347
	public class NetworkDebugView : MonoBehaviour
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x00011308 File Offset: 0x0000F508
		private void Update()
		{
			if (NetworkDebugView.DisplayMode == NetworkDebugView.Mode.Off)
			{
				return;
			}
			if (Time.realtimeSinceStartup < this.LastUpdateTime + 0.1f)
			{
				return;
			}
			this.LastUpdateTime = Time.realtimeSinceStartup;
			NetworkDebugView.DebugViewData debugViewData = NetworkDebugView.DebugViewData.New();
			if (!debugViewData.IsChangedFrom(this.Data) && NetworkDebugView.DisplayMode == NetworkDebugView.Mode.Default)
			{
				return;
			}
			this.Data = debugViewData;
			this.Redraw();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00011368 File Offset: 0x0000F568
		private void Redraw()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (NetworkDebugView.DisplayMode == NetworkDebugView.Mode.Achievements)
			{
				stringBuilder.AppendLine(this.GetAchievementLog());
			}
			if (NetworkDebugView.DisplayMode == NetworkDebugView.Mode.Debug)
			{
				stringBuilder.AppendLine(this.GetEventLog());
			}
			if (NetworkDebugView.DisplayMode == NetworkDebugView.Mode.Debug || NetworkDebugView.DisplayMode == NetworkDebugView.Mode.FPS)
			{
				try
				{
					RouterManager existingSystem = World.DefaultGameObjectInjectionWorld.GetExistingSystem<RouterManager>();
					stringBuilder.AppendLine(this.UpdateUsingWorld(existingSystem));
				}
				catch (Exception ex)
				{
					stringBuilder.AppendLine(string.Format("Failed to get world ({0})", ex));
				}
			}
			if (NetworkDebugView.DisplayMode == NetworkDebugView.Mode.FPS || NetworkDebugView.DisplayMode == NetworkDebugView.Mode.Debug)
			{
				stringBuilder.AppendLine(this.GetFPSString());
			}
			if (this.Data.LiveSplitEnabled)
			{
				if (this.Data.LiveSplitConnected)
				{
					stringBuilder.AppendLine("LiveSplit ready");
				}
				else
				{
					stringBuilder.AppendLine(string.Format("<color=#ff0000>LiveSplit not connected (check the server component is running on port {0}. Disable LiveSplit to prevent stuttering)</color>", 16834));
				}
			}
			this.Text.text = stringBuilder.ToString();
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00011468 File Offset: 0x0000F668
		private string UpdateUsingWorld(RouterManager manager)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (manager == null)
			{
				return "Manager doesn't exist";
			}
			foreach (IViewRouter viewRouter in manager.Routers)
			{
				NetworkRouter networkRouter = viewRouter as NetworkRouter;
				if (networkRouter != null)
				{
					foreach (INetworkTransport networkTransport in networkRouter.Transports)
					{
						stringBuilder.AppendLine(this.GetDetailsOf(networkTransport));
						stringBuilder.AppendLine();
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00011524 File Offset: 0x0000F724
		private string GetDetailsOf(INetworkTransport transport)
		{
			return transport.GetDebugInfo();
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001152C File Offset: 0x0000F72C
		private string GetEventLog()
		{
			IEnumerable<LoggedEvent<string>> enumerable = EventLog.Default.Tail(20);
			return string.Join<LoggedEvent<string>>("\n", enumerable);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00011554 File Offset: 0x0000F754
		private string GetAchievementLog()
		{
			IEnumerable<LoggedEvent<string>> enumerable = EventLog.Achievements.Tail(20);
			return string.Join<LoggedEvent<string>>("\n", enumerable);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001157C File Offset: 0x0000F77C
		private string GetFPSString()
		{
			string text = string.Format("{0}x{1}", this.Camera.pixelWidth, this.Camera.pixelHeight);
			return string.Format("FPS {0:F2}, FrameTimeFPS {1:F2} - {2}", 1f / Time.unscaledDeltaTime, 1f / TimerSystems.FrameTime, text);
		}

		// Token: 0x040003B2 RID: 946
		public TextMeshPro Text;

		// Token: 0x040003B3 RID: 947
		public Camera Camera;

		// Token: 0x040003B4 RID: 948
		private float LastUpdateTime;

		// Token: 0x040003B5 RID: 949
		public static NetworkDebugView.Mode DisplayMode = (PlatformSettings.IsEditor ? NetworkDebugView.Mode.FPS : (PlatformSettings.IsDebugBuild ? NetworkDebugView.Mode.Debug : NetworkDebugView.Mode.Default));

		// Token: 0x040003B6 RID: 950
		private NetworkDebugView.DebugViewData Data;

		// Token: 0x0200015C RID: 348
		public enum Mode
		{
			// Token: 0x040003B8 RID: 952
			Off,
			// Token: 0x040003B9 RID: 953
			Debug,
			// Token: 0x040003BA RID: 954
			Default,
			// Token: 0x040003BB RID: 955
			FPS,
			// Token: 0x040003BC RID: 956
			Achievements
		}

		// Token: 0x0200015D RID: 349
		private struct DebugViewData : IViewData.ICheckForChanges<NetworkDebugView.DebugViewData>
		{
			// Token: 0x06000437 RID: 1079 RVA: 0x000115FB File Offset: 0x0000F7FB
			public bool IsChangedFrom(NetworkDebugView.DebugViewData check)
			{
				return this.ChannelNames != check.ChannelNames || this.LiveSplitEnabled != check.LiveSplitEnabled || this.LiveSplitConnected != check.LiveSplitConnected;
			}

			// Token: 0x06000438 RID: 1080 RVA: 0x00011634 File Offset: 0x0000F834
			public static NetworkDebugView.DebugViewData New()
			{
				return new NetworkDebugView.DebugViewData
				{
					LiveSplitEnabled = Preferences.Get<bool>(Pref.LiveSplitEnabled),
					LiveSplitConnected = global::LiveSplit.LiveSplit.IsConnected
				};
			}

			// Token: 0x040003BD RID: 957
			public string ChannelNames;

			// Token: 0x040003BE RID: 958
			public bool LiveSplitEnabled;

			// Token: 0x040003BF RID: 959
			public bool LiveSplitConnected;
		}
	}
}
