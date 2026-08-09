using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x0200044A RID: 1098
	public struct LocationComparer : IComparer<CAvailableAssignment>
	{
		// Token: 0x06000C26 RID: 3110 RVA: 0x00032AE8 File Offset: 0x00030CE8
		public int Compare(CAvailableAssignment x, CAvailableAssignment y)
		{
			int state = (int)x.State;
			int num = -state.CompareTo((int)y.State);
			if (num != 0)
			{
				return num;
			}
			return -x.Attractiveness.CompareTo(y.Attractiveness);
		}
	}
}
