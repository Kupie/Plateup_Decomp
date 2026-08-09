using System;
using Kitchen.Layouts;
using KitchenData;
using Platforms;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000B1 RID: 177
	public static class CreateLayoutHelper
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x0000C2F4 File Offset: 0x0000A4F4
		public static Entity ConstructLayout(EntityManager em, LayoutProfile profile, RestaurantSetting setting, int seed)
		{
			Entity entity = em.CreateEntity(new ComponentType[]
			{
				typeof(CStartingItem),
				typeof(CLayoutRoomTile),
				typeof(CLayoutFeature),
				typeof(CLayoutAppliancePlacement)
			});
			LayoutDecorator layoutDecorator = null;
			LayoutBlueprint layoutBlueprint = null;
			bool flag = false;
			for (int i = 0; i < CreateLayoutHelper.MapAttemptsMax; i++)
			{
				try
				{
					layoutBlueprint = profile.Graph.Build(seed + i);
					layoutDecorator = new LayoutDecorator(layoutBlueprint, profile, setting);
					layoutDecorator.AttemptDecoration();
					flag = true;
					break;
				}
				catch (LayoutFailureException ex)
				{
					if (PlatformSettings.IsDebugBuild)
					{
						Debug.Log(string.Format("Failed to build layout - {0}", ex));
					}
				}
			}
			if (!flag || ((layoutDecorator != null) ? layoutDecorator.Decorations : null) == null)
			{
				Debug.LogError(string.Format("Giving up after {0} attempts", CreateLayoutHelper.MapAttemptsMax));
				em.DestroyEntity(entity);
				return default(Entity);
			}
			layoutBlueprint.ToEntity(em, entity);
			DynamicBuffer<CLayoutAppliancePlacement> buffer = em.GetBuffer<CLayoutAppliancePlacement>(entity);
			foreach (CLayoutAppliancePlacement clayoutAppliancePlacement in layoutDecorator.Decorations)
			{
				buffer.Add(clayoutAppliancePlacement);
			}
			return entity;
		}

		// Token: 0x040001C1 RID: 449
		public static int MapAttemptsMax = 100;
	}
}
