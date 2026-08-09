using System;

namespace Kitchen
{
	// Token: 0x020002AD RID: 685
	public struct Priority
	{
		// Token: 0x0600085D RID: 2141 RVA: 0x000228F9 File Offset: 0x00020AF9
		public Priority AddPriority(int level)
		{
			return this.Value + (int)Math.Pow(2.0, (double)level);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00022918 File Offset: 0x00020B18
		public Priority RemovePriority(int level)
		{
			return this.Value - (int)Math.Pow(2.0, (double)level);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00022937 File Offset: 0x00020B37
		public static implicit operator int(Priority p)
		{
			return p.Value;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00022940 File Offset: 0x00020B40
		public static implicit operator Priority(int p)
		{
			return new Priority
			{
				Value = p
			};
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0002295E File Offset: 0x00020B5E
		public static Priority operator +(Priority p, int value)
		{
			return p.AddPriority(value);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00022968 File Offset: 0x00020B68
		public static Priority operator -(Priority p, int value)
		{
			return p.RemovePriority(value);
		}

		// Token: 0x04000727 RID: 1831
		public int Value;
	}
}
