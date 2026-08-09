using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000100 RID: 256
	[UpdateInGroup(typeof(LowPriorityInteractionGroup))]
	public class PetCatInteraction : ItemInteractionSystem
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00003FE3 File Offset: 0x000021E3
		protected override bool RequireHold
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00005855 File Offset: 0x00003A55
		protected override bool RequirePress
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00011998 File Offset: 0x0000FB98
		protected override bool IsPossible(ref InteractionData data)
		{
			CCanBePetted ccanBePetted;
			return base.Require<CCanBePetted>(data.Target, out ccanBePetted);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00002B13 File Offset: 0x00000D13
		protected override void Perform(ref InteractionData data)
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000040BC File Offset: 0x000022BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
