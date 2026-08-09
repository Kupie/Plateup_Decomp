using System;
using Unity.Entities;

namespace KitchenData
{
	// Token: 0x02000083 RID: 131
	public interface IPlayerSpecificUI
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000147 RID: 327
		Entity PlayerEntity { get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000148 RID: 328
		bool IsComplete { get; }
	}
}
