using System;
using System.Linq;
using Kitchen.NetworkSupport;
using KitchenData;
using Platforms;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200012B RID: 299
	public class CreateStatsRoom : FranchiseFirstFrameSystem
	{
		// Token: 0x06000366 RID: 870 RVA: 0x000149A4 File Offset: 0x00012BA4
		protected override void OnUpdate()
		{
			if (PlatformSettings.DebugQuickLoadLobby)
			{
				return;
			}
			EntityContext entityContext = new EntityContext(base.EntityManager);
			if (PlatformSettings.IsDemoMode || !SpeedrunHelpers.IsStatsRoomUnlocked(entityContext))
			{
				this.Create(GameData.Main.Get<Appliance>(AssetReference.StatsLock), LobbyPositionAnchors.Stats + new Vector3(0f, 0f, -3f), Vector3.forward);
				return;
			}
			base.Create(AssetReference.ExperienceView, LobbyPositionAnchors.Stats + new Vector3(-2.5f, 0f, -3.5f), Vector3.forward);
			base.Create(AssetReference.AchievementView, LobbyPositionAnchors.Stats + new Vector3(-2.5f, 0f, -2f), Vector3.forward);
			base.Create(AssetReference.UnlockTrackView, LobbyPositionAnchors.Stats + new Vector3(2f, 0f, -1f), Vector3.forward);
			this.CreateSpeedrunBoard(entityContext);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00014AA4 File Offset: 0x00012CA4
		private void CreateSpeedrunBoard(EntityContext ctx)
		{
			ValueTuple<int, int> valueTuple = SpeedrunHelpers.CurrentLeaderboardYearAndWeek();
			int item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			EventLog.Platform.Report<PlatformEvent>(PlatformEvent.CurrentLeaderboardKey, string.Format("y:{0}, w:{1}", item, item2));
			LayoutSeed layoutSeed = new LayoutSeed(item * 200 + item2, null);
			using (FixedSeedContext fixedSeedContext = new FixedSeedContext(layoutSeed.FixedSeed, 8853129))
			{
				int num;
				using (fixedSeedContext.UseSubcontext(0))
				{
					num = AssetReference.FixedRunSetting.Random<int>();
				}
				int id;
				using (fixedSeedContext.UseSubcontext(1))
				{
					id = (from x in GameData.Main.Get<Dish>()
						where x.IsSpeedrunDish
						select x).ToList<Dish>().Random<Dish>().ID;
				}
				Vector3 stats = LobbyPositionAnchors.Stats;
				Entity entity = base.Create(AssetReference.FixedRunPedestal, stats + new Vector3(-2.5f, 0f, 0f), Vector3.forward);
				Entity entity2 = base.Create(AssetReference.SpeedrunBoardVisual, stats + new Vector3(-2f, 0f, 0f), Vector3.forward);
				ctx.Add<CSpeedrunBoard>(entity2);
				Entity entity3 = layoutSeed.GenerateMap(base.EntityManager, num);
				ctx.Set<CSpeedrun>(entity3, new CSpeedrun
				{
					Seed = layoutSeed.FixedSeed,
					Year = item,
					Week = item2,
					DishID = id
				});
				ctx.Set<CItemHolder>(entity, entity3);
				ctx.Set<CHeldBy>(entity3, entity);
				ctx.Set<CHome>(entity3, entity);
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
