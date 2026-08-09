using System;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004E2 RID: 1250
	public struct IntVector3 : IEquatable<IntVector3>
	{
		// Token: 0x06000E72 RID: 3698 RVA: 0x0003E326 File Offset: 0x0003C526
		public IntVector3(Vector3 vec)
		{
			this.x = Mathf.RoundToInt(vec.x);
			this.y = Mathf.RoundToInt(vec.y);
			this.z = Mathf.RoundToInt(vec.z);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0003E35B File Offset: 0x0003C55B
		public IntVector3(int a_x, int a_y, int a_z)
		{
			this.x = a_x;
			this.y = a_y;
			this.z = a_z;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0003E372 File Offset: 0x0003C572
		public static implicit operator IntVector3(CPosition p)
		{
			return new IntVector3(p);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x0003E37F File Offset: 0x0003C57F
		public static implicit operator IntVector3(Vector3 v)
		{
			return new IntVector3(v);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0003E387 File Offset: 0x0003C587
		public static implicit operator IntVector3(float3 v)
		{
			return new IntVector3(v);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0003E394 File Offset: 0x0003C594
		public static implicit operator Vector3(IntVector3 v)
		{
			return new Vector3((float)v.x, (float)v.y, (float)v.z);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0003E3B0 File Offset: 0x0003C5B0
		public static IntVector3 operator +(IntVector3 a, IntVector3 b)
		{
			return new IntVector3(a.x + b.x, a.y + b.y, a.z + b.z);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0003E3DE File Offset: 0x0003C5DE
		public static IntVector3 operator -(IntVector3 a, IntVector3 b)
		{
			return new IntVector3(a.x - b.x, a.y - b.y, a.z - b.z);
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x0003E40C File Offset: 0x0003C60C
		public bool IsZero
		{
			get
			{
				return this.x == 0 && this.y == 0 && this.z == 0;
			}
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0003E429 File Offset: 0x0003C629
		public bool Equals(IntVector3 other)
		{
			return this.x == other.x && this.y == other.y && this.z == other.z;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0003E458 File Offset: 0x0003C658
		public override bool Equals(object obj)
		{
			if (obj is IntVector3)
			{
				IntVector3 intVector = (IntVector3)obj;
				return this.Equals(intVector);
			}
			return false;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x0003E47D File Offset: 0x0003C67D
		public override int GetHashCode()
		{
			return (((this.x * 397) ^ this.y) * 397) ^ this.z;
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x0003E49F File Offset: 0x0003C69F
		public static bool operator ==(IntVector3 left, IntVector3 right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0003E4A9 File Offset: 0x0003C6A9
		public static bool operator !=(IntVector3 left, IntVector3 right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C79 RID: 3193
		public int x;

		// Token: 0x04000C7A RID: 3194
		public int y;

		// Token: 0x04000C7B RID: 3195
		public int z;
	}
}
