using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001F RID: 31
	public class ClearMoneyAtStartOfDay : StartOfDaySystem
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00004078 File Offset: 0x00002278
		protected override void OnUpdate()
		{
			if (!base.HasStatus(RestaurantStatus.ClearMoneyAtStartOfDay))
			{
				return;
			}
			this._SingletonEntityQuery_SMoney_5.SetSingleton<SMoney>(default(SMoney));
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000040BD File Offset: 0x000022BD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SMoney_5 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoney>() });
		}

		// Token: 0x04000036 RID: 54
		private EntityQuery _SingletonEntityQuery_SMoney_5;
	}
}
