using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200004A RID: 74
	public class DestroyAppliancesAtNight : NightSystem
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00006795 File Offset: 0x00004995
		protected override void Initialise()
		{
			base.Initialise();
			this.DestroyApplianceAtNight = base.GetEntityQuery(new ComponentType[] { typeof(CDestroyApplianceAtNight) });
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000067C8 File Offset: 0x000049C8
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.DestroyApplianceAtNight);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000A1 RID: 161
		private EntityQuery DestroyApplianceAtNight;
	}
}
