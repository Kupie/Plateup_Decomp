using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000C7 RID: 199
	[UpdateInGroup(typeof(LowPriorityInteractionGroup))]
	public class InteractRotatePush : InteractionSystem
	{
		// Token: 0x06000143 RID: 323 RVA: 0x000083B3 File Offset: 0x000065B3
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CConveyPushRotatable>(data.Target, out this.Rotatable) && this.Rotatable.Target != Orientation.Null;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000083DC File Offset: 0x000065DC
		protected override void Perform(ref InteractionData data)
		{
			this.Rotatable.Target = this.Rotatable.Target.RotateCW();
			if (this.Rotatable.Target == Orientation.Down)
			{
				this.Rotatable.Target = Orientation.Left;
			}
			base.Set<CConveyPushRotatable>(data.Target, this.Rotatable);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000183 RID: 387
		private CConveyPushRotatable Rotatable;
	}
}
