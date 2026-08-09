using System;

namespace Kitchen
{
	// Token: 0x02000005 RID: 5
	public struct ProgressInfo : IComparable<ProgressInfo>
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		public int CompareTo(ProgressInfo other)
		{
			int num = this.Level.CompareTo(other.Level);
			if (num != 0)
			{
				return num;
			}
			return this.Exp.CompareTo(other.Exp);
		}

		// Token: 0x04000009 RID: 9
		public int Level;

		// Token: 0x0400000A RID: 10
		public int Exp;
	}
}
