using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000175 RID: 373
	public class CreatePracticeTrigger : NightSystem
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x00015E8C File Offset: 0x0001408C
		protected override void OnUpdate()
		{
			if (base.HasSingleton<CreatePracticeTrigger.SPracticeTrigger>())
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CreatePracticeTrigger.SPracticeTrigger)
			});
			base.EntityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.PracticeModeTrigger
			});
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(base.GetPracticeTile()));
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x02000176 RID: 374
		private struct SPracticeTrigger : IComponentData
		{
		}
	}
}
