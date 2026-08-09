using System;
using MessagePack;
using UnityEngine;

namespace Kitchen.Layouts
{
	// Token: 0x0200000E RID: 14
	[MessagePackObject(false)]
	[Serializable]
	public struct LayoutPosition : IEquatable<LayoutPosition>
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00003183 File Offset: 0x00001383
		public LayoutPosition(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003193 File Offset: 0x00001393
		public static implicit operator Vector2(LayoutPosition pos)
		{
			return new Vector2((float)pos.x, (float)pos.y);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000031A8 File Offset: 0x000013A8
		public static implicit operator LayoutPosition(Vector2 pos)
		{
			return new LayoutPosition((int)pos.x, (int)pos.y);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000031BD File Offset: 0x000013BD
		public static implicit operator Vector3(LayoutPosition pos)
		{
			return new Vector3((float)pos.x, 0f, (float)pos.y);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000031D7 File Offset: 0x000013D7
		public static implicit operator LayoutPosition(Vector3 pos)
		{
			return new LayoutPosition((int)pos.x, (int)pos.z);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000031EC File Offset: 0x000013EC
		public static implicit operator LayoutPosition(Orientation pos)
		{
			Vector3 vector = pos.ToOffset();
			return new LayoutPosition((int)vector.x, (int)vector.z);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003213 File Offset: 0x00001413
		public static LayoutPosition operator +(LayoutPosition p1)
		{
			return p1;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003216 File Offset: 0x00001416
		public static LayoutPosition operator -(LayoutPosition p1)
		{
			return new LayoutPosition(-p1.x, -p1.y);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000322B File Offset: 0x0000142B
		public static LayoutPosition operator +(LayoutPosition p1, LayoutPosition p2)
		{
			return new LayoutPosition(p1.x + p2.x, p1.y + p2.y);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000324C File Offset: 0x0000144C
		public static LayoutPosition operator -(LayoutPosition p1, LayoutPosition p2)
		{
			return new LayoutPosition(p1.x - p2.x, p1.y - p2.y);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000326D File Offset: 0x0000146D
		public bool Equals(LayoutPosition other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003290 File Offset: 0x00001490
		public override bool Equals(object obj)
		{
			if (obj is LayoutPosition)
			{
				LayoutPosition layoutPosition = (LayoutPosition)obj;
				return this.Equals(layoutPosition);
			}
			return false;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000032B5 File Offset: 0x000014B5
		public override int GetHashCode()
		{
			return this.x * 123128427 + this.y;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000032CA File Offset: 0x000014CA
		public static bool operator ==(LayoutPosition left, LayoutPosition right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000032D4 File Offset: 0x000014D4
		public static bool operator !=(LayoutPosition left, LayoutPosition right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0400002F RID: 47
		[Key(0)]
		public readonly int x;

		// Token: 0x04000030 RID: 48
		[Key(1)]
		public readonly int y;
	}
}
