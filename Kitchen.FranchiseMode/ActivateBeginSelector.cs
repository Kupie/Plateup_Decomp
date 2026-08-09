using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000114 RID: 276
	public class ActivateBeginSelector : FranchiseSystem
	{
		// Token: 0x06000319 RID: 793 RVA: 0x000124E8 File Offset: 0x000106E8
		protected override void OnUpdate()
		{
			if (!base.Has<SBeginGameSelector>())
			{
				return;
			}
			bool isReady = this._SingletonEntityQuery_SLoadoutStatus_11.GetSingleton<SLoadoutStatus>().IsReady;
			Entity singletonEntity = this._SingletonEntityQuery_SBeginGameSelector_12.GetSingletonEntity();
			if (base.HasComponent<CSelectorEnabled>(singletonEntity))
			{
				if (!isReady)
				{
					base.EntityManager.RemoveComponent<CSelectorEnabled>(singletonEntity);
					return;
				}
			}
			else if (isReady)
			{
				base.EntityManager.AddComponent<CSelectorEnabled>(singletonEntity);
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00012590 File Offset: 0x00010790
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SLoadoutStatus_11 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLoadoutStatus>() });
			this._SingletonEntityQuery_SBeginGameSelector_12 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SBeginGameSelector>() });
		}

		// Token: 0x040002CF RID: 719
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLoadoutStatus_11;

		// Token: 0x040002D0 RID: 720
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SBeginGameSelector_12;
	}
}
