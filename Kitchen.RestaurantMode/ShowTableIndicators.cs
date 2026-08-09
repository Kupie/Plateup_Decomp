using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000094 RID: 148
	public class ShowTableIndicators : NightSystem
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x00009BAC File Offset: 0x00007DAC
		protected override void Initialise()
		{
			base.Initialise();
			this.Indicators = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTableSetIndicator),
				typeof(CHideView)
			});
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00009C00 File Offset: 0x00007E00
		protected override void OnUpdate()
		{
			base.EntityManager.RemoveComponent<CHideView>(this.Indicators);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000159 RID: 345
		private EntityQuery Indicators;
	}
}
