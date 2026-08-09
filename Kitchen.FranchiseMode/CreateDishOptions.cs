using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Platforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000AE RID: 174
	[UpdateAfter(typeof(GrantUpgrades))]
	[UpdateAfter(typeof(CreateOffice))]
	public class CreateDishOptions : FranchiseFirstFrameSystem
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x0000BCDC File Offset: 0x00009EDC
		protected override void Initialise()
		{
			base.Initialise();
			this.DishUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CDishUpgrade) });
			this.DishSizeUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeExtraDish) });
			this.DishCabinetUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeDishCabinet) });
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000BD68 File Offset: 0x00009F68
		protected override void OnUpdate()
		{
			if (PlatformSettings.DebugQuickLoadLobby)
			{
				return;
			}
			bool flag = !this.DishCabinetUpgrades.IsEmpty;
			bool isDemoMode = PlatformSettings.IsDemoMode;
			Vector3 office = LobbyPositionAnchors.Office;
			List<Vector3> list = new List<Vector3>
			{
				new Vector3(4f, 0f, -4f),
				new Vector3(4f, 0f, -3f),
				new Vector3(4f, 0f, -5f),
				new Vector3(3f, 0f, -5f)
			};
			Vector3 vector = new Vector3(2.5f, 0f, 0f);
			if (!flag)
			{
				list.Add(new Vector3(2f, 0f, -5f));
			}
			NativeArray<CDishUpgrade> nativeArray = this.DishUpgrades.ToComponentDataArray<CDishUpgrade>(Allocator.Temp);
			int demo_dish = AssetReference.DishSteak;
			int demo_dish2 = AssetReference.DishStirFry;
			List<CDishUpgrade> list2;
			if (isDemoMode)
			{
				list2 = new List<CDishUpgrade>
				{
					new CDishUpgrade
					{
						DishID = demo_dish
					}
				};
				if (nativeArray.Any((CDishUpgrade d) => d.DishID == demo_dish2))
				{
					list2.Add(new CDishUpgrade
					{
						DishID = demo_dish2
					});
				}
				list2.AddRange(from d in nativeArray.ToList<CDishUpgrade>().Shuffle<CDishUpgrade>()
					where d.DishID != demo_dish && d.DishID != demo_dish2
					select d);
			}
			else
			{
				list2 = nativeArray.ToList<CDishUpgrade>().Shuffle<CDishUpgrade>();
			}
			if (!isDemoMode && flag)
			{
				this.CreateCabinet(office + vector);
			}
			int i = 0;
			if (AssetReference.AlwaysAvailableDish != 0)
			{
				list2 = list2.Where((CDishUpgrade x) => x.DishID != AssetReference.AlwaysAvailableDish).ToList<CDishUpgrade>();
				this.CreateFoodSource(office + list[i], base.Data.Get<Dish>(AssetReference.AlwaysAvailableDish), false);
				i++;
			}
			while (i < Mathf.Min(list.Count, 1 + this.DishSizeUpgrades.CalculateEntityCount()))
			{
				Dish dish;
				if (isDemoMode)
				{
					this.CreateFoodSource(office + list[i], (i < list2.Count<CDishUpgrade>()) ? base.Data.Get<Dish>(list2[i].DishID) : null, i != 0 && list2[i].DishID != demo_dish2);
				}
				else if (i < list2.Count && base.Data.TryGet<Dish>(list2[i].DishID, out dish, true))
				{
					this.CreateFoodSource(office + list[i], (i < list2.Count<CDishUpgrade>()) ? dish : null, false);
				}
				i++;
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000C05C File Offset: 0x0000A25C
		private void CreateCabinet(Vector3 location)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CDishSource),
				typeof(CItemHolder)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.DishCabinet
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location));
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000C104 File Offset: 0x0000A304
		private void CreateFoodSource(Vector3 location, Dish dish, bool demo_lock = false)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CDishSource),
				typeof(CItemHolder)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.DishPedestal
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location));
			if (dish != null)
			{
				Entity entity2 = entityManager.CreateEntity(new ComponentType[]
				{
					typeof(CCreateItem),
					typeof(CHeldBy),
					typeof(CHome)
				});
				entityManager.SetComponentData<CCreateItem>(entity2, new CCreateItem
				{
					ID = AssetReference.DishPaper
				});
				entityManager.SetComponentData<CHeldBy>(entity2, new CHeldBy
				{
					Holder = entity
				});
				entityManager.SetComponentData<CItemHolder>(entity, new CItemHolder
				{
					HeldItem = entity2
				});
				entityManager.SetComponentData<CHome>(entity2, entity);
				if (demo_lock)
				{
					entityManager.AddComponent(entity2, typeof(CDemoLock));
				}
				entityManager.AddComponentData<CDishChoice>(entity2, new CDishChoice
				{
					Dish = dish.ID
				});
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001BA RID: 442
		private EntityQuery DishUpgrades;

		// Token: 0x040001BB RID: 443
		private EntityQuery DishSizeUpgrades;

		// Token: 0x040001BC RID: 444
		private EntityQuery DishCabinetUpgrades;
	}
}
