using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000E1 RID: 225
	public class Players
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000250 RID: 592 RVA: 0x0000A2B8 File Offset: 0x000084B8
		// (remove) Token: 0x06000251 RID: 593 RVA: 0x0000A2F0 File Offset: 0x000084F0
		public event Action OnPlayerInfoChanged = delegate
		{
		};

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000252 RID: 594 RVA: 0x0000A328 File Offset: 0x00008528
		// (remove) Token: 0x06000253 RID: 595 RVA: 0x0000A360 File Offset: 0x00008560
		public event Action<int> OnBroadcastLocalPlayerChange = delegate(int i)
		{
		};

		// Token: 0x06000254 RID: 596 RVA: 0x0000A398 File Offset: 0x00008598
		public Players()
		{
			ProfileStore.Main.OnProfileChanged += this.OnProfileChanged;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000A444 File Offset: 0x00008644
		private void OnProfileChanged(ProfileIdentifier identifier)
		{
			this._PlayerIteration.Clear();
			foreach (KeyValuePair<int, PlayerInfo> keyValuePair in this.PlayerData)
			{
				this._PlayerIteration.Add(keyValuePair.Key);
			}
			foreach (int num in this._PlayerIteration)
			{
				if (this.PlayerData[num].Profile.Identifier == identifier)
				{
					this.ReloadLocalProfile(num);
				}
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000A510 File Offset: 0x00008710
		public List<PlayerInfo> All()
		{
			return this.PlayerData.Values.ToList<PlayerInfo>();
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000A522 File Offset: 0x00008722
		public IEnumerable<PlatformUser> LocalUsers
		{
			get
			{
				foreach (KeyValuePair<int, PlayerInfo> keyValuePair in this.PlayerData)
				{
					if (keyValuePair.Value.IsLocalUser && !keyValuePair.Value.IsJoining)
					{
						yield return InputSourceIdentifier.Default.GetPlatformUser(keyValuePair.Value.ID);
					}
				}
				Dictionary<int, PlayerInfo>.Enumerator enumerator = default(Dictionary<int, PlayerInfo>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000A532 File Offset: 0x00008732
		public bool Has(int player_id)
		{
			return this.PlayerData.ContainsKey(player_id);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000A540 File Offset: 0x00008740
		public bool TryGetActiveProfile(int player_id, out ProfileIdentifier identifier)
		{
			identifier = default(ProfileIdentifier);
			PlayerInfo playerInfo;
			if (this.PlayerData.TryGetValue(player_id, out playerInfo))
			{
				identifier = playerInfo.Profile.Identifier;
				return true;
			}
			return false;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000A578 File Offset: 0x00008778
		public PlayerInfo Get(int player_id)
		{
			PlayerInfo playerInfo;
			if (this.PlayerData.TryGetValue(player_id, out playerInfo))
			{
				return playerInfo;
			}
			return PlayerInfo.Default(player_id);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000A5A0 File Offset: 0x000087A0
		public void ApplyBindings(int player_id)
		{
			PlayerInfo playerInfo = this.Get(player_id);
			bool flag = !playerInfo.IsJoining;
			if (!playerInfo.HasAppliedBindings && flag)
			{
				playerInfo.HasAppliedBindings = true;
				this.PlayerData[player_id] = playerInfo;
				ProfileStore.Main.ApplyBindings(player_id, playerInfo.Profile.Identifier);
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000A5F8 File Offset: 0x000087F8
		public void AddLocalPlayer(int player_id, ProfileIdentifier profile = default(ProfileIdentifier))
		{
			if (this.PlayerData.ContainsKey(player_id))
			{
				Debug.LogWarning(string.Format("Tried to add a player who already exists {0}", player_id));
				return;
			}
			PlayerInfo playerInfo = PlayerInfo.Default(player_id);
			this.PlayerData.Add(player_id, playerInfo);
			ProfileIdentifier profileIdentifier;
			if (profile != default(ProfileIdentifier))
			{
				this.SetActiveProfile(player_id, profile);
			}
			else if (this.RemovedInputProfiles.TryGetValue(player_id, out profileIdentifier) && ProfileStore.Main.AvailableProfiles().Contains(profileIdentifier))
			{
				this.SetActiveProfile(player_id, profileIdentifier);
			}
			this.OnBroadcastLocalPlayerChange(player_id);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000A68E File Offset: 0x0000888E
		public void RemoveLocalPlayer(int player_id)
		{
			if (!this.PlayerData.ContainsKey(player_id))
			{
				return;
			}
			this.RemovedInputProfiles[player_id] = this.PlayerData[player_id].Profile.Identifier;
			this.PlayerData.Remove(player_id);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000A6D0 File Offset: 0x000088D0
		public void SetActiveProfile(int player_id, ProfileIdentifier identifier)
		{
			PlayerInfo playerInfo;
			if (!this.PlayerData.TryGetValue(player_id, out playerInfo))
			{
				Debug.LogWarning(string.Format("Tried to set profile of non-existent user {0}", player_id));
				return;
			}
			playerInfo.Profile.Identifier = identifier;
			playerInfo.HasAppliedBindings = false;
			this.PlayerData[player_id] = playerInfo;
			this.ReloadLocalProfile(player_id);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000A72C File Offset: 0x0000892C
		public void ReloadLocalProfile(int player_id)
		{
			PlayerInfo playerInfo;
			if (!this.PlayerData.TryGetValue(player_id, out playerInfo))
			{
				return;
			}
			if (!playerInfo.IsLocalUser)
			{
				return;
			}
			PlayerProfile playerProfile;
			if (!ProfileStore.Main.TryGetProfile(playerInfo.Profile.Identifier, out playerProfile))
			{
				return;
			}
			playerInfo.Profile = playerProfile;
			playerInfo.HasAppliedBindings = false;
			this.PlayerData[player_id] = playerInfo;
			this.OnBroadcastLocalPlayerChange(player_id);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000A798 File Offset: 0x00008998
		public void ReceiveRemoteUpdate(List<PlayerInfo> player_infos)
		{
			this._RemovedPlayers.Clear();
			using (Dictionary<int, PlayerInfo>.Enumerator enumerator = this.PlayerData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, PlayerInfo> player = enumerator.Current;
					if (!player_infos.Any((PlayerInfo p) => p.ID == player.Key))
					{
						this._RemovedPlayers.Add(player.Key);
					}
				}
			}
			foreach (int num in this._RemovedPlayers)
			{
				PlayerInfo playerInfo;
				if (this.PlayerData.TryGetValue(num, out playerInfo) && playerInfo.IsLocalUser)
				{
					playerInfo.RemovedByRemote();
					this.PlayerData[num] = playerInfo;
					ProfileStore.Main.ApplyBindings(num, (ProfileIdentifier)"");
				}
				EventLog.Session.Report<SessionEvent>(SessionEvent.PlayerBeingRemoved, string.Format("{0}/{1}: local={2}, {3}", new object[]
				{
					num,
					playerInfo.Name,
					playerInfo.IsLocalUser,
					player_infos.Count<PlayerInfo>()
				}));
				this.PlayerData.Remove(num);
			}
			foreach (PlayerInfo playerInfo2 in player_infos)
			{
				this.ReceiveRemoteUpdate(playerInfo2.ID, playerInfo2);
			}
			this.OnPlayerInfoChanged();
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000A954 File Offset: 0x00008B54
		private void ReceiveRemoteUpdate(int player_id, PlayerInfo info)
		{
			if (!info.IsLocalUser)
			{
				this.PlayerData[player_id] = info;
				return;
			}
			PlayerInfo playerInfo;
			if (this.PlayerData.TryGetValue(player_id, out playerInfo))
			{
				playerInfo.UpdateFromRemote(info);
				this.PlayerData[player_id] = playerInfo;
				return;
			}
			Debug.LogWarning(string.Format("Received a server Players update for a local user {0} ({1}) who is not present", player_id, info.Name));
		}

		// Token: 0x0400021E RID: 542
		public static Players Main;

		// Token: 0x04000221 RID: 545
		private Dictionary<int, PlayerInfo> PlayerData = new Dictionary<int, PlayerInfo>();

		// Token: 0x04000222 RID: 546
		private Dictionary<int, ProfileIdentifier> RemovedInputProfiles = new Dictionary<int, ProfileIdentifier>();

		// Token: 0x04000223 RID: 547
		public Dictionary<SourceIdentifier, InfoManagerPeerDetail> PeerData = new Dictionary<SourceIdentifier, InfoManagerPeerDetail>();

		// Token: 0x04000224 RID: 548
		private List<int> _PlayerIteration = new List<int>();

		// Token: 0x04000225 RID: 549
		private List<int> _RemovedPlayers = new List<int>();
	}
}
