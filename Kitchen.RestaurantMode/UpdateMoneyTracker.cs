using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200002E RID: 46
	public class UpdateMoneyTracker : StartOfDaySystem
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00004C50 File Offset: 0x00002E50
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<SMoneyEarningsTracker>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SMoneyEarningsTracker) });
			}
			int amount = this._SingletonEntityQuery_SMoney_6.GetSingleton<SMoney>().Amount;
			this._SingletonEntityQuery_SMoneyEarningsTracker_7.SetSingleton<SMoneyEarningsTracker>(new SMoneyEarningsTracker
			{
				OldAmount = amount
			});
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004CE8 File Offset: 0x00002EE8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SMoney_6 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoneyEarningsTracker_7 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoneyEarningsTracker>() });
		}

		// Token: 0x0400005E RID: 94
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_6;

		// Token: 0x0400005F RID: 95
		private EntityQuery _SingletonEntityQuery_SMoneyEarningsTracker_7;
	}
}
