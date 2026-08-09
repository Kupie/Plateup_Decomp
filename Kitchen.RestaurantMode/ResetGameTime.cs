using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200012F RID: 303
	[UpdateInGroup(typeof(CreationGroup))]
	public class ResetGameTime : RestaurantInitialisationSystem
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x000127CF File Offset: 0x000109CF
		protected override void OnUpdate()
		{
			UpdateTime.Reset(base.EntityManager);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x000127E1 File Offset: 0x000109E1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
