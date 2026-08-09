using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000292 RID: 658
	public class RotateChairs : ApplianceInteractionSystem
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Grab;
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00026D4C File Offset: 0x00024F4C
		protected override bool IsPossible(ref InteractionData data)
		{
			CItemHolder citemHolder;
			return base.Require<CApplianceGhostChair>(data.Attempt.Target, out this.Ghost) && base.Require<CPosition>(data.Attempt.Target, out this.Position) && base.RequireBuffer<CGhostChairTableCandidates>(data.Attempt.Target, out this.Candidates) && (!base.Require<CItemHolder>(data.Interactor, out citemHolder) || !(citemHolder.HeldItem != default(Entity))) && this.Candidates.Length > 1;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00026DE4 File Offset: 0x00024FE4
		protected override void Perform(ref InteractionData data)
		{
			for (int i = 0; i < this.Candidates.Length; i++)
			{
				if (this.Candidates[i].Table == this.Ghost.Table)
				{
					CGhostChairTableCandidates cghostChairTableCandidates = this.Candidates[(i + 1 + this.Candidates.Length) % this.Candidates.Length];
					this.Position.Rotation = cghostChairTableCandidates.Rotation;
					this.Ghost.Table = cghostChairTableCandidates.Table;
					base.Set<CApplianceGhostChair>(data.Attempt.Target, this.Ghost);
					base.Set<CPosition>(data.Attempt.Target, this.Position);
					return;
				}
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00009A8B File Offset: 0x00007C8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000685 RID: 1669
		private CApplianceGhostChair Ghost;

		// Token: 0x04000686 RID: 1670
		private DynamicBuffer<CGhostChairTableCandidates> Candidates;

		// Token: 0x04000687 RID: 1671
		private CPosition Position;
	}
}
