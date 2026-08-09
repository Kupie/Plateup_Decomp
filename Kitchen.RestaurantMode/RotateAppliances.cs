using System;
using Unity.Mathematics;

namespace Kitchen
{
	// Token: 0x02000092 RID: 146
	public class RotateAppliances : ApplianceInteractionSystem
	{
		// Token: 0x060001DF RID: 479 RVA: 0x000099D8 File Offset: 0x00007BD8
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CPosition>(data.Target, out this.Position) && !base.Has<CMustHaveWall>(data.Target) && !base.Has<CFixedRotation>(data.Target) && base.Has<CAppliance>(data.Target);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00009A2C File Offset: 0x00007C2C
		protected override void Perform(ref InteractionData data)
		{
			quaternion quaternion = math.mul(quaternion.RotateY(1.5707964f), this.Position.Rotation);
			base.SetComponent<CPosition>(data.Target, new CPosition
			{
				Position = this.Position.Position,
				Rotation = quaternion
			});
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00009A8B File Offset: 0x00007C8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000157 RID: 343
		private CPosition Position;
	}
}
