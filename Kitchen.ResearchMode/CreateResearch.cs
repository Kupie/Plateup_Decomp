using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000004 RID: 4
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateResearch : GenericSystemBase
	{
		// Token: 0x06000005 RID: 5 RVA: 0x0000218A File Offset: 0x0000038A
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SCreateScene>();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002198 File Offset: 0x00000398
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SCreateScene_0.GetSingleton<SCreateScene>().Type != SceneType.Research)
			{
				return;
			}
			Entity singletonEntity = this._SingletonEntityQuery_SCreateScene_0.GetSingletonEntity();
			base.EntityManager.DestroyEntity(singletonEntity);
			base.MarkTransitionStageCompleted();
			base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SResearchSystemMarker),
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
			LayoutBlueprint.Blank(20, 15, RoomType.Unassigned).ToEntity(base.EntityManager, entity);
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

		// Token: 0x06000007 RID: 7 RVA: 0x000023B4 File Offset: 0x000005B4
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

		// Token: 0x06000009 RID: 9 RVA: 0x00002448 File Offset: 0x00000648
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateScene_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateScene>() });
		}

		// Token: 0x04000001 RID: 1
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateScene_0;
	}
}
