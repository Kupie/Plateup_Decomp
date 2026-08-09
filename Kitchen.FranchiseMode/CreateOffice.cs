using System;
using KitchenData;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000B4 RID: 180
	public class CreateOffice : FranchiseFirstFrameSystem
	{
		// Token: 0x060001EB RID: 491 RVA: 0x0000C608 File Offset: 0x0000A808
		protected override void OnUpdate()
		{
			this.CreateDrawingBoard(LobbyPositionAnchors.Office);
			this.Create(base.Data.Get<Appliance>(AssetReference.SettingSelector), LobbyPositionAnchors.Office + new Vector3(-4f, 0f, 0f), Vector3.forward);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000C65C File Offset: 0x0000A85C
		private void CreateDrawingBoard(Vector3 location)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(SLayoutPedestal),
				typeof(SSelectedLayoutPedestal),
				typeof(CItemHolder)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = -760874610
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location + new Vector3(-1f, 0f, 0f), quaternion.LookRotation(new float3(0f, 0f, 1f), new float3(0f, 1f, 0f))));
			Entity entity2 = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(SSeededLayoutPedestal),
				typeof(CItemHolder),
				typeof(CPreventItemTransfer),
				typeof(CHideView)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity2, new CCreateAppliance
			{
				ID = 1363960331
			});
			entityManager.SetComponentData<CPosition>(entity2, new CPosition(location + new Vector3(-1f, 0f, 0f), quaternion.LookRotation(new float3(0f, 0f, 1f), new float3(0f, 1f, 0f))));
			Entity entity3 = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(SDishPedestal),
				typeof(CItemHolder)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity3, new CCreateAppliance
			{
				ID = -1528441435
			});
			entityManager.SetComponentData<CPosition>(entity3, new CPosition(location + new Vector3(1f, 0f, 0f), quaternion.LookRotation(new float3(0f, 0f, 1f), new float3(0f, 1f, 0f))));
			Entity entity4 = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(SFixedDishPedestal),
				typeof(CItemHolder),
				typeof(CHideView)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity4, new CCreateAppliance
			{
				ID = -232172209
			});
			entityManager.SetComponentData<CPosition>(entity4, new CPosition(location + new Vector3(1f, 0f, 0f), quaternion.LookRotation(new float3(0f, 0f, 1f), new float3(0f, 1f, 0f))));
			Entity entity5 = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity5, new CCreateAppliance
			{
				ID = 359655899
			});
			entityManager.SetComponentData<CPosition>(entity5, new CPosition(location, quaternion.LookRotation(new float3(0f, 0f, 1f), new float3(0f, 1f, 0f))));
			Entity entity6 = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CFranchiseTutorialPrompt)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity6, new CCreateAppliance
			{
				ID = -1000906413
			});
			entityManager.SetComponentData<CPosition>(entity6, new CPosition(location + new Vector3(3.5f, 0f, 0f), quaternion.LookRotation(new float3(0f, 0f, 1f), new float3(0f, 1f, 0f))));
			entityManager.SetComponentData<CFranchiseTutorialPrompt>(entity6, new CFranchiseTutorialPrompt
			{
				LocalisationKey = "TUTORIAL_HEAT"
			});
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
