using System;
using KitchenData;
using Platforms;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000A6 RID: 166
	public class CreateLocationsRoom : FranchiseFirstFrameSystem
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x0000B040 File Offset: 0x00009240
		protected override void OnUpdate()
		{
			if (PlatformSettings.DebugQuickLoadLobby)
			{
				return;
			}
			Entity entity = base.Set<SSelectedLocation>();
			base.Set<CPersistThroughSceneChanges>(entity);
			base.Set<CDoNotPersist>(entity);
			float num = 1.1f;
			base.Create(AssetReference.FranchiseMap, new Vector3(-1f, 0f, 0f), Vector3.forward);
			bool flag = true;
			int num2 = 0;
			foreach (ValueTuple<World, SaveState> valueTuple in Persistence.FullWorld.All())
			{
				World item = valueTuple.Item1;
				SaveState item2 = valueTuple.Item2;
				num2++;
				Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CCreateAppliance),
					typeof(CPosition),
					typeof(CLocationChoice),
					typeof(CGenericInputIndicatorOffset)
				});
				CLocationChoice clocationChoice = new CLocationChoice
				{
					Slot = num2,
					State = item2
				};
				if (item2 == SaveState.Loaded)
				{
					EntityContext entityContext = new EntityContext(item.EntityManager);
					Entity entity3;
					CSetting csetting;
					if (entityContext.RequireEntity<SLayout>(out entity3) && entityContext.Require<CSetting>(entity3, out csetting))
					{
						clocationChoice.Setting = csetting.RestaurantSetting;
						clocationChoice.Seed = csetting.FixedSeed;
						clocationChoice.FranchiseTier = entityContext.GetOrDefault<CFranchiseTier>(entity3).Tier;
						clocationChoice.RunHeat = entityContext.GetOrDefault<SRunHeat>(entity3).Level;
						CRenameRestaurant crenameRestaurant;
						clocationChoice.RestaurantName = (entityContext.Require<CRenameRestaurant>(out crenameRestaurant) ? crenameRestaurant.Name : "");
						SRestaurantStartingName srestaurantStartingName;
						clocationChoice.RestaurantSafeName = (entityContext.Require<SRestaurantStartingName>(out srestaurantStartingName) ? srestaurantStartingName.Name : "");
						SDay sday;
						clocationChoice.Day = (entityContext.Require<SDay>(out sday) ? sday.Day : 0);
					}
					else
					{
						clocationChoice.State = SaveState.Failed;
					}
				}
				base.Set<CGenericInputIndicatorOffset>(entity2, new CGenericInputIndicatorOffset
				{
					Offset = new Vector3(0f, 2f, 0f)
				});
				switch (clocationChoice.State)
				{
				case SaveState.Empty:
					if (flag)
					{
						base.Set<SSelectedLocation>(entity, new SSelectedLocation
						{
							Valid = true,
							Selected = clocationChoice
						});
					}
					flag = false;
					break;
				case SaveState.Loaded:
					base.Set<CRequiresGenericInputIndicator>(entity2, new CRequiresGenericInputIndicator
					{
						Message = InputIndicatorMessage.ReloadSave
					});
					break;
				case SaveState.Failed:
					base.Set<CRequiresGenericInputIndicator>(entity2, new CRequiresGenericInputIndicator
					{
						Message = InputIndicatorMessage.AbandonSave
					});
					break;
				}
				Vector3 vector = new Vector3(-1f + num * (float)(num2 - 3), 0f, -0.5f);
				base.Set<CCreateAppliance>(entity2, new CCreateAppliance
				{
					ID = AssetReference.LocationLoader
				});
				base.Set<CPosition>(entity2, new CPosition
				{
					Position = vector
				});
				base.Set<CLocationChoice>(entity2, clocationChoice);
				Entity entity4 = this.Create(GameData.Main.Get<Appliance>(AssetReference.InteractionProxy), vector + new Vector3(0f, 0f, 1f), Vector3.forward);
				base.Set<CInteractionProxy>(entity4, new CInteractionProxy
				{
					Target = entity2,
					IsActive = true
				});
			}
			if (flag)
			{
				base.Set<SSelectedLocation>(entity, new SSelectedLocation
				{
					Valid = false
				});
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
