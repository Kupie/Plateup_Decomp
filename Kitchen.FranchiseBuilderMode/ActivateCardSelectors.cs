using System;

namespace Kitchen
{
	// Token: 0x02000002 RID: 2
	public class ActivateCardSelectors : ItemInteractionSystem
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CCardPedestal>(data.Target, out this.Pedestal);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002064 File Offset: 0x00000264
		protected override void Perform(ref InteractionData data)
		{
			if (this.Pedestal.IsToggleable)
			{
				this.Pedestal.IsSelected = !this.Pedestal.IsSelected;
				base.SetComponent<CCardPedestal>(data.Target, this.Pedestal);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020A6 File Offset: 0x000002A6
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000001 RID: 1
		private CCardPedestal Pedestal;
	}
}
