using System;

namespace Kitchen
{
	// Token: 0x02000202 RID: 514
	public class PseudoRenameNameplate : ApplianceInteractionSystem
	{
		// Token: 0x06000556 RID: 1366 RVA: 0x000166D7 File Offset: 0x000148D7
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CRenameRestaurant>(data.Target, out this.Nameplate);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void Perform(ref InteractionData data)
		{
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000164ED File Offset: 0x000146ED
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000494 RID: 1172
		private CRenameRestaurant Nameplate;
	}
}
