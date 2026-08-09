using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Sirenix.Utilities;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200000A RID: 10
	[UpdateInGroup(typeof(CustomerCreationGroup))]
	public class CreateCustomerGroup : DaySystem
	{
		// Token: 0x0600000F RID: 15 RVA: 0x000024C0 File Offset: 0x000006C0
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000024F0 File Offset: 0x000006F0
		protected override void OnUpdate()
		{
			STime singleton = this._SingletonEntityQuery_STime_0.GetSingleton<STime>();
			NativeArray<Entity> nativeArray = this.ScheduledCustomers.ToEntityArray(Allocator.Temp);
			NativeArray<CScheduledCustomer> nativeArray2 = this.ScheduledCustomers.ToComponentDataArray<CScheduledCustomer>(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				Entity entity = nativeArray[i];
				CScheduledCustomer cscheduledCustomer = nativeArray2[i];
				if (singleton.TimeOfDayUnbounded > cscheduledCustomer.TimeOfDay)
				{
					CCustomerType ccustomerType;
					int num = (base.Require<CCustomerType>(entity, out ccustomerType) ? ccustomerType.Type : 0);
					CustomerType customerType;
					if (GameData.Main.TryGet<CustomerType>(num, out customerType, false))
					{
						this.NewGroup(customerType, cscheduledCustomer.GroupSize, cscheduledCustomer.IsCat);
					}
					base.EntityManager.DestroyEntity(entity);
				}
			}
			nativeArray.Dispose();
			nativeArray2.Dispose();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000263C File Offset: 0x0000083C
		public Entity NewGroup(CustomerType type_data, int customer_count, bool is_cat)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCustomerGroup),
				typeof(CPosition),
				typeof(CPatience),
				typeof(CCustomerSettings),
				typeof(CGroupArrive),
				typeof(CGroupMealPhase),
				typeof(CGroupReward),
				typeof(CGroupMember),
				typeof(CCustomerType)
			});
			base.EntityManager.SetComponentData<CGroupMealPhase>(entity, new CGroupMealPhase
			{
				Phase = MenuPhase.Starter
			});
			base.EntityManager.SetComponentData<CCustomerType>(entity, new CCustomerType(type_data.ID));
			base.EntityManager.SetComponentData<CPatience>(entity, new CPatience(PatienceReason.Seating));
			PatienceValues patienceValues = PatienceValues.Default.ApplyModifiers(type_data.PatienceModifiers, 0f);
			OrderingValues orderingValues = OrderingValues.Default.ApplyModifiers(type_data.OrderingModifiers, 0f);
			base.EntityManager.SetComponentData<CCustomerSettings>(entity, new CCustomerSettings
			{
				BasePatience = patienceValues,
				Patience = patienceValues,
				BaseOrdering = orderingValues,
				Ordering = orderingValues
			});
			for (int i = 0; i < customer_count; i++)
			{
				Entity entity2 = this.NewCustomer(entity, is_cat, type_data, i);
				base.EntityManager.GetBuffer<CGroupMember>(entity).Add(entity2);
			}
			return entity;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002820 File Offset: 0x00000A20
		protected Entity NewCustomer(Entity group, bool is_cat, CustomerType type, int index)
		{
			ViewType viewType = (is_cat ? ViewType.CustomerCat : ViewType.Customer);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCustomer),
				typeof(CPlayerCosmetics),
				typeof(CCustomerState),
				typeof(CBelongsToGroup),
				typeof(CPosition),
				typeof(CRequiresView),
				typeof(CCustomerType)
			});
			base.EntityManager.SetComponentData<CCustomer>(entity, new CCustomer
			{
				Scale = 1f,
				Speed = 1f
			});
			base.EntityManager.SetComponentData<CCustomerType>(entity, new CCustomerType(type.ID));
			bool flag = false;
			if (!type.Cosmetics.IsNullOrEmpty<PlayerCosmetic>())
			{
				flag = true;
				base.EntityManager.SetComponentData<CPlayerCosmetics>(entity, new CPlayerCosmetics
				{
					Cosmetics = new DataObjectList(type.Cosmetics.Random<PlayerCosmetic>().ID)
				});
			}
			CSetting setting;
			Entity entity2;
			if (!flag && base.RequireEntity<SLayout>(out entity2) && base.Require<CSetting>(entity2, out setting))
			{
				List<PlayerCosmetic> list = base.Data.Get<PlayerCosmetic>().Where(delegate(PlayerCosmetic c)
				{
					if (c.CosmeticType == CosmeticType.Hat)
					{
						return c.CustomerSettings.Select((RestaurantSetting r) => r.ID).Contains(setting.RestaurantSetting);
					}
					return false;
				}).ToList<PlayerCosmetic>();
				if (list.Count > 0)
				{
					base.EntityManager.SetComponentData<CPlayerCosmetics>(entity, new CPlayerCosmetics
					{
						Cosmetics = new DataObjectList(list.Random<PlayerCosmetic>().ID)
					});
				}
			}
			base.EntityManager.SetComponentData<CCustomerState>(entity, new CCustomerState
			{
				CurrentState = CCustomerState.State.Normal
			});
			base.EntityManager.SetComponentData<CBelongsToGroup>(entity, new CBelongsToGroup
			{
				Group = group,
				IndexInGroup = index
			});
			if (!is_cat)
			{
				base.EntityManager.AddComponent<TwitchNameList.CAssignName>(entity);
			}
			float x = base.Bounds.min.x;
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(new Vector3(x - 10f + (float)global::UnityEngine.Random.Range(-3, 3), 0f, (float)(-6 + global::UnityEngine.Random.Range(-1, 1)))));
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = viewType,
				PhysicsDriven = true
			});
			return entity;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002AE4 File Offset: 0x00000CE4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_STime_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<STime>() });
		}

		// Token: 0x0400000A RID: 10
		private EntityQuery ScheduledCustomers;

		// Token: 0x0400000B RID: 11
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STime_0;
	}
}
