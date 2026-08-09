using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000048 RID: 72
	public class ClearItemProcessesAtNight : StartOfNightSystem
	{
		// Token: 0x060000CB RID: 203 RVA: 0x000066E8 File Offset: 0x000048E8
		protected override void Initialise()
		{
			base.Initialise();
			this.UndergoingProcesses = base.GetEntityQuery(new ComponentType[] { typeof(CItemUndergoingProcess) });
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006718 File Offset: 0x00004918
		protected override void OnUpdate()
		{
			base.EntityManager.RemoveComponent<CItemUndergoingProcess>(this.UndergoingProcesses);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006739 File Offset: 0x00004939
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400009F RID: 159
		private EntityQuery UndergoingProcesses;
	}
}
