using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001B RID: 27
	[UpdateInGroup(typeof(DestructionGroup))]
	public class DestroyCustomersAtNight : NightSystem
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00003B58 File Offset: 0x00001D58
		protected override void Initialise()
		{
			base.Initialise();
			this.Query = base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					Any = new ComponentType[]
					{
						typeof(CCustomer),
						typeof(CCustomerGroup)
					}
				}
			});
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003BC0 File Offset: 0x00001DC0
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Query);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000030 RID: 48
		private EntityQuery Query;
	}
}
