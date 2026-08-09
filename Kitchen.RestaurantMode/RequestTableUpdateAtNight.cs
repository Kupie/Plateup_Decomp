using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200028B RID: 651
	public class RequestTableUpdateAtNight : NightSystem
	{
		// Token: 0x060007C5 RID: 1989 RVA: 0x00026718 File Offset: 0x00024918
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<SPerformTableUpdate>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPerformTableUpdate) });
			}
			bool flag = base.HasSingleton<SIsNightFirstUpdate>();
			bool flag2 = base.HasSingleton<CreateNewKitchen.SKitchenFirstFrame>();
			SPerformTableUpdate sperformTableUpdate = new SPerformTableUpdate
			{
				EnforcePaths = true,
				ReplaceWithDisabledGhosts = (flag && !flag2),
				PathingSource = SPerformTableUpdate.DefaultPathingSource
			};
			this._SingletonEntityQuery_SPerformTableUpdate_65.SetSingleton<SPerformTableUpdate>(sperformTableUpdate);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000267EF File Offset: 0x000249EF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPerformTableUpdate_65 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SPerformTableUpdate>() });
		}

		// Token: 0x04000670 RID: 1648
		private EntityQuery _SingletonEntityQuery_SPerformTableUpdate_65;
	}
}
