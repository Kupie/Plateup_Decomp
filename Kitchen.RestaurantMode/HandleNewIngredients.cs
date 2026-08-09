using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000194 RID: 404
	[UpdateAfter(typeof(HandleNewDish))]
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class HandleNewIngredients : RestaurantSystem
	{
		// Token: 0x06000533 RID: 1331 RVA: 0x0001912C File Offset: 0x0001732C
		protected override void Initialise()
		{
			base.Initialise();
			this.Query = base.GetEntityQuery(new ComponentType[] { typeof(CNeedsNewIngredient) });
			this.Slots = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CApplianceIngredientSlot) }).None(new ComponentType[] { typeof(CForSale) }) });
			base.RequireForUpdate(this.Query);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000191D4 File Offset: 0x000173D4
		protected override void OnUpdate()
		{
			HandleNewIngredients.<>c__DisplayClass4_0 CS$<>8__locals1 = default(HandleNewIngredients.<>c__DisplayClass4_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, CS$<>8__locals1.ecb);
			CS$<>8__locals1.slots = this.Slots.ToEntityArray(Allocator.TempJob);
			CS$<>8__locals1.floor_tiles = base.GetPostTiles(false);
			CS$<>8__locals1.placed_tile = 0;
			CS$<>8__locals1.has_weak_starters = base.HasStatus(RestaurantStatus.HeatWeakStartingAppliances);
			CS$<>8__locals1.used_slots = 0;
			this.UsedTiles.Clear();
			this.UsedTiles.Add(base.GetFrontDoor(false));
			this.UsedTiles.Add(base.GetNameplateTile());
			this.UsedTiles.Add(base.GetRerollTile());
			this.UsedTiles.Add(base.GetPracticeTile());
			ForEachLambdaJobDescription entities = base.Entities;
			HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			base.EntityManager.DestroyEntity(this.Query);
			base.EntityManager.DestroyEntity(this.Slots);
			CS$<>8__locals1.slots.Dispose();
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00019407 File Offset: 0x00017607
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HandleNewIngredients.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001943C File Offset: 0x0001763C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CNeedsNewIngredient>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040003E0 RID: 992
		private EntityQuery Query;

		// Token: 0x040003E1 RID: 993
		private EntityQuery Slots;

		// Token: 0x040003E2 RID: 994
		private HashSet<Vector3> UsedTiles = new HashSet<Vector3>();

		// Token: 0x040003E3 RID: 995
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003E4 RID: 996
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000196 RID: 406
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600053A RID: 1338 RVA: 0x000194B4 File Offset: 0x000176B4
			internal void OriginalLambdaBody(Entity e, in CNeedsNewIngredient ingredient)
			{
				int num;
				if (this.used_slots >= this.slots.Length)
				{
					Vector3 vector = Vector3.zero;
					bool flag = false;
					while (!flag && this.placed_tile < this.floor_tiles.Count)
					{
						List<Vector3> list = this.floor_tiles;
						num = this.placed_tile;
						this.placed_tile = num + 1;
						vector = list[num];
						if (!this.<>4__this.UsedTiles.Contains(vector) && this.<>4__this.TileManager.GetOccupant(vector, OccupancyLayer.Default) == default(Entity) && !this.<>4__this.TileManager.GetTile(vector).HasFeature)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						vector = this.<>4__this.GetFallbackTile();
					}
					this.<>4__this.UsedTiles.Add(vector);
					PostHelpers.CreateIngredientParcel(this.ctx, vector, ingredient.Item);
					return;
				}
				Item item;
				if (!this.<>4__this.Data.TryGet<Item>(ingredient.Item, out item, true))
				{
					return;
				}
				Appliance dedicatedProvider = item.DedicatedProvider;
				int num2 = ((dedicatedProvider == null) ? this.<>4__this.Data.ReferableObjects.DefaultProvider.ID : dedicatedProvider.ID);
				if (this.has_weak_starters && dedicatedProvider != null && dedicatedProvider.WeakVariant != null)
				{
					num2 = dedicatedProvider.WeakVariant.ID;
				}
				Entity entity = this.slots[this.used_slots];
				CPosition cposition = this._ComponentDataFromEntity_CPosition_0[entity];
				Entity entity2 = this.ecb.CreateEntity();
				this.ecb.AddComponent<CCreateAppliance>(entity2, new CCreateAppliance
				{
					ID = num2
				});
				bool flag2 = false;
				if (dedicatedProvider != null && dedicatedProvider.Properties != null)
				{
					using (List<IApplianceProperty>.Enumerator enumerator = dedicatedProvider.Properties.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current is CItemProvider)
							{
								flag2 = true;
								break;
							}
						}
					}
				}
				if (!flag2)
				{
					this.ecb.AddComponent<CItemProvider>(entity2, CItemProvider.InfiniteItemProvider(ingredient.Item));
				}
				this.ecb.AddComponent<CPosition>(entity2, cposition);
				num = this.used_slots;
				this.used_slots = num + 1;
			}

			// Token: 0x0600053B RID: 1339 RVA: 0x0001971C File Offset: 0x0001791C
			public void ReadFromDisplayClass(ref HandleNewIngredients.<>c__DisplayClass4_0 displayClass)
			{
				this.used_slots = displayClass.used_slots;
				this.slots = displayClass.slots;
				this.<>4__this = displayClass.<>4__this;
				this.has_weak_starters = displayClass.has_weak_starters;
				this.ecb = displayClass.ecb;
				this.floor_tiles = displayClass.floor_tiles;
				this.placed_tile = displayClass.placed_tile;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x0600053C RID: 1340 RVA: 0x0001978C File Offset: 0x0001798C
			public void WriteToDisplayClass(ref HandleNewIngredients.<>c__DisplayClass4_0 displayClass)
			{
				displayClass.used_slots = this.used_slots;
				displayClass.slots = this.slots;
				displayClass.<>4__this = this.<>4__this;
				displayClass.has_weak_starters = this.has_weak_starters;
				displayClass.ecb = this.ecb;
				displayClass.floor_tiles = this.floor_tiles;
				displayClass.placed_tile = this.placed_tile;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x0600053D RID: 1341 RVA: 0x000197FC File Offset: 0x000179FC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600053E RID: 1342 RVA: 0x00019840 File Offset: 0x00017A40
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_ingredient.For(i));
				}
			}

			// Token: 0x0600053F RID: 1343 RVA: 0x000198A4 File Offset: 0x00017AA4
			public void ScheduleTimeInitialize(HandleNewIngredients componentSystem, ref HandleNewIngredients.<>c__DisplayClass4_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x06000540 RID: 1344 RVA: 0x000198CC File Offset: 0x00017ACC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003ED RID: 1005
			public int used_slots;

			// Token: 0x040003EE RID: 1006
			public NativeArray<Entity> slots;

			// Token: 0x040003EF RID: 1007
			public HandleNewIngredients <>4__this;

			// Token: 0x040003F0 RID: 1008
			public bool has_weak_starters;

			// Token: 0x040003F1 RID: 1009
			public EntityCommandBuffer ecb;

			// Token: 0x040003F2 RID: 1010
			public List<Vector3> floor_tiles;

			// Token: 0x040003F3 RID: 1011
			public int placed_tile;

			// Token: 0x040003F4 RID: 1012
			public EntityContext ctx;

			// Token: 0x040003F5 RID: 1013
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x040003F6 RID: 1014
			private HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003F7 RID: 1015
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003F8 RID: 1016
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000197 RID: 407
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000541 RID: 1345 RVA: 0x000198ED File Offset: 0x00017AED
				public void ScheduleTimeInitialize(HandleNewIngredients componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_ingredient.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000542 RID: 1346 RVA: 0x0001990C File Offset: 0x00017B0C
				public HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleNewIngredients.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_ingredient = this.forParameter_ingredient.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003F9 RID: 1017
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003FA RID: 1018
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CNeedsNewIngredient> forParameter_ingredient;

				// Token: 0x02000198 RID: 408
				public struct Runtimes
				{
					// Token: 0x040003FB RID: 1019
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040003FC RID: 1020
					public LambdaParameterValueProvider_IComponentData<CNeedsNewIngredient>.Runtime runtime_ingredient;
				}
			}
		}
	}
}
