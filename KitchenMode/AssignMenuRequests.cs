using System;
using System.Collections.Generic;
using KitchenData;
using Sirenix.Utilities;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003B1 RID: 945
	public class AssignMenuRequests : GameSystemBase
	{
		// Token: 0x06000A2C RID: 2604 RVA: 0x00028EE4 File Offset: 0x000270E4
		protected override void Initialise()
		{
			base.Initialise();
			this.Requests = base.GetEntityQuery(new ComponentType[] { typeof(CRequestWaitingForItem) });
			this.Encouragers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(COrderEncourager),
				typeof(CPosition),
				typeof(CItemHolder)
			});
			this.MenuItems = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CMenuItem) }).None(new ComponentType[] { typeof(CDisabledMenuItem) }) });
			this.Ingredients = base.GetEntityQuery(new ComponentType[] { typeof(CAvailableIngredient) });
			this.Extras = base.GetEntityQuery(new ComponentType[] { typeof(CPossibleExtra) });
			this.TwitchOrders = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTwitchOrderOption),
				typeof(CItem)
			});
			base.RequireForUpdate(this.Requests);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00029070 File Offset: 0x00027270
		protected override void OnUpdate()
		{
			AssignMenuRequests.<>c__DisplayClass12_0 CS$<>8__locals1 = default(AssignMenuRequests.<>c__DisplayClass12_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, CS$<>8__locals1.ecb);
			CS$<>8__locals1.menu_entities = this.MenuItems.ToEntityArray(Allocator.TempJob);
			try
			{
				CS$<>8__locals1.menu_items = this.MenuItems.ToComponentDataArray<CMenuItem>(Allocator.TempJob);
				try
				{
					CS$<>8__locals1.twitch_order_options = this.TwitchOrders.ToComponentDataArray<CTwitchOrderOption>(Allocator.TempJob);
					try
					{
						CS$<>8__locals1.twitch_order_options_items = this.TwitchOrders.ToComponentDataArray<CItem>(Allocator.TempJob);
						try
						{
							using (NativeArray<COrderEncourager> nativeArray = this.Encouragers.ToComponentDataArray<COrderEncourager>(Allocator.TempJob))
							{
								using (NativeArray<CPosition> nativeArray2 = this.Encouragers.ToComponentDataArray<CPosition>(Allocator.TempJob))
								{
									using (NativeArray<CItemHolder> nativeArray3 = this.Encouragers.ToComponentDataArray<CItemHolder>(Allocator.TempJob))
									{
										this.EncouragerList.Clear();
										for (int i = 0; i < nativeArray2.Length; i++)
										{
											this.EncouragerList.Add(new AssignMenuRequests.Encourager
											{
												Probability = nativeArray[i].Probability,
												Room = base.TileManager.GetRoom(nativeArray2[i]),
												Item = nativeArray3[i].HeldItem
											});
										}
										this.UnlockList = this.Ingredients.ToComponentDataArray<CAvailableIngredient>(Allocator.TempJob);
										this.ExtraList = this.Extras.ToComponentDataArray<CPossibleExtra>(Allocator.TempJob);
										ForEachLambdaJobDescription entities = base.Entities;
										AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0);
										<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
										base.CompleteDependency();
										EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
										InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
										this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
										try
										{
											InternalCompilerInterface.RunJobChunk<AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
										}
										finally
										{
											this.<>OnUpdate_LambdaJob0_profilerMarker.End();
										}
										<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
										this.UnlockList.Dispose();
										this.ExtraList.Dispose();
									}
								}
							}
						}
						finally
						{
							((IDisposable)CS$<>8__locals1.twitch_order_options_items).Dispose();
						}
					}
					finally
					{
						((IDisposable)CS$<>8__locals1.twitch_order_options).Dispose();
					}
				}
				finally
				{
					((IDisposable)CS$<>8__locals1.menu_items).Dispose();
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.menu_entities).Dispose();
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00029448 File Offset: 0x00027648
		private bool AttemptOrderSpecific(EntityContext ctx, CItem data, NativeArray<Entity> menu_entities, NativeArray<CMenuItem> menu_items, MenuPhase phase, Entity group, ref float bonus_time, int member_index)
		{
			if (menu_entities.Length == 0)
			{
				return false;
			}
			if (data.IsPartial)
			{
				return false;
			}
			for (int i = 0; i < menu_entities.Length; i++)
			{
				CMenuItem cmenuItem = menu_items[i];
				if (cmenuItem.Phase == phase)
				{
					if (cmenuItem.Item != data.ID)
					{
						Item item;
						if (base.Data.TryGet<Item>(cmenuItem.Item, out item, false) && data.Satisfies(item))
						{
							this.OrderItem(item, ctx, new ItemList(item.ID), group, ref bonus_time, member_index, phase, cmenuItem.SourceDish);
							return true;
						}
					}
					else
					{
						Item item2;
						if (!base.Data.TryGet<Item>(data.ID, out item2, true))
						{
							return false;
						}
						ItemList itemList = default(ItemList);
						foreach (int num in data.Items)
						{
							Item item3;
							if (!base.Data.TryGet<Item>(num, out item3, false) || !item3.IsMergeableSide)
							{
								itemList.Add(num);
							}
						}
						this.OrderItem(item2, ctx, itemList, group, ref bonus_time, member_index, phase, cmenuItem.SourceDish);
						Item item4;
						if (item2.AlwaysOrderAdditionalItem != 0 && base.Data.TryGet<Item>(item2.AlwaysOrderAdditionalItem, out item4, true))
						{
							this.TempIngredients.Clear();
							for (int j = 0; j < this.UnlockList.Length; j++)
							{
								CAvailableIngredient cavailableIngredient = this.UnlockList[j];
								if (cavailableIngredient.MenuItem == item2.AlwaysOrderAdditionalItem)
								{
									this.TempIngredients.Add(cavailableIngredient.Ingredient);
								}
							}
							this.OrderItem(item4, ctx, (item4 is ItemGroup) ? base.Data.ItemSetView.GetRandomConfiguration(item2.AlwaysOrderAdditionalItem, this.TempIngredients, false) : new ItemList(item2.AlwaysOrderAdditionalItem), group, ref bonus_time, member_index, phase, cmenuItem.SourceDish);
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00029658 File Offset: 0x00027858
		public void OrderItem(Item item_data, EntityContext ctx, ItemList item_components, Entity group, ref float bonus_time, int member_index, MenuPhase phase, int source_menu_item)
		{
			int num = 1 + item_data.RepeatOrderMin;
			if (item_data.RepeatOrderMax > item_data.RepeatOrderMin)
			{
				num += global::UnityEngine.Random.Range(0, 1 + item_data.RepeatOrderMax - item_data.RepeatOrderMin);
			}
			for (int i = 0; i < num; i++)
			{
				int id = item_data.ID;
				Entity entity = default(Entity);
				if (item_data is ItemGroup)
				{
					entity = ctx.CreateItemGroup(item_data.ID, item_components, false, false);
				}
				else
				{
					entity = ctx.CreateItem(id);
				}
				ctx.Set<CRequestItemOf>(entity, new CRequestItemOf
				{
					Group = group
				});
				this.ExtraTemp.Clear();
				if (!item_data.MayRequestExtraItems.IsNullOrEmpty<Item>())
				{
					foreach (Item item in item_data.MayRequestExtraItems)
					{
						this.ExtraTemp.Add(item.ID);
					}
				}
				for (int j = 0; j < this.ExtraList.Length; j++)
				{
					CPossibleExtra cpossibleExtra = this.ExtraList[j];
					if (cpossibleExtra.MenuItem == id)
					{
						this.ExtraTemp.Add(cpossibleExtra.Ingredient);
					}
				}
				float num2 = 1f - Mathf.Pow(0.5f, (float)this.ExtraTemp.Count);
				bool flag = global::UnityEngine.Random.value < num2;
				bonus_time += item_data.ExtraTimeGranted;
				ctx.AppendToBuffer<CWaitingForItem>(group, new CWaitingForItem
				{
					ItemID = id,
					Item = entity,
					Reward = item_data.Reward,
					MemberIndex = member_index,
					IsSide = (phase == MenuPhase.Side),
					DirtItem = ((item_data.DirtiesTo != null) ? item_data.DirtiesTo.ID : 0),
					Extra = ((flag && !this.ExtraTemp.IsNullOrEmpty<int>()) ? this.ExtraTemp.Random<int>() : 0),
					SourceMenuItem = source_menu_item,
					Satisfied = item_data.AutoSatisfied
				});
			}
			ctx.Add<CWaitingForItem.Marker>(group);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00029888 File Offset: 0x00027A88
		public void AddItemToGroupMember(EntityContext ctx, Entity group, int member_index, NativeArray<Entity> menu_entities, NativeArray<CMenuItem> menu_items, MenuPhase phase, ref float bonus_time)
		{
			if (menu_entities.Length == 0)
			{
				return;
			}
			int num = this.PickRandomMenuItem(menu_items, phase);
			if (num < 0)
			{
				return;
			}
			NativeArray<CAvailableIngredient> unlockList = this.UnlockList;
			this.TempIngredients.Clear();
			for (int i = 0; i < unlockList.Length; i++)
			{
				CAvailableIngredient cavailableIngredient = unlockList[i];
				if (cavailableIngredient.MenuItem == menu_items[num].Item)
				{
					this.TempIngredients.Add(cavailableIngredient.Ingredient);
				}
			}
			int item = menu_items[num].Item;
			Item item2;
			if (!base.Data.TryGet<Item>(item, out item2, true))
			{
				return;
			}
			ItemList itemList = ((item2 is ItemGroup) ? base.Data.ItemSetView.GetRandomConfiguration(item, this.TempIngredients, false) : new ItemList(item));
			this.OrderItem(item2, ctx, itemList, group, ref bonus_time, member_index, phase, menu_items[num].SourceDish);
			if (item2.AlwaysOrderAdditionalItem != 0)
			{
				Item item3;
				if (!base.Data.TryGet<Item>(item2.AlwaysOrderAdditionalItem, out item3, true))
				{
					return;
				}
				this.TempIngredients.Clear();
				for (int j = 0; j < unlockList.Length; j++)
				{
					CAvailableIngredient cavailableIngredient2 = unlockList[j];
					if (cavailableIngredient2.MenuItem == item2.AlwaysOrderAdditionalItem)
					{
						this.TempIngredients.Add(cavailableIngredient2.Ingredient);
					}
				}
				this.OrderItem(item3, ctx, (item3 is ItemGroup) ? base.Data.ItemSetView.GetRandomConfiguration(item2.AlwaysOrderAdditionalItem, this.TempIngredients, false) : new ItemList(item2.AlwaysOrderAdditionalItem), group, ref bonus_time, member_index, phase, menu_items[num].SourceDish);
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00029A34 File Offset: 0x00027C34
		public int PickRandomMenuItem(NativeArray<CMenuItem> items, MenuPhase phase)
		{
			float num = 0f;
			foreach (CMenuItem cmenuItem in items)
			{
				if (cmenuItem.Phase == phase)
				{
					num += cmenuItem.Weight;
				}
			}
			float num2 = global::UnityEngine.Random.Range(0f, num);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i].Phase == phase)
				{
					num2 -= items[i].Weight;
					if (num2 <= 0f)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00029B0D File Offset: 0x00027D0D
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AssignMenuRequests.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00029B44 File Offset: 0x00027D44
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CRequestWaitingForItem>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040009A9 RID: 2473
		private EntityQuery MenuItems;

		// Token: 0x040009AA RID: 2474
		private EntityQuery Requests;

		// Token: 0x040009AB RID: 2475
		private EntityQuery Encouragers;

		// Token: 0x040009AC RID: 2476
		private EntityQuery TwitchOrders;

		// Token: 0x040009AD RID: 2477
		private EntityQuery Ingredients;

		// Token: 0x040009AE RID: 2478
		private EntityQuery Extras;

		// Token: 0x040009AF RID: 2479
		private NativeArray<CAvailableIngredient> UnlockList;

		// Token: 0x040009B0 RID: 2480
		private NativeArray<CPossibleExtra> ExtraList;

		// Token: 0x040009B1 RID: 2481
		private HashSet<int> TempIngredients = new HashSet<int>();

		// Token: 0x040009B2 RID: 2482
		private List<AssignMenuRequests.Encourager> EncouragerList = new List<AssignMenuRequests.Encourager>();

		// Token: 0x040009B3 RID: 2483
		private List<int> ExtraTemp = new List<int>();

		// Token: 0x040009B4 RID: 2484
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009B5 RID: 2485
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003B2 RID: 946
		private struct Encourager
		{
			// Token: 0x040009B6 RID: 2486
			public float Probability;

			// Token: 0x040009B7 RID: 2487
			public int Room;

			// Token: 0x040009B8 RID: 2488
			public Entity Item;
		}

		// Token: 0x020003B4 RID: 948
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000A37 RID: 2615 RVA: 0x00029BFC File Offset: 0x00027DFC
			internal void OriginalLambdaBody(Entity e, ref CPatience patience, in CPosition position, in CCustomerSettings settings, in DynamicBuffer<CRequestWaitingForItem> requests, in DynamicBuffer<CGroupMember> members)
			{
				float num = 0f;
				this.ecb.AddBuffer<CWaitingForItem>(e);
				this.ecb.AddComponent<CWaitingForItem.Marker>(e);
				int room = this.<>4__this.TileManager.GetRoom(position);
				global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
				DynamicBuffer<CRequestWaitingForItem> dynamicBuffer = requests;
				foreach (CRequestWaitingForItem crequestWaitingForItem in dynamicBuffer)
				{
					if (settings.Ordering.GroupOrdersSame)
					{
						global::UnityEngine.Random.state = state;
					}
					bool flag = false;
					DynamicBuffer<CGroupMember> dynamicBuffer2 = members;
					CGroupMember cgroupMember = dynamicBuffer2[crequestWaitingForItem.MemberIndex];
					CManualOrder cmanualOrder;
					if (this.<>4__this.Require<CManualOrder>(cgroupMember, out cmanualOrder))
					{
						for (int i = 0; i < this.twitch_order_options.Length; i++)
						{
							if (this.twitch_order_options[i].Index == cmanualOrder.Index && this.<>4__this.AttemptOrderSpecific(this.ctx, this.twitch_order_options_items[i], this.menu_entities, this.menu_items, crequestWaitingForItem.Phase, e, ref num, crequestWaitingForItem.MemberIndex))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						for (int j = 0; j < this.<>4__this.EncouragerList.Count; j++)
						{
							AssignMenuRequests.Encourager encourager = this.<>4__this.EncouragerList[j];
							if (global::UnityEngine.Random.value <= encourager.Probability && room == encourager.Room)
							{
								Entity item = encourager.Item;
								CItem citem;
								if (this.ctx.Require<CItem>(item, out citem) && this.<>4__this.AttemptOrderSpecific(this.ctx, citem, this.menu_entities, this.menu_items, crequestWaitingForItem.Phase, e, ref num, crequestWaitingForItem.MemberIndex))
								{
									flag = true;
									break;
								}
							}
						}
						if (!flag)
						{
							this.<>4__this.AddItemToGroupMember(this.ctx, e, crequestWaitingForItem.MemberIndex, this.menu_entities, this.menu_items, crequestWaitingForItem.Phase, ref num);
						}
					}
				}
				settings.AddPatience(ref patience, num, true);
				this.ecb.RemoveComponent<CRequestWaitingForItem>(e);
			}

			// Token: 0x06000A38 RID: 2616 RVA: 0x00029E50 File Offset: 0x00028050
			public void ReadFromDisplayClass(ref AssignMenuRequests.<>c__DisplayClass12_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.<>4__this = displayClass.<>4__this;
				this.twitch_order_options = displayClass.twitch_order_options;
				this.ctx = displayClass.ctx;
				this.twitch_order_options_items = displayClass.twitch_order_options_items;
				this.menu_entities = displayClass.menu_entities;
				this.menu_items = displayClass.menu_items;
			}

			// Token: 0x06000A39 RID: 2617 RVA: 0x00029EB4 File Offset: 0x000280B4
			public void WriteToDisplayClass(ref AssignMenuRequests.<>c__DisplayClass12_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.<>4__this = this.<>4__this;
				displayClass.twitch_order_options = this.twitch_order_options;
				displayClass.ctx = this.ctx;
				displayClass.twitch_order_options_items = this.twitch_order_options_items;
				displayClass.menu_entities = this.menu_entities;
				displayClass.menu_items = this.menu_items;
			}

			// Token: 0x06000A3A RID: 2618 RVA: 0x00029F18 File Offset: 0x00028118
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000A3B RID: 2619 RVA: 0x00029F5C File Offset: 0x0002815C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPatience ptr = ref runtimes.runtime_patience.For(i);
					ref CPosition ptr2 = ref runtimes.runtime_position.For(i);
					ref CCustomerSettings ptr3 = ref runtimes.runtime_settings.For(i);
					DynamicBuffer<CRequestWaitingForItem> dynamicBuffer = runtimes.runtime_requests.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer2 = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in ptr3, in dynamicBuffer, in dynamicBuffer2);
				}
			}

			// Token: 0x06000A3C RID: 2620 RVA: 0x0002A00C File Offset: 0x0002820C
			public void ScheduleTimeInitialize(AssignMenuRequests componentSystem, ref AssignMenuRequests.<>c__DisplayClass12_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000A3D RID: 2621 RVA: 0x0002A024 File Offset: 0x00028224
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040009C0 RID: 2496
			public EntityCommandBuffer ecb;

			// Token: 0x040009C1 RID: 2497
			public AssignMenuRequests <>4__this;

			// Token: 0x040009C2 RID: 2498
			public NativeArray<CTwitchOrderOption> twitch_order_options;

			// Token: 0x040009C3 RID: 2499
			public EntityContext ctx;

			// Token: 0x040009C4 RID: 2500
			public NativeArray<CItem> twitch_order_options_items;

			// Token: 0x040009C5 RID: 2501
			public NativeArray<Entity> menu_entities;

			// Token: 0x040009C6 RID: 2502
			public NativeArray<CMenuItem> menu_items;

			// Token: 0x040009C7 RID: 2503
			private AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009C8 RID: 2504
			[NativeDisableUnsafePtrRestriction]
			private unsafe AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009C9 RID: 2505
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003B5 RID: 949
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000A3E RID: 2622 RVA: 0x0002A048 File Offset: 0x00028248
				public void ScheduleTimeInitialize(AssignMenuRequests componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_requests.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000A3F RID: 2623 RVA: 0x0002A0A4 File Offset: 0x000282A4
				public AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AssignMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_requests = this.forParameter_requests.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040009CA RID: 2506
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009CB RID: 2507
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x040009CC RID: 2508
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x040009CD RID: 2509
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x040009CE RID: 2510
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CRequestWaitingForItem> forParameter_requests;

				// Token: 0x040009CF RID: 2511
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x020003B6 RID: 950
				public struct Runtimes
				{
					// Token: 0x040009D0 RID: 2512
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040009D1 RID: 2513
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x040009D2 RID: 2514
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;

					// Token: 0x040009D3 RID: 2515
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x040009D4 RID: 2516
					public LambdaParameterValueProvider_DynamicBuffer<CRequestWaitingForItem>.Runtime runtime_requests;

					// Token: 0x040009D5 RID: 2517
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;
				}
			}
		}
	}
}
