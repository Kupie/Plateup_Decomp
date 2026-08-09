using System;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000036 RID: 54
	public abstract class TutorialSystem : GameSystemBase
	{
		// Token: 0x06000098 RID: 152 RVA: 0x0000579B File Offset: 0x0000399B
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<STutorialSystemMarker>();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000057AC File Offset: 0x000039AC
		protected Entity Create(Item ingredient, Vector3 location, Vector3 facing)
		{
			int num = ((ingredient.DedicatedProvider == null) ? base.Data.ReferableObjects.DefaultProvider.ID : ingredient.DedicatedProvider.ID);
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CItemProvider)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = num
			});
			entityManager.SetComponentData<CItemProvider>(entity, CItemProvider.InfiniteItemProvider(ingredient.ID));
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, quaternion.LookRotation(facing, new float3(0f, 1f, 0f))));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000058B0 File Offset: 0x00003AB0
		protected Entity Create(int appliance, Vector3 location, Vector3 facing)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = appliance
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, quaternion.LookRotation(facing, new float3(0f, 1f, 0f))));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005958 File Offset: 0x00003B58
		protected Entity Create(Appliance appliance, Vector3 location, Vector3 facing)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = appliance.ID
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, quaternion.LookRotation(facing, new float3(0f, 1f, 0f))));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005A08 File Offset: 0x00003C08
		protected void MoveToStage(TutorialStage stage)
		{
			this._SingletonEntityQuery_STutorialSystemMarker_4.SetSingleton<STutorialSystemMarker>(new STutorialSystemMarker
			{
				Stage = stage
			});
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new ComponentType[] { typeof(CTutorialBubble) }));
			base.World.Add<STutorialStageRequireSetup>();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005A90 File Offset: 0x00003C90
		protected void CreatePopup(Vector3 location, TutorialMessage text, Button prompt, InputPromptAnimation animation = InputPromptAnimation.Attention)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CPosition),
				typeof(CTutorialBubble)
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.TutorialBubble,
				ViewMode = ViewMode.WorldToScreen
			});
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(location));
			base.EntityManager.SetComponentData<CTutorialBubble>(entity, new CTutorialBubble
			{
				Text = text,
				ButtonPrompt = prompt,
				Animation = animation
			});
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005B6B File Offset: 0x00003D6B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_STutorialSystemMarker_4 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<STutorialSystemMarker>() });
		}

		// Token: 0x04000087 RID: 135
		private EntityQuery _SingletonEntityQuery_STutorialSystemMarker_4;
	}
}
