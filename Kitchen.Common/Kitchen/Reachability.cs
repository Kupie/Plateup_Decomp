using System;
using Unity.Collections;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004F7 RID: 1271
	public struct Reachability
	{
		// Token: 0x06000EF0 RID: 3824 RVA: 0x0003FB3C File Offset: 0x0003DD3C
		public bool NextAdjacent(out Vector2 result, int base_offset = 0)
		{
			for (int i = base_offset; i < 32; i++)
			{
				if (this[i])
				{
					result = Reachability.GetOffset(i);
					return true;
				}
			}
			result = default(Vector2);
			return false;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0003FB78 File Offset: 0x0003DD78
		public bool GetDirectional(float x, float y)
		{
			int num = Mathf.RoundToInt(x);
			int num2 = Mathf.RoundToInt(y);
			return this[num, num2];
		}

		// Token: 0x170000B0 RID: 176
		public bool this[int dx, int dy]
		{
			get
			{
				return this.Matrix.IsSet(Reachability.Offset(dx, dy));
			}
			set
			{
				this.Matrix.SetBits(Reachability.Offset(dx, dy), value);
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0003FBC4 File Offset: 0x0003DDC4
		public static Reachability operator &(Reachability a, Reachability b)
		{
			Reachability reachability = default(Reachability);
			for (int i = 0; i < 32; i++)
			{
				reachability[i] = a[i] & b[i];
			}
			return reachability;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0003FC00 File Offset: 0x0003DE00
		public static Reachability operator |(Reachability a, Reachability b)
		{
			Reachability reachability = default(Reachability);
			for (int i = 0; i < 32; i++)
			{
				reachability[i] = a[i] | b[i];
			}
			return reachability;
		}

		// Token: 0x170000B1 RID: 177
		private bool this[int offset]
		{
			get
			{
				return this.Matrix.IsSet(offset);
			}
			set
			{
				this.Matrix.SetBits(offset, value);
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0003FC5C File Offset: 0x0003DE5C
		private static int Offset(int dx, int dy)
		{
			dx += 2;
			dy += 2;
			int num = dx + dy * 5;
			if (num < 0 || num > 31)
			{
				Debug.LogWarning(string.Format("Tried to access offset {0}, {1}", dx, dy));
				return 0;
			}
			return num;
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0003FCA0 File Offset: 0x0003DEA0
		private static Vector2 GetOffset(int index)
		{
			return new Vector2((float)(index % 5 - 2), (float)(index / 5 - 2));
		}

		// Token: 0x04000CB3 RID: 3251
		public BitField32 Matrix;
	}
}
