using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000093 RID: 147
	public class RotateAppliancesOnWalls : ApplianceInteractionSystem
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00009A94 File Offset: 0x00007C94
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CPosition>(data.Target, out this.Position) && base.Has<CMustHaveWall>(data.Target) && !base.Has<CFixedRotation>(data.Target) && base.Has<CAppliance>(data.Target);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00009AE8 File Offset: 0x00007CE8
		protected override void Perform(ref InteractionData data)
		{
			Orientation orientation = this.Position.Rotation.ToOrientation();
			CLayoutRoomTile tile = base.TileManager.GetTile(this.Position);
			for (int i = 1; i < 4; i++)
			{
				orientation = orientation.RotateCW();
				Vector3 vector = orientation.ToOffset();
				if (base.TileManager.GetRoom(this.Position + vector) != tile.RoomID && !tile.CanReach(orientation))
				{
					base.SetComponent<CPosition>(data.Target, new CPosition
					{
						Position = this.Position.Position,
						Rotation = orientation.ToRotation()
					});
					return;
				}
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00009A8B File Offset: 0x00007C8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000158 RID: 344
		private CPosition Position;
	}
}
