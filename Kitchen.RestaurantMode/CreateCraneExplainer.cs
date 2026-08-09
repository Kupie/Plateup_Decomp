using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000027 RID: 39
	public class CreateCraneExplainer : NightSystem
	{
		// Token: 0x06000064 RID: 100 RVA: 0x000046BF File Offset: 0x000028BF
		protected override void Initialise()
		{
			base.Initialise();
			this.Upgrade = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeAdvancedBuildMode) });
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000046F0 File Offset: 0x000028F0
		protected override void OnUpdate()
		{
			bool flag = !this.Upgrade.IsEmpty;
			if (!base.Has<SKitchenMarker>())
			{
				return;
			}
			if (!flag)
			{
				return;
			}
			if (base.HasSingleton<CreateCraneExplainer.SAppliance>())
			{
				return;
			}
			Vector3 frontDoor = base.GetFrontDoor(false);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CreateCraneExplainer.SAppliance)
			});
			base.EntityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.AdvancedBuildModeIndicatorIngame
			});
			int num = ((frontDoor.x > 0f) ? (-1) : 1);
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(frontDoor + new Vector3((float)num, 0f, -3f)));
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400004D RID: 77
		private EntityQuery Upgrade;

		// Token: 0x02000028 RID: 40
		private struct SAppliance : IComponentData
		{
		}
	}
}
