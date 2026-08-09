using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000062 RID: 98
	public class DisableAutomaticAppliancesAtNight : RestaurantSystem
	{
		// Token: 0x0600013B RID: 315 RVA: 0x000078AF File Offset: 0x00005AAF
		protected override void Initialise()
		{
			base.Initialise();
			this.Appliances = base.GetEntityQuery(new ComponentType[] { typeof(CAppliance) });
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000078E0 File Offset: 0x00005AE0
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SIsDayTime>())
			{
				base.EntityManager.RemoveComponent<CDisableAutomation>(this.Appliances);
				return;
			}
			base.EntityManager.AddComponent<CDisableAutomation>(this.Appliances);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000E3 RID: 227
		public EntityQuery Appliances;
	}
}
