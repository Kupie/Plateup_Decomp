using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000E3 RID: 227
	public class CustomersLeaveOnGameOver : GameOverSystem
	{
		// Token: 0x06000301 RID: 769 RVA: 0x0000D868 File Offset: 0x0000BA68
		protected override void Initialise()
		{
			base.Initialise();
			this.Query = base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					All = new ComponentType[] { typeof(CCustomerGroup) },
					None = new ComponentType[] { typeof(CGroupStartLeaving) }
				}
			});
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000D8DC File Offset: 0x0000BADC
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CGroupStartLeaving>(this.Query);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000D8FD File Offset: 0x0000BAFD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001FF RID: 511
		private EntityQuery Query;
	}
}
