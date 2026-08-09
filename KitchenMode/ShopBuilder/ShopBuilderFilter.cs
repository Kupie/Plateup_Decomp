using System;
using Unity.Entities;

namespace Kitchen.ShopBuilder
{
	// Token: 0x020006EA RID: 1770
	[UpdateInGroup(typeof(ShopOptionGroup))]
	public abstract class ShopBuilderFilter : GameSystemBase
	{
		// Token: 0x060013DD RID: 5085
		protected abstract void Filter();

		// Token: 0x060013DE RID: 5086 RVA: 0x0000224F File Offset: 0x0000044F
		protected virtual void BeforeRun()
		{
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x0000224F File Offset: 0x0000044F
		protected virtual void AfterRun()
		{
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0000224F File Offset: 0x0000044F
		protected virtual void OnStartOfDay()
		{
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x000553E1 File Offset: 0x000535E1
		protected override void OnUpdate()
		{
			if (!base.Has<SKitchenMarker>())
			{
				return;
			}
			if (base.Has<SIsDayFirstUpdate>() || this.RequireRebuild)
			{
				this.OnStartOfDay();
				this.RequireRebuild = false;
			}
			this.BeforeRun();
			this.Filter();
			this.AfterRun();
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x0005541B File Offset: 0x0005361B
		public override void AfterLoading(SaveSystemType system_type)
		{
			this.RequireRebuild = true;
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040013BE RID: 5054
		private bool RequireRebuild;
	}
}
