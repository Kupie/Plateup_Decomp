using System;
using KitchenData;
using Platforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200001B RID: 27
	public class CreateContractRoom : FranchiseFirstFrameSystem
	{
		// Token: 0x0600003E RID: 62 RVA: 0x000033C9 File Offset: 0x000015C9
		protected override void Initialise()
		{
			base.Initialise();
			this.Franchises = base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseItem) });
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000033FC File Offset: 0x000015FC
		protected override void OnUpdate()
		{
			if (this.Franchises.IsEmpty || PlatformSettings.IsDemoMode)
			{
				this.Create(GameData.Main.Get<Appliance>(AssetReference.ContractLock), LobbyPositionAnchors.Contracts + new Vector3(-0.5f, 0f, 0f), Vector3.forward);
				return;
			}
			this.CreateProjector();
			this.CreateCardViewer();
			this.CreateScrapper();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000346C File Offset: 0x0000166C
		private void CreateProjector()
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CAvailableFranchises),
				typeof(RebuildKitchen.CNonKitchen),
				typeof(SFranchiseSelector)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.ContractProjector
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(LobbyPositionAnchors.Contracts + new Vector3(-2f, 0f, 0f)));
			DynamicBuffer<CAvailableFranchises> buffer = base.GetBuffer<CAvailableFranchises>(entity);
			using (NativeArray<Entity> nativeArray = this.Franchises.ToEntityArray(Allocator.Temp))
			{
				CAvailableFranchises cavailableFranchises = new CAvailableFranchises
				{
					Franchise = default(Entity)
				};
				buffer.Add(cavailableFranchises);
				foreach (Entity entity2 in nativeArray)
				{
					cavailableFranchises = new CAvailableFranchises
					{
						Franchise = entity2
					};
					buffer.Add(cavailableFranchises);
				}
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000035EC File Offset: 0x000017EC
		private void CreateCardViewer()
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CFranchiseCardViewer),
				typeof(CPreventItemTransfer),
				typeof(RebuildKitchen.CNonKitchen)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.CardViewer
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(LobbyPositionAnchors.Contracts + new Vector3(0f, 0f, -1f)));
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000036C4 File Offset: 0x000018C4
		private void CreateScrapper()
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CFranchiseScrapper),
				typeof(CPreventItemTransfer),
				typeof(RebuildKitchen.CNonKitchen)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.FranchiseShredder
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(LobbyPositionAnchors.Contracts + new Vector3(0f, 0f, 0f)));
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400004C RID: 76
		private EntityQuery Franchises;
	}
}
