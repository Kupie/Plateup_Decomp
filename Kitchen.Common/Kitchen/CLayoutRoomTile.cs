using System;
using Kitchen.Layouts;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002FC RID: 764
	[InternalBufferCapacity(256)]
	public struct CLayoutRoomTile : IBufferElementData
	{
		// Token: 0x06000945 RID: 2373 RVA: 0x00028670 File Offset: 0x00026870
		public bool CanReach(Orientation o)
		{
			switch (o)
			{
			case Orientation.Right:
				return this.Reachability[1, 0];
			case Orientation.Down:
				return this.Reachability[0, -1];
			case Orientation.Right | Orientation.Down:
				break;
			case Orientation.Left:
				return this.Reachability[-1, 0];
			default:
				if (o == Orientation.Up)
				{
					return this.Reachability[0, 1];
				}
				break;
			}
			return false;
		}

		// Token: 0x04000809 RID: 2057
		public Vector3 Position;

		// Token: 0x0400080A RID: 2058
		public int RoomID;

		// Token: 0x0400080B RID: 2059
		public RoomType Type;

		// Token: 0x0400080C RID: 2060
		public bool HasFeature;

		// Token: 0x0400080D RID: 2061
		public Reachability Reachability;
	}
}
