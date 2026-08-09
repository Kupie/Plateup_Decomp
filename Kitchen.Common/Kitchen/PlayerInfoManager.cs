using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;
using Kitchen.Modules;
using Platforms;
using UnityEngine;
using WebSocketSharp;

namespace Kitchen
{
	// Token: 0x02000410 RID: 1040
	[Serializable]
	public class PlayerInfoManager : ResponsiveObjectView<InfoManagerViewData, InfoManagerResponseData>
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x00034AF0 File Offset: 0x00032CF0
		public override void Initialise()
		{
			base.Initialise();
			Players.Main.OnPlayerInfoChanged += this.UpdateDisplay;
			Players.Main.OnBroadcastLocalPlayerChange += this.PlayersOnBroadcastLocalPlayerChange;
			foreach (PlayerInfo playerInfo in Players.Main.All())
			{
				if (playerInfo.IsLocalUser)
				{
					this.PlayersOnBroadcastLocalPlayerChange(playerInfo.ID);
				}
			}
			this.JoinPrompt = global::UnityEngine.Object.Instantiate<PlayerElement>(ModuleDirectory.Main.GetPrefab<PlayerElement>(), this.Container, true);
			this.JoinPrompt.transform.localRotation = Quaternion.identity;
			this.JoinPrompt.SetJoinPrompt();
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00034BC4 File Offset: 0x00032DC4
		protected override void OnDestroy()
		{
			base.OnDestroy();
			Players.Main.OnPlayerInfoChanged -= this.UpdateDisplay;
			Players.Main.OnBroadcastLocalPlayerChange -= this.PlayersOnBroadcastLocalPlayerChange;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00034BF8 File Offset: 0x00032DF8
		protected override void UpdateData(InfoManagerViewData view_data)
		{
			this.ViewDataCache = view_data;
			Players.Main.ReceiveRemoteUpdate(view_data.Players.Select((InfoManagerPlayerDetail i) => new PlayerInfo
			{
				ID = i.ID,
				Identifier = i.Identifier,
				Username = i.MainName,
				Profile = new PlayerProfile
				{
					Name = i.SubName,
					Colour = i.Colour,
					Cosmetics = i.Cosmetics
				},
				JoinProgress = i.JoinProgress,
				Index = i.Index
			}).ToList<PlayerInfo>());
			this.UpdateDisplay();
			foreach (InfoManagerPlayerDetail infoManagerPlayerDetail in view_data.Players)
			{
				if (infoManagerPlayerDetail.IsLocalUser)
				{
					PlatformUser platformUser = InputSourceIdentifier.Default.GetPlatformUser(infoManagerPlayerDetail.ID);
					Platform.Current.ReportUserColour(platformUser, infoManagerPlayerDetail.Colour);
				}
			}
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00034CB8 File Offset: 0x00032EB8
		protected void UpdateDisplay()
		{
			if (this.ViewDataCache.Players == null || this.ViewDataCache.Peers == null)
			{
				return;
			}
			this.EnsureCorrectModules();
			this.ConfigureModules();
			this.ArrangeModules();
			this.PushData();
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00034CF0 File Offset: 0x00032EF0
		private void PushData()
		{
			Players.Main.PeerData.Clear();
			using (Dictionary<SourceIdentifier, PlayerElement>.Enumerator enumerator = this.PeerModules.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<SourceIdentifier, PlayerElement> peer = enumerator.Current;
					try
					{
						InfoManagerPeerDetail infoManagerPeerDetail = this.ViewDataCache.Peers.First((InfoManagerPeerDetail p) => p.Identifier == peer.Key);
						Players.Main.PeerData.Add(peer.Key, infoManagerPeerDetail);
					}
					catch (KeyNotFoundException)
					{
					}
				}
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00034DA0 File Offset: 0x00032FA0
		protected void EnsureCorrectModules()
		{
			SetMatcher.Difference<InfoManagerPeerDetail, SourceIdentifier>(this.ViewDataCache.Peers.Where((InfoManagerPeerDetail p) => !p.HasPlayers), this.PeerModules.Keys, ref this._PeerCacheMissing, ref this._PeerCacheExtra, (InfoManagerPeerDetail x, SourceIdentifier y) => x.Identifier == y);
			foreach (SourceIdentifier sourceIdentifier in this._PeerCacheExtra)
			{
				PlayerElement playerElement;
				if (this.PeerModules.TryGetValue(sourceIdentifier, out playerElement))
				{
					playerElement.Destroy();
					this.PeerModules.Remove(sourceIdentifier);
				}
			}
			foreach (InfoManagerPeerDetail infoManagerPeerDetail in this._PeerCacheMissing)
			{
				if (!this.PeerModules.ContainsKey(infoManagerPeerDetail.Identifier))
				{
					PlayerElement playerElement2 = global::UnityEngine.Object.Instantiate<PlayerElement>(ModuleDirectory.Main.GetPrefab<PlayerElement>(), this.Container, true);
					playerElement2.transform.localRotation = Quaternion.identity;
					this.PeerModules[infoManagerPeerDetail.Identifier] = playerElement2;
				}
			}
			SetMatcher.Difference<ValueTuple<SourceIdentifier, int>, ValueTuple<SourceIdentifier, int>>(this.ViewDataCache.Players.Select((InfoManagerPlayerDetail k) => new ValueTuple<SourceIdentifier, int>(k.Identifier, k.ID)), this.PlayerModules.Keys, ref this._PlayerCacheMissing, ref this._PlayerCacheExtra, (ValueTuple<SourceIdentifier, int> x, ValueTuple<SourceIdentifier, int> y) => x.Item1 == y.Item1 && x.Item2 == y.Item2);
			foreach (ValueTuple<SourceIdentifier, int> valueTuple in this._PlayerCacheExtra)
			{
				PlayerElement playerElement3;
				if (this.PlayerModules.TryGetValue(valueTuple, out playerElement3))
				{
					playerElement3.Destroy();
					this.PlayerModules.Remove(valueTuple);
				}
			}
			foreach (ValueTuple<SourceIdentifier, int> valueTuple2 in this._PlayerCacheMissing)
			{
				PlayerElement playerElement4 = global::UnityEngine.Object.Instantiate<PlayerElement>(ModuleDirectory.Main.GetPrefab<PlayerElement>(), this.Container, true);
				playerElement4.transform.localRotation = Quaternion.identity;
				this.PlayerModules.Add(valueTuple2, playerElement4);
			}
			this.JoinPrompt.SetVisible(this.PlayerModules.Count < 4);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00035064 File Offset: 0x00033264
		protected void ConfigureModules()
		{
			foreach (KeyValuePair<ValueTuple<SourceIdentifier, int>, PlayerElement> keyValuePair in this.PlayerModules)
			{
				keyValuePair.Value.SetPlayer(keyValuePair.Key.Item2);
			}
			using (Dictionary<SourceIdentifier, PlayerElement>.Enumerator enumerator2 = this.PeerModules.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<SourceIdentifier, PlayerElement> module = enumerator2.Current;
					InfoManagerPeerDetail infoManagerPeerDetail = this.ViewDataCache.Peers.FirstOrDefault((InfoManagerPeerDetail p) => p.Identifier == module.Key);
					string text = (infoManagerPeerDetail.MainName.IsNullOrEmpty() ? "--" : infoManagerPeerDetail.MainName);
					module.Value.SetPeer(text);
				}
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0003515C File Offset: 0x0003335C
		protected void ArrangeModules()
		{
			int num = ((this.PlayerModules.Count < 4) ? 1 : 0) + this.PlayerModules.Count + this.PeerModules.Count;
			Vector2 vector = new Vector2(0f, 0f);
			Vector2 vector2 = new Vector2(2.2f, 0f);
			Vector2 vector3 = vector - (float)(num - 1) * vector2 / 2f;
			int num2 = 0;
			foreach (KeyValuePair<SourceIdentifier, PlayerElement> keyValuePair in this.PeerModules.OrderBy((KeyValuePair<SourceIdentifier, PlayerElement> a) => a.Key.Value))
			{
				Vector2 vector4 = vector3 + (float)num2++ * vector2;
				if (!keyValuePair.Value.HasBeenPositioned)
				{
					keyValuePair.Value.Position = vector4 + new Vector2(0f, -1f);
				}
				keyValuePair.Value.MoveAnimated(vector4);
			}
			foreach (KeyValuePair<ValueTuple<SourceIdentifier, int>, PlayerElement> keyValuePair2 in this.PlayerModules.OrderBy((KeyValuePair<ValueTuple<SourceIdentifier, int>, PlayerElement> a) => Players.Main.Get(a.Key.Item2).Index))
			{
				Vector2 vector5 = vector3 + (float)num2++ * vector2;
				if (!keyValuePair2.Value.HasBeenPositioned)
				{
					keyValuePair2.Value.Position = vector5 + new Vector2(0f, -1f);
				}
				keyValuePair2.Value.MoveAnimated(vector5);
			}
			this.JoinPrompt.MoveAnimated(vector3 + (float)num2++ * vector2);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00035358 File Offset: 0x00033558
		private void PlayersOnBroadcastLocalPlayerChange(int id)
		{
			ref List<InfoManagerResponseUpdate> ptr = ref this.Response.Updates;
			if (ptr == null)
			{
				ptr = new List<InfoManagerResponseUpdate>();
			}
			PlayerInfo playerInfo = Players.Main.Get(id);
			if (!playerInfo.IsLocalUser)
			{
				Debug.LogWarning("Sending update not about me!");
				return;
			}
			this.Response.Updates.Add(new InfoManagerResponseUpdate
			{
				PlayerID = id,
				Profile = playerInfo.Profile
			});
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x000353CA File Offset: 0x000335CA
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.Response.Updates != null)
			{
				state = this.Response;
				this.Response = default(InfoManagerResponseData);
				return true;
			}
			return false;
		}

		// Token: 0x04000AC4 RID: 2756
		[Header("Configuration")]
		public static float DisplayJoinGrace;

		// Token: 0x04000AC5 RID: 2757
		[Header("References")]
		[SerializeField]
		public Transform Container;

		// Token: 0x04000AC6 RID: 2758
		[Header("State")]
		private Dictionary<SourceIdentifier, PlayerElement> PeerModules = new Dictionary<SourceIdentifier, PlayerElement>();

		// Token: 0x04000AC7 RID: 2759
		private Dictionary<ValueTuple<SourceIdentifier, int>, PlayerElement> PlayerModules = new Dictionary<ValueTuple<SourceIdentifier, int>, PlayerElement>();

		// Token: 0x04000AC8 RID: 2760
		private HashSet<int> RemoveList = new HashSet<int>();

		// Token: 0x04000AC9 RID: 2761
		private InfoManagerViewData ViewDataCache;

		// Token: 0x04000ACA RID: 2762
		private PlayerElement JoinPrompt;

		// Token: 0x04000ACB RID: 2763
		private List<InfoManagerPeerDetail> _PeerCacheMissing = new List<InfoManagerPeerDetail>();

		// Token: 0x04000ACC RID: 2764
		private List<SourceIdentifier> _PeerCacheExtra = new List<SourceIdentifier>();

		// Token: 0x04000ACD RID: 2765
		private List<ValueTuple<SourceIdentifier, int>> _PlayerCacheMissing = new List<ValueTuple<SourceIdentifier, int>>();

		// Token: 0x04000ACE RID: 2766
		private List<ValueTuple<SourceIdentifier, int>> _PlayerCacheExtra = new List<ValueTuple<SourceIdentifier, int>>();

		// Token: 0x04000ACF RID: 2767
		private InfoManagerResponseData Response;
	}
}
