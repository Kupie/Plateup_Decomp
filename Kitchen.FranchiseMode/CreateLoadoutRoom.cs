using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200009F RID: 159
	public class CreateLoadoutRoom : FranchiseFirstFrameSystem
	{
		// Token: 0x060001AC RID: 428 RVA: 0x0000A972 File Offset: 0x00008B72
		protected override void Initialise()
		{
			base.Initialise();
			this.Upgrade = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeAdvancedBuildMode) });
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		protected override void OnUpdate()
		{
			this.CreateStartSelector();
			base.Create(AssetReference.LoadingBayDecorations, LobbyPositionAnchors.Garage, Vector3.forward);
			if (!this.Upgrade.IsEmpty)
			{
				this.CreateAdvancedBuildModeCrane(new Vector3(-6f, 0f, -5f));
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		private void CreateAdvancedBuildModeCrane(Vector3 location)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.AdvancedBuildModeIndicator
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location));
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000AA70 File Offset: 0x00008C70
		private void CreateStartSelector()
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SBeginGameSelector) });
			base.EntityManager.AddComponentData<CGroupSelector>(entity, new CGroupSelector
			{
				Bounds = new Bounds(LobbyPositionAnchors.StartMarker, new Vector3(6f, 10f, 2f))
			});
			base.EntityManager.AddComponentData<CMaintainInView>(entity, new CMaintainInView
			{
				Radius = 4f
			});
			base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.GroupSelector
			});
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000174 RID: 372
		private EntityQuery Upgrade;
	}
}
