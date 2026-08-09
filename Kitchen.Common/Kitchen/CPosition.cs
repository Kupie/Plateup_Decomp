using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004C2 RID: 1218
	public struct CPosition : IComponentData
	{
		// Token: 0x06000DD5 RID: 3541 RVA: 0x0003C470 File Offset: 0x0003A670
		public CPosition(Vector3 position, quaternion rotation)
		{
			this.Position = position;
			this.Rotation = rotation;
			this.ForceSnap = true;
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0003C487 File Offset: 0x0003A687
		public CPosition(Vector3 position)
		{
			this.Position = position;
			this.Rotation = quaternion.identity;
			this.ForceSnap = true;
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0003C4A2 File Offset: 0x0003A6A2
		public CPosition(float x, float y, float z = 0f)
		{
			this.Position = new Vector3(x, y, z);
			this.Rotation = quaternion.identity;
			this.ForceSnap = true;
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0003C4C4 File Offset: 0x0003A6C4
		public static CPosition Rounded(Vector3 position)
		{
			return new CPosition(math.round(position));
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0003C4DB File Offset: 0x0003A6DB
		public static CPosition Hidden
		{
			get
			{
				return new CPosition(new Vector3(-1000f, -1000f, -1000f));
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0003C4F6 File Offset: 0x0003A6F6
		public readonly Vector3 Forward(float amount)
		{
			return math.mul(this.Rotation, new float3(0f, 0f, amount));
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0003C518 File Offset: 0x0003A718
		public readonly Vector3 Right(float amount)
		{
			return math.mul(this.Rotation, new float3(amount, 0f, 0f));
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0003C53A File Offset: 0x0003A73A
		public static implicit operator CPosition(Vector2 pos)
		{
			return new CPosition(new Vector3(pos.x, 0f, pos.y));
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0003C557 File Offset: 0x0003A757
		public static implicit operator Vector2(CPosition pos)
		{
			return new Vector2(pos.Position.x, pos.Position.z);
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0003C574 File Offset: 0x0003A774
		public static implicit operator CPosition(Vector3 pos)
		{
			return new CPosition(pos);
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003C57C File Offset: 0x0003A77C
		public static implicit operator Vector3(CPosition pos)
		{
			return pos.Position;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0003C584 File Offset: 0x0003A784
		public static implicit operator CPosition(quaternion rot)
		{
			return new CPosition
			{
				Rotation = rot
			};
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0003C5A2 File Offset: 0x0003A7A2
		public static implicit operator quaternion(CPosition pos)
		{
			return pos.Rotation;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0003C5AA File Offset: 0x0003A7AA
		public readonly Vector3 ForwardPosition
		{
			get
			{
				return this.Position + this.Forward(1f);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0003C5C2 File Offset: 0x0003A7C2
		public readonly Vector3 BackwardPosition
		{
			get
			{
				return this.Position + this.Forward(-1f);
			}
		}

		// Token: 0x04000C51 RID: 3153
		public Vector3 Position;

		// Token: 0x04000C52 RID: 3154
		public quaternion Rotation;

		// Token: 0x04000C53 RID: 3155
		public bool ForceSnap;
	}
}
