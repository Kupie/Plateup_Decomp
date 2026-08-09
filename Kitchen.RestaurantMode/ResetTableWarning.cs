using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000291 RID: 657
	[UpdateInGroup(typeof(TableUpdatesGroup), OrderFirst = true)]
	public class ResetTableWarning : RestaurantTableUpdateSystem
	{
		// Token: 0x060007D7 RID: 2007 RVA: 0x00026CFB File Offset: 0x00024EFB
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SStartDayWarnings>();
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00026D09 File Offset: 0x00024F09
		protected override void OnUpdate()
		{
			this._SingletonEntityQuery_SStartDayWarnings_66.SetSingleton<SStartDayWarnings>(SStartDayWarnings.Unknown);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00026D1E File Offset: 0x00024F1E
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SStartDayWarnings_66 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SStartDayWarnings>() });
		}

		// Token: 0x04000684 RID: 1668
		private EntityQuery _SingletonEntityQuery_SStartDayWarnings_66;
	}
}
