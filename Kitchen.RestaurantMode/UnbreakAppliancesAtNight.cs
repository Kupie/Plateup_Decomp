using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000095 RID: 149
	[UpdateInGroup(typeof(ApplianceProcessReactionGroup))]
	public class UnbreakAppliancesAtNight : NightSystem
	{
		// Token: 0x060001EB RID: 491 RVA: 0x00009C24 File Offset: 0x00007E24
		protected override void Initialise()
		{
			base.Initialise();
			this.ClearQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CIsBroken),
				typeof(CAppliance)
			}).None(new ComponentType[] { typeof(CPermanentlyBroken) }) });
			this.ClearQueryFire = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CIsOnFire),
				typeof(CAppliance)
			});
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00009CEC File Offset: 0x00007EEC
		protected override void OnUpdate()
		{
			base.EntityManager.RemoveComponent<CIsBroken>(this.ClearQuery);
			base.EntityManager.RemoveComponent<CIsOnFire>(this.ClearQueryFire);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400015A RID: 346
		private EntityQuery ClearQuery;

		// Token: 0x0400015B RID: 347
		private EntityQuery ClearQueryFire;
	}
}
