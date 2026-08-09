using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000D RID: 13
	[UpdateAfter(typeof(CreateNewspaperItem))]
	public class CreateCardList : PostgameInitialisationSystem
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00003400 File Offset: 0x00001600
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SEndgameStats_9.GetSingleton<SEndgameStats>().IsExpGrant)
			{
				return;
			}
			DynamicBuffer<CEndgameUnlock> buffer = base.GetBuffer<CEndgameUnlock>(this._SingletonEntityQuery_SEndgameStats_9.GetSingletonEntity());
			bool flag = false;
			for (int i = 0; i < buffer.Length; i++)
			{
				if (!buffer[i].FromFranchise && buffer[i].Type == CardType.Default && buffer[i].Type == CardType.HalloweenTreat && buffer[i].Type == CardType.HalloweenTrick)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CNewsItem),
				typeof(CNewsCards),
				typeof(CRequiresView)
			});
			base.EntityManager.SetComponentData<CNewsItem>(entity, new CNewsItem
			{
				Type = NewsItemType.CardList
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.NewsItem
			});
			base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_10.GetSingletonEntity()).Add(new SNewsList
			{
				Item = entity
			});
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003630 File Offset: 0x00001830
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_9 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
			this._SingletonEntityQuery_Marker_10 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SNewsList.Marker>() });
		}

		// Token: 0x04000014 RID: 20
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_9;

		// Token: 0x04000015 RID: 21
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_Marker_10;
	}
}
