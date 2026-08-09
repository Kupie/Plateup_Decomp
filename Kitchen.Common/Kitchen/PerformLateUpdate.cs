using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000540 RID: 1344
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
	[FilterModes(AllowedModes = GameSetupMode.All)]
	public class PerformLateUpdate : GenericSystemBase
	{
		// Token: 0x06000FEE RID: 4078 RVA: 0x000426A3 File Offset: 0x000408A3
		protected override void OnUpdate()
		{
			if (this.RouterManager == null)
			{
				this.RouterManager = base.World.GetExistingSystem<RouterManager>();
			}
			this.RouterManager.OnLateUpdate();
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000D69 RID: 3433
		protected RouterManager RouterManager;
	}
}
