using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003F1 RID: 1009
	public class GroupUsePatienceReset : InteractionSystem
	{
		// Token: 0x06000B1F RID: 2847 RVA: 0x0002DA98 File Offset: 0x0002BC98
		protected override bool IsPossible(ref InteractionData data)
		{
			CPartOfTableSet cpartOfTableSet;
			CCustomerSettings ccustomerSettings;
			return base.Require<CPartOfTableSet>(data.Target, out cpartOfTableSet) && base.Has<CTableSet>(cpartOfTableSet) && base.Require<COccupiedByGroup>(cpartOfTableSet, out this.Group) && base.Require<CCustomerSettings>(this.Group, out ccustomerSettings) && base.Has<CGroupAwaitingOrder>(this.Group) && !base.Has<GroupUsePatienceReset.CPatienceResetUsed>(this.Group) && ccustomerSettings.Patience.ResetPatienceOption;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0002DB2E File Offset: 0x0002BD2E
		protected override void Perform(ref InteractionData data)
		{
			data.Context.Add<GroupUsePatienceReset.CPatienceResetUsed>(this.Group);
			data.Context.Add<GroupUsePatienceReset.CGivePatienceReset>(this.Group);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000A9A RID: 2714
		private COccupiedByGroup Group;

		// Token: 0x020003F2 RID: 1010
		public struct CPatienceResetUsed : IComponentData
		{
		}

		// Token: 0x020003F3 RID: 1011
		public struct CGivePatienceReset : IComponentData
		{
		}
	}
}
