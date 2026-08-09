using System;
using KitchenData;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200006C RID: 108
	public class CreateFranchiseKitchen : FranchiseFirstFrameSystem
	{
		// Token: 0x06000146 RID: 326 RVA: 0x00007E44 File Offset: 0x00006044
		protected override void OnUpdate()
		{
			Vector3 kitchen = LobbyPositionAnchors.Kitchen;
			this.CreateSlot(kitchen + new Vector3(0f, 0f, 0f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(1f, 0f, 0f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(2f, 0f, 0f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(3f, 0f, 0f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(-1f, 0f, 0f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(-1f, 0f, -2f), Vector3.left);
			this.CreateSlot(kitchen + new Vector3(-1f, 0f, -1f), Vector3.left);
			this.CreateSlot(kitchen + new Vector3(1f, 0f, -2f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(2f, 0f, -2f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(5f, 0f, 0f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(5f, 0f, -1f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(5f, 0f, -2f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(5f, 0f, -3f), Vector3.forward);
			this.CreateSlot(kitchen + new Vector3(5f, 0f, -4f), Vector3.forward);
			Entity entity = this.Create(GameData.Main.Get<Appliance>(AssetReference.FranchiseKitchenTutorial), kitchen + new Vector3(4f, 0f, 0f), Vector3.forward);
			base.EntityManager.AddComponent<CFranchiseKitchenTutorialPrompt>(entity);
			this.Create(GameData.Main.Get<Appliance>(AssetReference.Sink), kitchen + new Vector3(1f, 0f, -3f), Vector3.back);
			this.Create(GameData.Main.Get<Appliance>(AssetReference.Counter), kitchen + new Vector3(2f, 0f, -3f), Vector3.back);
			this.Create(GameData.Main.Get<Appliance>(AssetReference.Counter), kitchen + new Vector3(3f, 0f, -3f), Vector3.back);
			Entity entity2 = this.Create(GameData.Main.Get<Appliance>(AssetReference.TutorialTable), kitchen + new Vector3(0f, 0f, -4f), Vector3.forward);
			Entity entity3 = this.Create(GameData.Main.Get<Appliance>(AssetReference.Chair), kitchen + new Vector3(-1f, 0f, -4f), Vector3.left);
			Entity entity4 = this.Create(GameData.Main.Get<Appliance>(AssetReference.Chair), kitchen + new Vector3(1f, 0f, -4f), Vector3.right);
			base.EntityManager.AddComponentData<CInteractionProxy>(entity3, new CInteractionProxy
			{
				Target = entity2,
				IsActive = true
			});
			base.EntityManager.AddComponentData<CInteractionProxy>(entity4, new CInteractionProxy
			{
				Target = entity2,
				IsActive = true
			});
			this.Create(GameData.Main.Get<Appliance>(AssetReference.InfiniteBin), kitchen + new Vector3(-1f, 0f, -3f), Vector3.back);
			if (!base.HasSingleton<SPerformTableUpdate>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPerformTableUpdate) });
			}
			base.EntityManager.AddComponentData<RebuildKitchen.CRebuildKitchen>(base.EntityManager.CreateEntity(), new RebuildKitchen.CRebuildKitchen
			{
				Dish = AssetReference.DishSteak
			});
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000082D8 File Offset: 0x000064D8
		protected void CreateSlot(Vector3 pos, Vector3 face)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(RebuildKitchen.CFranchiseKitchenSlot) });
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(pos, quaternion.LookRotation(face, new float3(0f, 1f, 0f))));
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
