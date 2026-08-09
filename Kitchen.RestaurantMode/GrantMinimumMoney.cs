using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000201 RID: 513
	public class GrantMinimumMoney : GameSystemBase
	{
		// Token: 0x0600061B RID: 1563 RVA: 0x0001E4ED File Offset: 0x0001C6ED
		protected override void Initialise()
		{
			base.Initialise();
			this.Minimums = base.GetEntityQuery(new ComponentType[] { typeof(CMinimumMoney) });
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001E520 File Offset: 0x0001C720
		protected override void OnUpdate()
		{
			if (this.Minimums.IsEmpty)
			{
				return;
			}
			SMoney orDefault = base.GetOrDefault<SMoney>();
			int minimum = 0;
			this.Minimums.RunForEach(delegate(Entity e, CMinimumMoney m)
			{
				minimum += m.Amount;
			});
			if (orDefault < minimum)
			{
				orDefault.Amount = minimum;
				base.Set<SMoney>(orDefault);
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040004B4 RID: 1204
		private EntityQuery Minimums;
	}
}
