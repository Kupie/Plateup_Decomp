using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000E RID: 14
	[UpdateInGroup(typeof(ChangeModeGroup), OrderLast = true)]
	public class CreateExitButtonItem : PostgameInitialisationSystem
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00003690 File Offset: 0x00001890
		protected override void OnUpdate()
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CNewsItem),
				typeof(CRequiresView)
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.NewsItem
			});
			base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_11.GetSingletonEntity()).Add(new SNewsList
			{
				Item = entity
			});
			if (this._SingletonEntityQuery_SEndgameStats_12.GetSingleton<SEndgameStats>().IsFranchiseCreation)
			{
				base.EntityManager.SetComponentData<CNewsItem>(entity, new CNewsItem
				{
					Type = NewsItemType.CreateFranchise
				});
				return;
			}
			base.EntityManager.SetComponentData<CNewsItem>(entity, new CNewsItem
			{
				Type = NewsItemType.ExitButton
			});
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000380C File Offset: 0x00001A0C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_Marker_11 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SNewsList.Marker>() });
			this._SingletonEntityQuery_SEndgameStats_12 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
		}

		// Token: 0x04000016 RID: 22
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_Marker_11;

		// Token: 0x04000017 RID: 23
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_12;
	}
}
