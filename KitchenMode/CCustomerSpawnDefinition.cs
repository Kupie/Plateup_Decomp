using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000368 RID: 872
	public struct CCustomerSpawnDefinition : IComponentData
	{
		// Token: 0x060009FB RID: 2555 RVA: 0x0002871E File Offset: 0x0002691E
		public CCustomerSpawnDefinition(float p)
		{
			this.Probability = p;
		}

		// Token: 0x04000941 RID: 2369
		public float Probability;
	}
}
