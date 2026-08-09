using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200006E RID: 110
	public class RebuildKitchen : FranchiseSystem
	{
		// Token: 0x0600014E RID: 334 RVA: 0x000083E0 File Offset: 0x000065E0
		protected override void Initialise()
		{
			base.Initialise();
			this.RebuildRequests = base.GetEntityQuery(new ComponentType[] { typeof(RebuildKitchen.CRebuildKitchen) });
			this.OldMenuItems = base.GetEntityQuery(new ComponentType[] { typeof(RebuildKitchen.CFranchiseKitchenMenuItem) });
			this.Slots = base.GetEntityQuery(new ComponentType[]
			{
				typeof(RebuildKitchen.CFranchiseKitchenSlot),
				typeof(CPosition)
			});
			this.OldAppliances = base.GetEntityQuery(new ComponentType[] { typeof(RebuildKitchen.CFranchiseKitchenAppliance) });
			this.KitchenItems = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CItem) }).None(new ComponentType[]
			{
				typeof(CFranchiseNonKitchenItem),
				typeof(CPersistentItem),
				typeof(CDishChoice),
				typeof(CContractChoice),
				typeof(CItemLayoutMap),
				typeof(RebuildKitchen.CNonKitchen)
			}) });
			this.Customers = base.GetEntityQuery(new ComponentType[] { typeof(CCustomerGroup) });
			this.Mess = base.GetEntityQuery(new ComponentType[] { typeof(CMess) });
			base.RequireForUpdate(this.RebuildRequests);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000085D4 File Offset: 0x000067D4
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<RebuildKitchen.SCurrentKitchen>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(RebuildKitchen.SCurrentKitchen) });
			}
			int current_dish = this._SingletonEntityQuery_SCurrentKitchen_1.GetSingleton<RebuildKitchen.SCurrentKitchen>().Dish;
			RebuildKitchen.CRebuildKitchen crebuildKitchen = this.RebuildRequests.FirstMatching((RebuildKitchen.CRebuildKitchen m) => m.Dish != current_dish);
			base.EntityManager.DestroyEntity(this.RebuildRequests);
			base.EntityManager.DestroyEntity(this.Mess);
			if (crebuildKitchen.Dish == 0)
			{
				return;
			}
			Dish dish;
			if (!base.Data.TryGet<Dish>(crebuildKitchen.Dish, out dish, true))
			{
				return;
			}
			base.EntityManager.DestroyEntity(this.OldMenuItems);
			base.EntityManager.DestroyEntity(this.KitchenItems);
			ForEachLambdaJobDescription entities = base.Entities;
			RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			base.EntityManager.AddComponent<CGroupStartLeaving>(this.Customers);
			this.RecreateAppliances(dish);
			this.RecreateMenu(dish);
			this._SingletonEntityQuery_SCurrentKitchen_2.SetSingleton<RebuildKitchen.SCurrentKitchen>(new RebuildKitchen.SCurrentKitchen
			{
				Dish = crebuildKitchen.Dish
			});
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000881C File Offset: 0x00006A1C
		protected void RecreateAppliances(Dish dish)
		{
			base.EntityManager.DestroyEntity(this.OldAppliances);
			int num = 0;
			using (NativeArray<Entity> nativeArray = this.Slots.ToEntityArray(Allocator.Temp))
			{
				HashSet<Process> hashSet = new HashSet<Process>(dish.RequiredProcesses);
				foreach (Appliance.ApplianceProcesses applianceProcesses in GameData.Main.Get<Appliance>(AssetReference.Counter).Processes)
				{
					hashSet.Remove(applianceProcesses.Process);
				}
				foreach (GameDataObject gameDataObject in new HashSet<GameDataObject>(hashSet.Select((Process e) => e.BasicEnablingAppliance)))
				{
					if (!(gameDataObject == null))
					{
						if (num >= nativeArray.Length)
						{
							Debug.LogError(string.Format("Not enough slots to create appliances (used {0} of {1}, building {2})", num, nativeArray.Length, dish.name));
							return;
						}
						Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(RebuildKitchen.CFranchiseKitchenAppliance) });
						base.EntityManager.AddComponentData<CPosition>(entity, base.GetComponent<CPosition>(nativeArray[num++]));
						base.EntityManager.AddComponentData<CCreateAppliance>(entity, new CCreateAppliance
						{
							ID = gameDataObject.ID
						});
					}
				}
				foreach (Item item in new HashSet<Item>(dish.MinimumIngredients))
				{
					if (num >= nativeArray.Length)
					{
						Debug.LogError(string.Format("Not enough slots to create ingredients (used {0} of {1}, building {2})", num, nativeArray.Length, dish.name));
						break;
					}
					if (item.ID != AssetReference.WaterItem)
					{
						Appliance dedicatedProvider = item.DedicatedProvider;
						Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[] { typeof(RebuildKitchen.CFranchiseKitchenAppliance) });
						int num2 = ((dedicatedProvider == null || dedicatedProvider.ID == 0) ? base.Data.ReferableObjects.DefaultProvider.ID : dedicatedProvider.ID);
						base.EntityManager.AddComponentData<CCreateAppliance>(entity2, new CCreateAppliance
						{
							ID = num2
						});
						bool flag = false;
						if (dedicatedProvider != null && dedicatedProvider.Properties != null)
						{
							using (List<IApplianceProperty>.Enumerator enumerator4 = dedicatedProvider.Properties.GetEnumerator())
							{
								while (enumerator4.MoveNext())
								{
									if (enumerator4.Current is CItemProvider)
									{
										flag = true;
										break;
									}
								}
							}
						}
						base.EntityManager.AddComponentData<CPosition>(entity2, base.GetComponent<CPosition>(nativeArray[num++]));
						if (!flag)
						{
							base.EntityManager.AddComponentData<CItemProvider>(entity2, CItemProvider.InfiniteItemProvider(item.ID));
						}
					}
				}
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00008BEC File Offset: 0x00006DEC
		protected void RecreateMenu(Dish dish)
		{
			foreach (Dish.MenuItem menuItem in dish.UnlocksMenuItems)
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CMenuItem),
					typeof(RebuildKitchen.CFranchiseKitchenMenuItem),
					typeof(CAvailableIngredient)
				});
				base.EntityManager.AddComponentData<CMenuItem>(entity, new CMenuItem
				{
					Item = menuItem.Item.ID,
					Weight = 1f,
					Phase = menuItem.Phase
				});
				switch (menuItem.Phase)
				{
				case MenuPhase.Starter:
					base.EntityManager.AddComponent<CMenuItemStarter>(entity);
					break;
				case MenuPhase.Main:
					base.EntityManager.AddComponent<CMenuItemMain>(entity);
					break;
				case MenuPhase.Dessert:
					base.EntityManager.AddComponent<CMenuItemDessert>(entity);
					break;
				case MenuPhase.Side:
					base.EntityManager.AddComponent<CMenuItemSide>(entity);
					break;
				}
				ItemGroup itemGroup = menuItem.Item as ItemGroup;
				if (itemGroup != null)
				{
					foreach (ItemGroup.ItemSet itemSet in itemGroup.DerivedSets)
					{
						foreach (Item item in itemSet.Items)
						{
							if (itemSet.RequiresUnlock)
							{
								bool flag = false;
								foreach (Dish.IngredientUnlock ingredientUnlock in dish.UnlocksIngredients)
								{
									if (ingredientUnlock.MenuItem == itemGroup && ingredientUnlock.Ingredient == item)
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									continue;
								}
							}
							base.UnlockIngredient(menuItem.Item.ID, item.ID);
						}
					}
				}
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00008E9C File Offset: 0x0000709C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RebuildKitchen.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SCurrentKitchen_1 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<RebuildKitchen.SCurrentKitchen>() });
			this._SingletonEntityQuery_SCurrentKitchen_2 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<RebuildKitchen.SCurrentKitchen>() });
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00008F38 File Offset: 0x00007138
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CDirtItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00008F9B File Offset: 0x0000719B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000147$BurstDirectCall()
		{
			RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.Initialize();
		}

		// Token: 0x04000119 RID: 281
		private EntityQuery RebuildRequests;

		// Token: 0x0400011A RID: 282
		private EntityQuery OldMenuItems;

		// Token: 0x0400011B RID: 283
		private EntityQuery Slots;

		// Token: 0x0400011C RID: 284
		private EntityQuery OldAppliances;

		// Token: 0x0400011D RID: 285
		private EntityQuery KitchenItems;

		// Token: 0x0400011E RID: 286
		private EntityQuery Customers;

		// Token: 0x0400011F RID: 287
		private EntityQuery Mess;

		// Token: 0x04000120 RID: 288
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000121 RID: 289
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000122 RID: 290
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCurrentKitchen_1;

		// Token: 0x04000123 RID: 291
		private EntityQuery _SingletonEntityQuery_SCurrentKitchen_2;

		// Token: 0x0200006F RID: 111
		public struct CNonKitchen : IComponentData
		{
		}

		// Token: 0x02000070 RID: 112
		public struct SCurrentKitchen : IComponentData
		{
			// Token: 0x04000124 RID: 292
			public int Dish;
		}

		// Token: 0x02000071 RID: 113
		public struct CRebuildKitchen : IComponentData
		{
			// Token: 0x04000125 RID: 293
			public int Dish;
		}

		// Token: 0x02000072 RID: 114
		public struct CFranchiseKitchenSlot : IComponentData
		{
		}

		// Token: 0x02000073 RID: 115
		public struct CFranchiseKitchenAppliance : IComponentData
		{
		}

		// Token: 0x02000074 RID: 116
		public struct CFranchiseKitchenMenuItem : IComponentData
		{
		}

		// Token: 0x02000077 RID: 119
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600015C RID: 348 RVA: 0x00008FC9 File Offset: 0x000071C9
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CDirtItem> dirt)
			{
				dirt.Clear();
			}

			// Token: 0x0600015D RID: 349 RVA: 0x00008FD4 File Offset: 0x000071D4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600015E RID: 350 RVA: 0x00009018 File Offset: 0x00007218
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CDirtItem> dynamicBuffer = runtimes.runtime_dirt.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x0600015F RID: 351 RVA: 0x00009084 File Offset: 0x00007284
			public void ScheduleTimeInitialize(RebuildKitchen componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000160 RID: 352 RVA: 0x00009095 File Offset: 0x00007295
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000161 RID: 353 RVA: 0x000090A0 File Offset: 0x000072A0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400012A RID: 298
			private RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400012B RID: 299
			[NativeDisableUnsafePtrRestriction]
			private unsafe RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400012C RID: 300
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400012D RID: 301
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000078 RID: 120
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000162 RID: 354 RVA: 0x000090C1 File Offset: 0x000072C1
				public void ScheduleTimeInitialize(RebuildKitchen componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_dirt.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000163 RID: 355 RVA: 0x000090E0 File Offset: 0x000072E0
				public RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_dirt = this.forParameter_dirt.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400012E RID: 302
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400012F RID: 303
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CDirtItem> forParameter_dirt;

				// Token: 0x02000079 RID: 121
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000130 RID: 304
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000131 RID: 305
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CDirtItem>.Runtime runtime_dirt;
				}
			}

			// Token: 0x0200007A RID: 122
			// (Invoke) Token: 0x06000165 RID: 357
			public unsafe delegate void RunWithoutJobSystem_00000147$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200007B RID: 123
			internal static class RunWithoutJobSystem_00000147$BurstDirectCall
			{
				// Token: 0x06000168 RID: 360 RVA: 0x00009125 File Offset: 0x00007325
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.Pointer == 0)
					{
						RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.DeferredCompilation, methodof(RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.Pointer;
				}

				// Token: 0x06000169 RID: 361 RVA: 0x00009154 File Offset: 0x00007354
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600016A RID: 362 RVA: 0x0000916C File Offset: 0x0000736C
				public unsafe static void Constructor()
				{
					RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600016B RID: 363 RVA: 0x00002B13 File Offset: 0x00000D13
				public static void Initialize()
				{
				}

				// Token: 0x0600016C RID: 364 RVA: 0x0000917D File Offset: 0x0000737D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000147$BurstDirectCall()
				{
					RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.Constructor();
				}

				// Token: 0x0600016D RID: 365 RVA: 0x00009184 File Offset: 0x00007384
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000147$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RebuildKitchen.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000132 RID: 306
				private static IntPtr Pointer;

				// Token: 0x04000133 RID: 307
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
