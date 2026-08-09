using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000036 RID: 54
	public class DestroyAppliancesAtDay : StartOfDaySystem
	{
		// Token: 0x0600008E RID: 142 RVA: 0x00005642 File Offset: 0x00003842
		protected override void Initialise()
		{
			base.Initialise();
			this.Appliances = base.GetEntityQuery(new ComponentType[] { typeof(CDestroyApplianceAtDay) });
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005674 File Offset: 0x00003874
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Appliances);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005695 File Offset: 0x00003895
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000077 RID: 119
		private EntityQuery Appliances;
	}
}
