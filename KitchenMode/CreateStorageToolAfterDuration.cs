using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000118 RID: 280
	public class CreateStorageToolAfterDuration : GameSystemBase
	{
		// Token: 0x0600025A RID: 602 RVA: 0x0000CF70 File Offset: 0x0000B170
		protected override void OnUpdate()
		{
			CreateStorageToolAfterDuration.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CreateStorageToolAfterDuration.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
			ForEachLambdaJobDescription entities = base.Entities;
			CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000D024 File Offset: 0x0000B224
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateStorageToolAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000D048 File Offset: 0x0000B248
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemHolder>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CCreateStorageToolAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000261 RID: 609
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000262 RID: 610
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200011A RID: 282
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000260 RID: 608 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
			internal void OriginalLambdaBody(Entity e, ref CItemHolder holder, in CTakesDuration duration, in CCreateStorageToolAfterDuration create_tool)
			{
				if (!duration.Active)
				{
					return;
				}
				if (duration.Remaining <= 0f)
				{
					CItemStorage citemStorage;
					if (this.<>4__this.Require<CItemStorage>(holder, out citemStorage))
					{
						if (citemStorage.Capacity != 1)
						{
							return;
						}
						DynamicBuffer<CItemStored> dynamicBuffer;
						if (!this.<>4__this.RequireBuffer<CItemStored>(holder, out dynamicBuffer))
						{
							return;
						}
						if (dynamicBuffer.Length < 1)
						{
							return;
						}
						CItemStored citemStored = dynamicBuffer[0];
						if (!this.<>4__this.Has<CItem>(citemStored))
						{
							return;
						}
						this.ctx.Remove<CStoredBy>(citemStored);
						Entity entity = citemStored;
						CHeldBy cheldBy = new CHeldBy
						{
							Holder = e
						};
						this.ctx.Set<CHeldBy>(entity, cheldBy);
						this.ctx.Destroy(holder);
						holder.HeldItem = citemStored;
						return;
					}
					else
					{
						if (!this.<>4__this.Has<CItem>(holder.HeldItem))
						{
							return;
						}
						Entity entity2 = this.ctx.CreateItem(create_tool.ToolID);
						CToolStorage ctoolStorage;
						if (this.<>4__this.Require<CToolStorage>(entity2, out ctoolStorage))
						{
							this.ctx.Set<CItemStorage>(entity2, new CItemStorage
							{
								Capacity = ctoolStorage.Capacity
							});
							this.ctx.AddBuffer<CItemStored>(entity2).Add(holder.HeldItem);
							this.ctx.Set<CStoredBy>(holder.HeldItem, new CStoredBy
							{
								Storage = entity2
							});
							Entity heldItem = holder.HeldItem;
							CHeldBy cheldBy = new CHeldBy
							{
								Holder = default(Entity)
							};
							this.ctx.Set<CHeldBy>(heldItem, cheldBy);
							Entity entity3 = entity2;
							cheldBy = new CHeldBy
							{
								Holder = e
							};
							this.ctx.Set<CHeldBy>(entity3, cheldBy);
							holder.HeldItem = entity2;
						}
					}
				}
			}

			// Token: 0x06000261 RID: 609 RVA: 0x0000D2BA File Offset: 0x0000B4BA
			public void ReadFromDisplayClass(ref CreateStorageToolAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000262 RID: 610 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
			public void WriteToDisplayClass(ref CreateStorageToolAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000264 RID: 612 RVA: 0x0000D304 File Offset: 0x0000B504
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemHolder citemHolder2;
				CItemHolder citemHolder = ptr.runtime_holder.For(entity, out citemHolder2);
				CTakesDuration ctakesDuration2;
				CTakesDuration ctakesDuration = ptr.runtime_duration.For(entity, out ctakesDuration2);
				CCreateStorageToolAfterDuration ccreateStorageToolAfterDuration2;
				CCreateStorageToolAfterDuration ccreateStorageToolAfterDuration = ptr.runtime_create_tool.For(entity, out ccreateStorageToolAfterDuration2);
				UnsafeUtility.AsRef<CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemHolder, in ctakesDuration, in ccreateStorageToolAfterDuration);
				ptr.runtime_holder.WriteBack(entity, ref citemHolder, ref citemHolder2);
			}

			// Token: 0x06000265 RID: 613 RVA: 0x0000D3AC File Offset: 0x0000B5AC
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000266 RID: 614 RVA: 0x0000D3F5 File Offset: 0x0000B5F5
			public void ScheduleTimeInitialize(CreateStorageToolAfterDuration componentSystem, ref CreateStorageToolAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x04000265 RID: 613
			public CreateStorageToolAfterDuration <>4__this;

			// Token: 0x04000266 RID: 614
			public EntityContext ctx;

			// Token: 0x04000267 RID: 615
			private CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000268 RID: 616
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000269 RID: 617
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200011B RID: 283
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000267 RID: 615 RVA: 0x0000D3FE File Offset: 0x0000B5FE
				public void ScheduleTimeInitialize(CreateStorageToolAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_create_tool.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000268 RID: 616 RVA: 0x0000D434 File Offset: 0x0000B634
				public CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(CreateStorageToolAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_holder = this.forParameter_holder.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_duration = this.forParameter_duration.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_create_tool = this.forParameter_create_tool.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400026A RID: 618
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400026B RID: 619
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x0400026C RID: 620
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400026D RID: 621
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreateStorageToolAfterDuration> forParameter_create_tool;

				// Token: 0x0200011C RID: 284
				public struct Runtimes
				{
					// Token: 0x0400026E RID: 622
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400026F RID: 623
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000270 RID: 624
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.StructuralChangeRuntime runtime_holder;

					// Token: 0x04000271 RID: 625
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.StructuralChangeRuntime runtime_duration;

					// Token: 0x04000272 RID: 626
					public LambdaParameterValueProvider_IComponentData<CCreateStorageToolAfterDuration>.StructuralChangeRuntime runtime_create_tool;
				}
			}
		}
	}
}
