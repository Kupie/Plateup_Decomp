using System;

namespace Kitchen
{
	// Token: 0x020003E6 RID: 998
	public class GroupPromptForOrder : ItemInteractionSystem
	{
		// Token: 0x06000AFB RID: 2811 RVA: 0x0002CC68 File Offset: 0x0002AE68
		protected override bool IsPossible(ref InteractionData data)
		{
			CPartOfTableSet cpartOfTableSet;
			return base.Require<CPartOfTableSet>(data.Target, out cpartOfTableSet) && base.Has<CTableSet>(cpartOfTableSet) && base.Require<COccupiedByGroup>(cpartOfTableSet, out this.Group) && base.Has<CGroupReadyToOrder>(this.Group);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0002CCC3 File Offset: 0x0002AEC3
		protected override void Perform(ref InteractionData data)
		{
			data.Context.Add<CGroupPromptedForOrder>(this.Group);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000A62 RID: 2658
		private COccupiedByGroup Group;
	}
}
