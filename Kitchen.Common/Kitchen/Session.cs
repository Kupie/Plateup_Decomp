using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Controllers;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;
using WebSocketSharp;

namespace Kitchen
{
	// Token: 0x020000EF RID: 239
	public static class Session
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x0000B6B4 File Offset: 0x000098B4
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
		private static void InitOnLoad()
		{
			InstructionGroup instructionGroup = InstructionGroup.NonDependent;
			ValueTuple<Func<Task>, string>[] array = new ValueTuple<Func<Task>, string>[1];
			array[0] = new ValueTuple<Func<Task>, string>(delegate
			{
				Session.GameCreator = null;
				Session.NetworkPeers.Clear();
				Session.KickRequests.Clear();
				Session.NetworkedPlayState = NetworkedPlayState.NotInGame;
				Session.RetainedPlayers.Clear();
				return Task.CompletedTask;
			}, "Reset Session");
			PostLoadingInstructionManager.RegisterPostLoadingTasks(instructionGroup, array);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000B6F4 File Offset: 0x000098F4
		public static bool GetPeerInfo(SourceIdentifier source, out NetworkPeerInformation result)
		{
			foreach (ValueTuple<SourceIdentifier, NetworkPeerInformation> valueTuple in Session.NetworkPeers)
			{
				if (valueTuple.Item1 == source)
				{
					result = valueTuple.Item2;
					return true;
				}
			}
			result = default(NetworkPeerInformation);
			return false;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000B768 File Offset: 0x00009968
		public static bool GetPeerInfo(INetworkTarget target, out ValueTuple<SourceIdentifier, NetworkPeerInformation> result)
		{
			foreach (ValueTuple<SourceIdentifier, NetworkPeerInformation> valueTuple in Session.NetworkPeers)
			{
				if (valueTuple.Item2.Target.IsEquivalent(target))
				{
					result = valueTuple;
					return true;
				}
			}
			result = default(ValueTuple<SourceIdentifier, NetworkPeerInformation>);
			return false;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000B7DC File Offset: 0x000099DC
		public static void SetPeerInfo(SourceIdentifier source, INetworkTarget target, Func<NetworkPeerInformation> create_info)
		{
			for (int i = 0; i < Session.NetworkPeers.Count; i++)
			{
				ValueTuple<SourceIdentifier, NetworkPeerInformation> valueTuple = Session.NetworkPeers[i];
				bool flag = valueTuple.Item1 == source;
				bool flag2 = target.IsEquivalent(valueTuple.Item2.Target);
				if (flag || flag2)
				{
					string name = valueTuple.Item2.Name;
					if (!flag || !flag2 || name.IsNullOrEmpty())
					{
						Session.NetworkPeers[i] = new ValueTuple<SourceIdentifier, NetworkPeerInformation>(source, create_info());
						if (!flag)
						{
							EventLog.Networking.Report<NetworkEvent>(NetworkEvent.PeerInfo, string.Format("Target match but not source match ({0}, {1})", source, valueTuple.Item1));
						}
						if (!flag2)
						{
							EventLog.Networking.Report<NetworkEvent>(NetworkEvent.PeerInfo, string.Format("Source match but not target match ({0}, {1})", target, valueTuple.Item2.Target));
						}
						if (name.IsNullOrEmpty())
						{
							EventLog.Networking.Report<NetworkEvent>(NetworkEvent.PeerInfo, string.Format("Adding missing name ({0}, for {1}, {2})", Session.NetworkPeers[i].Item2.Name, source, target));
						}
					}
					return;
				}
			}
			Session.NetworkPeers.Add(new ValueTuple<SourceIdentifier, NetworkPeerInformation>(source, create_info()));
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000B910 File Offset: 0x00009B10
		private static void RetainPlayers()
		{
			Session.RetainedPlayers.Clear();
			foreach (PlayerInfo playerInfo in from p in Players.Main.All()
				orderby p.Index
				select p)
			{
				if (playerInfo.IsLocalUser)
				{
					Session.RetainedPlayers.Add(new RetainedPlayer
					{
						PlayerProfile = playerInfo.Profile.Identifier,
						InputPlayerID = playerInfo.ID
					});
				}
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000B9C4 File Offset: 0x00009BC4
		public static NetworkInviteData GetInvite()
		{
			if (!Session.GameCreator || Session.GameCreator.CurrentWorld == null)
			{
				return default(NetworkInviteData);
			}
			RouterManager existingSystem = Session.GameCreator.CurrentWorld.GetExistingSystem<RouterManager>();
			if (existingSystem == null)
			{
				return default(NetworkInviteData);
			}
			NetworkRouter router = existingSystem.GetRouter<NetworkRouter>();
			if (router == null)
			{
				return default(NetworkInviteData);
			}
			NetworkInviteData inviteData = router.GetInviteData();
			inviteData.AvailableSlots = Mathf.Min(3, 4 - Players.Main.All().Count);
			return inviteData;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000BA4C File Offset: 0x00009C4C
		public static async void CheckForPlatformConnectionRequest()
		{
			if (Platform.Current != null)
			{
				if (Platform.Current.QueuedJoinTarget.InviteString != null)
				{
					NetworkInviteData queuedJoinTarget = Platform.Current.QueuedJoinTarget;
					Platform.Current.QueuedJoinTarget = default(NetworkInviteData);
					INetworkTarget networkTarget = await NetworkServices.GetTargetForInvite(queuedJoinTarget);
					if (networkTarget != null)
					{
						if (Session.GameCreator && Session.GameCreator.CurrentWorld != null)
						{
							RouterManager existingSystem = Session.GameCreator.CurrentWorld.GetExistingSystem<RouterManager>();
							if (existingSystem != null && existingSystem.GetRouter<NetworkRouter>().IsConnectedTo(networkTarget))
							{
								return;
							}
						}
						Session.JoinGame(networkTarget, true);
					}
				}
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000BA7D File Offset: 0x00009C7D
		public static void JoinGame(INetworkTarget target, bool retain_players = true)
		{
			EventLog.Session.Report<SessionEvent>(SessionEvent.JoiningRemoteGame, target.ToString());
			if (retain_players)
			{
				Session.RetainPlayers();
			}
			Session.GameCreator.JoinOtherWorld(target);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000BAA3 File Offset: 0x00009CA3
		public static void ResetGame()
		{
			Session.CreateGame(Session.NetworkedPlayState.IsNetworked(), true);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000BAB5 File Offset: 0x00009CB5
		public static void CreateGame(bool allow_networking = true, bool retain_players = true)
		{
			EventLog.Session.Report<SessionEvent>(SessionEvent.StartingHostedGame, allow_networking.ToString());
			if (retain_players)
			{
				Session.RetainPlayers();
			}
			Session.GameCreator.JoinOwnWorld(allow_networking);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000BADC File Offset: 0x00009CDC
		public static void SwitchToLocalOnlySession()
		{
			NetworkedPlayState networkedPlayState = Session.NetworkedPlayState;
			if (networkedPlayState == NetworkedPlayState.Host)
			{
				EventLog.Session.Report<SessionEvent>(SessionEvent.SwitchingToLocalOnly);
				Session.NetworkedPlayState = NetworkedPlayState.NotNetworked;
				return;
			}
			if (networkedPlayState != NetworkedPlayState.Client)
			{
				return;
			}
			EventLog.Session.Report<SessionEvent>(SessionEvent.SwitchingToLocalOnly);
			Session.CreateGame(false, true);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000BB1C File Offset: 0x00009D1C
		public static void SwitchToOnlineSession()
		{
			if (Session.NetworkedPlayState == NetworkedPlayState.NotNetworked)
			{
				EventLog.Session.Report<SessionEvent>(SessionEvent.SwitchingToOnline);
				Session.NetworkedPlayState = NetworkedPlayState.Host;
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000BB38 File Offset: 0x00009D38
		[Cert(new TRC[] { TRC.R5093 })]
		public static void SoftExit()
		{
			if (Session.NetworkedPlayState.IsOwnGame() || Session.NetworkedPlayState == NetworkedPlayState.NotInGame)
			{
				Debug.LogWarning("Quitting: User request");
				if (!Application.isEditor && PlatformSettings.CurrentPlatformType != PlatformType.PS5 && PlatformSettings.CurrentPlatformType != PlatformType.PS4)
				{
					if (Platform.Current == null)
					{
						Application.Quit(0);
						return;
					}
					Platform.Current.Quit();
				}
				return;
			}
			Session.CreateGame(true, true);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000BB9C File Offset: 0x00009D9C
		public static void GetConnectedPlayers(ref List<NetworkTargetDescription> users)
		{
			users.Clear();
			if (!Session.GameCreator || Session.GameCreator.CurrentWorld == null)
			{
				return;
			}
			RouterManager existingSystem = Session.GameCreator.CurrentWorld.GetExistingSystem<RouterManager>();
			if (existingSystem == null)
			{
				return;
			}
			existingSystem.GetConnectedPlayers(ref users);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000BBE4 File Offset: 0x00009DE4
		public static void CleanUp()
		{
			Session.GameCreator = null;
			Session.NetworkPeers = new List<ValueTuple<SourceIdentifier, NetworkPeerInformation>>();
			Session.KickRequests = new HashSet<SourceIdentifier>();
			Session.RetainedPlayers = new List<RetainedPlayer>();
		}

		// Token: 0x0400024C RID: 588
		public static GameCreator GameCreator;

		// Token: 0x0400024D RID: 589
		public static List<ValueTuple<SourceIdentifier, NetworkPeerInformation>> NetworkPeers = new List<ValueTuple<SourceIdentifier, NetworkPeerInformation>>();

		// Token: 0x0400024E RID: 590
		public static SourceIdentifier HostIdentifier;

		// Token: 0x0400024F RID: 591
		public static HashSet<SourceIdentifier> KickRequests = new HashSet<SourceIdentifier>();

		// Token: 0x04000250 RID: 592
		public static NetworkedPlayState NetworkedPlayState = NetworkedPlayState.NotInGame;

		// Token: 0x04000251 RID: 593
		public static List<RetainedPlayer> RetainedPlayers = new List<RetainedPlayer>();
	}
}
