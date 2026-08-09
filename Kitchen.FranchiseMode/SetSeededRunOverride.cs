using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000E3 RID: 227
	public class SetSeededRunOverride : FranchiseSystem
	{
		// Token: 0x06000277 RID: 631 RVA: 0x0000F834 File Offset: 0x0000DA34
		protected override void Initialise()
		{
			base.Initialise();
			this.SeedFixers = base.GetEntityQuery(new ComponentType[] { typeof(CSeededRunInfo) });
			this.SettingSelectors = base.GetEntityQuery(new ComponentType[] { typeof(CSettingSelector) });
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000F898 File Offset: 0x0000DA98
		protected override void OnUpdate()
		{
			if (this.SeedFixers.IsEmpty)
			{
				return;
			}
			if (!base.Has<SLayoutPedestal>())
			{
				return;
			}
			if (!base.Has<SSeededLayoutPedestal>())
			{
				return;
			}
			EntityContext entityContext = new EntityContext(base.EntityManager);
			CSeededRunInfo cseededRunInfo = this.SeedFixers.First<CSeededRunInfo>();
			Entity singletonEntity = this._SingletonEntityQuery_SSeededLayoutPedestal_9.GetSingletonEntity();
			Entity singletonEntity2 = this._SingletonEntityQuery_SLayoutPedestal_10.GetSingletonEntity();
			bool isSeedOverride = cseededRunInfo.IsSeedOverride;
			entityContext.Ensure<CHideView>(singletonEntity2, isSeedOverride);
			entityContext.Ensure<CPreventItemTransfer>(singletonEntity2, isSeedOverride);
			entityContext.Ensure<CHideView>(singletonEntity, !isSeedOverride);
			entityContext.Ensure<SSelectedLayoutPedestal>(singletonEntity, isSeedOverride);
			entityContext.Ensure<SSelectedLayoutPedestal>(singletonEntity2, !isSeedOverride);
			CItemHolder citemHolder;
			if (!isSeedOverride || !base.Require<CItemHolder>(singletonEntity, out citemHolder))
			{
				return;
			}
			Seed fixedSeed = cseededRunInfo.FixedSeed;
			int num = CSettingSelector.IDFromQuery(this.SettingSelectors);
			CSetting csetting;
			if (base.Require<CSetting>(citemHolder, out csetting))
			{
				if (csetting.FixedSeed == fixedSeed && csetting.RestaurantSetting == num)
				{
					return;
				}
				base.EntityManager.DestroyEntity(citemHolder.HeldItem);
			}
			Entity entity = new LayoutSeed(fixedSeed).GenerateMap(base.EntityManager, num);
			base.EntityManager.SetComponentData<CItemHolder>(singletonEntity, entity);
			base.EntityManager.SetComponentData<CHeldBy>(entity, singletonEntity);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000FA98 File Offset: 0x0000DC98
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SSeededLayoutPedestal_9 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SSeededLayoutPedestal>() });
			this._SingletonEntityQuery_SLayoutPedestal_10 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLayoutPedestal>() });
		}

		// Token: 0x0400024C RID: 588
		private EntityQuery SeedFixers;

		// Token: 0x0400024D RID: 589
		private EntityQuery SettingSelectors;

		// Token: 0x0400024E RID: 590
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SSeededLayoutPedestal_9;

		// Token: 0x0400024F RID: 591
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLayoutPedestal_10;
	}
}
