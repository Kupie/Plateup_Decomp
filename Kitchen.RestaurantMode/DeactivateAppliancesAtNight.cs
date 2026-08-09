using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000049 RID: 73
	public class DeactivateAppliancesAtNight : StartOfNightSystem
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00006741 File Offset: 0x00004941
		protected override void Initialise()
		{
			base.Initialise();
			this.DeactivateAppliances = base.GetEntityQuery(new ComponentType[] { typeof(CDeactivateAtNight) });
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006774 File Offset: 0x00004974
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CIsInactive>(this.DeactivateAppliances);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006739 File Offset: 0x00004939
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000A0 RID: 160
		private EntityQuery DeactivateAppliances;
	}
}
