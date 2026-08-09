using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000449 RID: 1097
	public struct GroupComparer : IComparer<CWaitingGroup>
	{
		// Token: 0x06000C25 RID: 3109 RVA: 0x00032A58 File Offset: 0x00030C58
		public int Compare(CWaitingGroup x, CWaitingGroup y)
		{
			int num = ((x.ForceLocation != default(Entity)) ? ((y.ForceLocation != default(Entity)) ? 0 : (-1)) : ((y.ForceLocation != default(Entity)) ? 1 : 0));
			if (num != 0)
			{
				return num;
			}
			int state = (int)x.State;
			num = -state.CompareTo((int)y.State);
			if (num != 0)
			{
				return num;
			}
			return x.PatienceRemaining.CompareTo(y.PatienceRemaining);
		}
	}
}
