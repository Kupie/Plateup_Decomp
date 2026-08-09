using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000370 RID: 880
	public struct CCustomerState : IComponentData
	{
		// Token: 0x06000A05 RID: 2565 RVA: 0x000287CE File Offset: 0x000269CE
		public static implicit operator CCustomerState.State(CCustomerState x)
		{
			return x.CurrentState;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000287D8 File Offset: 0x000269D8
		public static implicit operator CCustomerState(CCustomerState.State x)
		{
			return new CCustomerState
			{
				CurrentState = x
			};
		}

		// Token: 0x0400094D RID: 2381
		public CCustomerState.State CurrentState;

		// Token: 0x02000371 RID: 881
		public enum State
		{
			// Token: 0x0400094F RID: 2383
			Normal,
			// Token: 0x04000950 RID: 2384
			Queue,
			// Token: 0x04000951 RID: 2385
			AtTable,
			// Token: 0x04000952 RID: 2386
			AtBuffet
		}
	}
}
