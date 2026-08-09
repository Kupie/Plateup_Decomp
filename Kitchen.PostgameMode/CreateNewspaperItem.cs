using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000010 RID: 16
	public class CreateNewspaperItem : PostgameInitialisationSystem
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00003BC8 File Offset: 0x00001DC8
		protected override void OnUpdate()
		{
			SEndgameStats singleton = this._SingletonEntityQuery_SEndgameStats_15.GetSingleton<SEndgameStats>();
			LossReason lossReason = (base.HasSingleton<SGameLossReason>() ? this._SingletonEntityQuery_SGameLossReason_16.GetSingleton<SGameLossReason>().Reason : LossReason.Patience);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CNewsItem),
				typeof(CNewsItemActive),
				typeof(CRequiresView)
			});
			NewsItemType newsItemType = NewsItemType.Newspaper;
			if (singleton.IsExpGrant)
			{
				newsItemType = NewsItemType.MultiplayerExpGrant;
			}
			if (singleton.IsFranchiseScrap)
			{
				newsItemType = NewsItemType.ScrapFranchise;
			}
			base.EntityManager.SetComponentData<CNewsItem>(entity, new CNewsItem
			{
				Type = newsItemType,
				LossReason = lossReason
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.NewsItem
			});
			base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_17.GetSingletonEntity()).Add(new SNewsList
			{
				Item = entity
			});
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003D94 File Offset: 0x00001F94
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_15 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
			this._SingletonEntityQuery_SGameLossReason_16 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SGameLossReason>() });
			this._SingletonEntityQuery_Marker_17 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SNewsList.Marker>() });
		}

		// Token: 0x0400001A RID: 26
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_15;

		// Token: 0x0400001B RID: 27
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SGameLossReason_16;

		// Token: 0x0400001C RID: 28
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_Marker_17;
	}
}
