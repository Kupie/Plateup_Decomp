using System;
using System.Linq;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000014 RID: 20
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateFranchiseBuilder : GenericSystemBase
	{
		// Token: 0x0600003B RID: 59 RVA: 0x0000380F File Offset: 0x00001A0F
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SCreateScene>();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003820 File Offset: 0x00001A20
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SCreateScene_8.GetSingleton<SCreateScene>().Type != SceneType.FranchiseBuilder)
			{
				return;
			}
			Entity singletonEntity = this._SingletonEntityQuery_SCreateScene_8.GetSingletonEntity();
			base.EntityManager.DestroyEntity(singletonEntity);
			base.MarkTransitionStageCompleted();
			base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SFranchiseBuilderMarker),
				typeof(SGameplayMarker),
				typeof(CGamePauseBlock)
			});
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SLayout),
				typeof(CLayoutOccupant),
				typeof(CLayoutRoomTile),
				typeof(CLayoutFeature)
			});
			NativeArray<CEndgameUnlock> nativeArray = base.GetBuffer<CEndgameUnlock>(this._SingletonEntityQuery_SEndgameStats_9.GetSingletonEntity()).ToNativeArray(Allocator.Temp);
			int num = nativeArray.Count((CEndgameUnlock c) => !c.FromFranchise);
			nativeArray.Dispose();
			int num2 = 15 + ((num > 30) ? 10 : 0);
			LayoutBlueprint.Blank(num * 2 + 8, num2, RoomType.Unassigned).ToEntity(base.EntityManager, entity);
			EntityManager entityManager = base.EntityManager;
			Entity entity2 = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity2, new CCreateAppliance
			{
				ID = AssetReference.BuilderFloor
			});
			entityManager.SetComponentData<CPosition>(entity2, new CPosition(Vector3.zero));
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003AD4 File Offset: 0x00001CD4
		private void AddBoundPoint(Vector3 p)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CMaintainInView),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.Marker
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(p));
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003B68 File Offset: 0x00001D68
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateScene_8 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateScene>() });
			this._SingletonEntityQuery_SEndgameStats_9 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
		}

		// Token: 0x04000034 RID: 52
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateScene_8;

		// Token: 0x04000035 RID: 53
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_9;
	}
}
