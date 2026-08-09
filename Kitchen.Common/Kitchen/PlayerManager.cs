using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;
using Kitchen.NetworkSupport;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003E9 RID: 1001
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
	public class PlayerManager : GenericSystemBase
	{
		// Token: 0x06000B19 RID: 2841 RVA: 0x0003107C File Offset: 0x0002F27C
		protected override void Initialise()
		{
			base.Initialise();
			this.AllPlayers = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
			this.ActivePlayers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CInputData)
			});
			this.SavePlayers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPlayerColour),
				typeof(CPlayerCosmetics)
			}).None(new ComponentType[] { typeof(CJoiningPlayer) }) });
			this.Players = new Dictionary<InputIdentifier, Player>();
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00031190 File Offset: 0x0002F390
		public override void BeforeLoading(SaveSystemType system_type)
		{
			base.BeforeLoading(system_type);
			if (system_type != SaveSystemType.FullWorld)
			{
				return;
			}
			this.HasPreservePlayerPositionFlag = base.Has<CPreservePlayerPositionFlag>();
			NativeArray<Entity> nativeArray = this.SavePlayers.ToEntityArray(Allocator.Temp);
			this.SavedPlayers.Clear();
			foreach (Entity entity in nativeArray)
			{
				CPlayer component = base.GetComponent<CPlayer>(entity);
				this.SavedPlayers.Add(new PlayerManager.SavedPlayer
				{
					Identifier = component,
					Colour = base.GetComponent<CPlayerColour>(entity),
					Cosmetics = base.GetComponent<CPlayerCosmetics>(entity),
					Index = component.Index,
					Position = base.GetComponent<CPosition>(entity)
				});
			}
			nativeArray.Dispose();
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00031270 File Offset: 0x0002F470
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			if (system_type != SaveSystemType.FullWorld)
			{
				return;
			}
			base.EntityManager.DestroyEntity(this.AllPlayers);
			this.Players.Clear();
			foreach (PlayerManager.SavedPlayer savedPlayer in this.SavedPlayers)
			{
				Player player = new Player(base.World, savedPlayer.Identifier, savedPlayer.Index, true);
				base.SetComponent<CPlayerColour>(player.Entity, savedPlayer.Colour);
				CPlayerCosmetics cosmetics = savedPlayer.Cosmetics;
				cosmetics.Shoe = PlayerShoe.None;
				base.SetComponent<CPlayerCosmetics>(player.Entity, cosmetics);
				if (this.HasPreservePlayerPositionFlag)
				{
					base.EntityManager.RemoveComponent<CUnplacedPlayer>(player.Entity);
					base.SetComponent<CPosition>(player.Entity, savedPlayer.Position);
				}
				this.Players.Add(player.Identifier, player);
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00031378 File Offset: 0x0002F578
		public bool GetPlayer(int id, out Player player, bool create_if_missing = true, SourceIdentifier source = default(SourceIdentifier))
		{
			player = this.Players.FirstOrDefault((KeyValuePair<InputIdentifier, Player> p) => p.Key.PlayerID == id).Value;
			if (player == null)
			{
				if (!create_if_missing)
				{
					return false;
				}
				int leastUnusedIndex = this.GetLeastUnusedIndex();
				if (leastUnusedIndex < 0)
				{
					return false;
				}
				InputIdentifier inputIdentifier = new InputIdentifier(source, id);
				this.Players[inputIdentifier] = new Player(base.World, inputIdentifier, leastUnusedIndex, false);
				player = this.Players[inputIdentifier];
			}
			return true;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00031404 File Offset: 0x0002F604
		protected override void OnUpdate()
		{
			this.TempPlayerList.Clear();
			foreach (KeyValuePair<InputIdentifier, Player> keyValuePair in this.Players)
			{
				Player value = keyValuePair.Value;
				if (!value.IsEntityValid())
				{
					value.Entity = this.GetPlayerEntity(value);
					if (!value.IsEntityValid())
					{
						EventLog.Session.Report<SessionEvent>(SessionEvent.PlayerEntityInvalid, string.Format("{0} ({1})", keyValuePair.Key.PlayerID, value.Index));
						this.TempPlayerList.Add(value);
						continue;
					}
				}
				value.Update(base.Time.RealDeltaTime);
				if (!value.IsLive)
				{
					EventLog.Session.Report<SessionEvent>(SessionEvent.PlayerNotLive, string.Format("{0} ({1})", keyValuePair.Key.PlayerID, value.Index));
					this.TempPlayerList.Add(value);
				}
			}
			foreach (Player player in this.TempPlayerList)
			{
				this.DisconnectPlayer(player);
			}
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00031564 File Offset: 0x0002F764
		public void HandleNewInputData(UserInputUpdate update)
		{
			InputIdentifier inputIdentifier = new InputIdentifier(update.SourceIdentifier, update.Data.User);
			Player player;
			if (this.GetPlayer(inputIdentifier.PlayerID, out player, update.Data.State.IsAnyButtonHeldOrPressed, update.SourceIdentifier))
			{
				this.HandleRequest(player, update.Data.State.Request);
				player.ReportNewInput(update.Data.State);
				return;
			}
			this.HandleRequest(null, update.Data.State.Request);
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000315F4 File Offset: 0x0002F7F4
		private void HandleRequest(Player player, GameStateRequest request)
		{
			switch (request)
			{
			case GameStateRequest.None:
				if (player == null)
				{
					return;
				}
				if (base.HasComponent<CPlayer>(player.Entity) && base.HasComponent<CGamePauseRequest>(player.Entity))
				{
					base.EntityManager.RemoveComponent<CGamePauseRequest>(player.Entity);
					return;
				}
				break;
			case GameStateRequest.InLocalMenu:
				if (player == null)
				{
					return;
				}
				if (base.HasComponent<CPlayer>(player.Entity) && !base.HasComponent<CGamePauseRequest>(player.Entity))
				{
					base.EntityManager.AddComponent<CGamePauseRequest>(player.Entity);
					return;
				}
				break;
			case GameStateRequest.Disconnect:
				if (player == null)
				{
					return;
				}
				EventLog.Session.Report<SessionEvent>(SessionEvent.DisconnectingPlayer, string.Format("{0}", player.Identifier.PlayerID));
				this.DisconnectPlayer(player);
				return;
			case GameStateRequest.QuitSection:
				base.PopupUtilities.RequestManagedPopup((GameInfo.CurrentScene == SceneType.Tutorial) ? PopupType.LeaveTutorial : PopupType.AbandonRestaurant);
				return;
			case GameStateRequest.InstantJoin:
				if (player == null)
				{
					return;
				}
				if (player.State == PlayerState.Joining)
				{
					player.CompleteJoining();
					return;
				}
				break;
			case GameStateRequest.KickUser:
				break;
			case GameStateRequest.StartPractice:
				if (player == null)
				{
					return;
				}
				base.Set<CRequestPracticeMode>();
				break;
			case GameStateRequest.QuitToLobby:
			{
				EntityContext entityContext = new EntityContext(base.World.EntityManager);
				if (!entityContext.Has<SPreventSaving>())
				{
					Persistence.FullWorld.Save(base.World.EntityManager, entityContext.Get<SSelectedLocation>().Selected.Slot);
				}
				base.PopupUtilities.RequestManagedPopup(PopupType.QuitToLobby);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00031756 File Offset: 0x0002F956
		private void DisconnectPlayer(Player player)
		{
			player.Disconnect();
			this.Players.Remove(player.Identifier);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00031770 File Offset: 0x0002F970
		public void DisconnectPlayersOfSource(SourceIdentifier source)
		{
			EventLog.Session.Report<SessionEvent>(SessionEvent.DisconnectingPlayersOfSource, string.Format("{0}", source.Value));
			this.TempPlayerList.Clear();
			foreach (KeyValuePair<InputIdentifier, Player> keyValuePair in this.Players)
			{
				if (keyValuePair.Key.InputSource == source)
				{
					keyValuePair.Value.Disconnect();
					this.TempPlayerList.Add(keyValuePair.Value);
				}
			}
			foreach (Player player in this.TempPlayerList)
			{
				this.DisconnectPlayer(player);
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0003185C File Offset: 0x0002FA5C
		private Entity GetPlayerEntity(Player player)
		{
			NativeArray<Entity> nativeArray = this.AllPlayers.ToEntityArray(Allocator.Temp);
			NativeArray<CPlayer> nativeArray2 = this.AllPlayers.ToComponentDataArray<CPlayer>(Allocator.Temp);
			try
			{
				for (int i = 0; i < nativeArray.Length; i++)
				{
					Entity entity = nativeArray[i];
					if (nativeArray2[i].ID == player.Identifier.PlayerID)
					{
						return entity;
					}
				}
			}
			finally
			{
				nativeArray.Dispose();
				nativeArray2.Dispose();
			}
			return default(Entity);
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000318EC File Offset: 0x0002FAEC
		private int GetLeastUnusedIndex()
		{
			for (int i = 0; i < this.MaxPlayers; i++)
			{
				bool flag = false;
				foreach (KeyValuePair<InputIdentifier, Player> keyValuePair in this.Players)
				{
					if (keyValuePair.Value.Index == i)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000A1C RID: 2588
		public readonly float MaxDisconnectTime = 5f;

		// Token: 0x04000A1D RID: 2589
		public readonly int MaxPlayers = 4;

		// Token: 0x04000A1E RID: 2590
		private EntityQuery AllPlayers;

		// Token: 0x04000A1F RID: 2591
		private EntityQuery ActivePlayers;

		// Token: 0x04000A20 RID: 2592
		private EntityQuery SavePlayers;

		// Token: 0x04000A21 RID: 2593
		private Dictionary<InputIdentifier, Player> Players;

		// Token: 0x04000A22 RID: 2594
		private readonly HashSet<Player> TempPlayerList = new HashSet<Player>();

		// Token: 0x04000A23 RID: 2595
		private List<PlayerManager.SavedPlayer> SavedPlayers = new List<PlayerManager.SavedPlayer>();

		// Token: 0x04000A24 RID: 2596
		private bool HasPreservePlayerPositionFlag;

		// Token: 0x020003EA RID: 1002
		private struct SavedPlayer
		{
			// Token: 0x04000A25 RID: 2597
			public InputIdentifier Identifier;

			// Token: 0x04000A26 RID: 2598
			public CPlayerColour Colour;

			// Token: 0x04000A27 RID: 2599
			public CPlayerCosmetics Cosmetics;

			// Token: 0x04000A28 RID: 2600
			public int Index;

			// Token: 0x04000A29 RID: 2601
			public CPosition Position;
		}
	}
}
