using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000285 RID: 645
	[UpdateBefore(typeof(ItemTransferGroup))]
	public class SwitchVariableProvider : ItemInteractionSystem
	{
		// Token: 0x0600070C RID: 1804 RVA: 0x0001D345 File Offset: 0x0001B545
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CVariableProvider>(data.Target, out this.VariableProvider) && base.Require<CItemProvider>(data.Target, out this.Provider);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001D374 File Offset: 0x0001B574
		protected override void Perform(ref InteractionData data)
		{
			this.VariableProvider.Current = (this.VariableProvider.Current + 1) % 3;
			int provide = this.VariableProvider.Provide;
			base.SetComponent<CVariableProvider>(data.Target, this.VariableProvider);
			this.Provider.SetAsItem(provide);
			base.SetComponent<CItemProvider>(data.Target, this.Provider);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400063C RID: 1596
		private CVariableProvider VariableProvider;

		// Token: 0x0400063D RID: 1597
		private CItemProvider Provider;
	}
}
