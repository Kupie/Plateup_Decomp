using System;

namespace Kitchen
{
	// Token: 0x02000246 RID: 582
	public class LockDeskIterators : ItemInteractionSystem
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x00019E3A File Offset: 0x0001803A
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CApplianceDeskIterate>(data.Target, out this.Desk) && !this.Desk.IsLocked;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00019E62 File Offset: 0x00018062
		protected override void Perform(ref InteractionData data)
		{
			this.Desk.IsLocked = true;
			data.Context.Set<CApplianceDeskIterate>(data.Target, this.Desk);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000568 RID: 1384
		private CApplianceDeskIterate Desk;
	}
}
