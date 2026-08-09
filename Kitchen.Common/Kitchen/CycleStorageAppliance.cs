using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200005C RID: 92
	public class CycleStorageAppliance : GenericSystemBase
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00003C04 File Offset: 0x00001E04
		protected override void OnUpdate()
		{
			CycleStorageAppliance.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CycleStorageAppliance.<>c__DisplayClass0_0);
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003CC8 File Offset: 0x00001EC8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CycleStorageAppliance.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003D00 File Offset: 0x00001F00
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemStored>(),
				ComponentType.ReadWrite<CItemStorage>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CCycleItemStorage>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000082 RID: 130
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000083 RID: 131
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200005E RID: 94
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000087 RID: 135 RVA: 0x00003DA8 File Offset: 0x00001FA8
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CItemStored> stored_items, ref CItemStorage storage, in CItemHolder held_item, in CCycleItemStorage cycle)
			{
				if (storage.IsStack)
				{
					if (cycle.Reverse)
					{
						if (stored_items.Length > 0)
						{
							Entity storedItem = stored_items[stored_items.Length - 1].StoredItem;
							if (storedItem != default(Entity))
							{
								this.ctx.UpdateHolder(storedItem, e);
								this.ctx.Remove<CStoredBy>(storedItem);
								stored_items[stored_items.Length - 1] = Entity.Null;
							}
						}
						if (held_item.HeldItem != default(Entity))
						{
							stored_items.Insert(0, held_item.HeldItem);
							this.ctx.Set<CStoredBy>(held_item, new CStoredBy
							{
								Storage = e
							});
							this.ctx.UpdateHolder(held_item.HeldItem, default(Entity));
						}
					}
					else
					{
						if (held_item.HeldItem != default(Entity))
						{
							stored_items.Add(held_item.HeldItem);
							this.ctx.Set<CStoredBy>(held_item, new CStoredBy
							{
								Storage = e
							});
							this.ctx.UpdateHolder(held_item.HeldItem, default(Entity));
						}
						if (stored_items.Length > 0)
						{
							Entity storedItem2 = stored_items[0].StoredItem;
							if (storedItem2 != default(Entity))
							{
								this.ctx.UpdateHolder(storedItem2, e);
								this.ctx.Remove<CStoredBy>(storedItem2);
								stored_items[0] = default(CItemStored);
							}
						}
					}
				}
				else
				{
					for (int i = stored_items.Length; i < storage.Capacity; i++)
					{
						stored_items.Add(default(CItemStored));
					}
					if (held_item.HeldItem != default(Entity))
					{
						stored_items[storage.ActiveIndex] = held_item.HeldItem;
						this.ctx.Set<CStoredBy>(held_item, new CStoredBy
						{
							Storage = e
						});
						this.ctx.UpdateHolder(held_item.HeldItem, default(Entity));
					}
					storage.ActiveIndex = (storage.ActiveIndex + (cycle.Reverse ? (-1) : 1) + storage.Capacity) % storage.Capacity;
					if (storage.ActiveIndex < stored_items.Length && stored_items[storage.ActiveIndex].StoredItem != default(Entity))
					{
						this.ctx.UpdateHolder(stored_items[storage.ActiveIndex], e);
						this.ctx.Remove<CStoredBy>(stored_items[storage.ActiveIndex]);
						stored_items[storage.ActiveIndex] = default(CItemStored);
					}
				}
				this.ctx.Remove<CCycleItemStorage>(e);
			}

			// Token: 0x06000088 RID: 136 RVA: 0x000040B8 File Offset: 0x000022B8
			public void ReadFromDisplayClass(ref CycleStorageAppliance.<>c__DisplayClass0_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000089 RID: 137 RVA: 0x000040C6 File Offset: 0x000022C6
			public void WriteToDisplayClass(ref CycleStorageAppliance.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x0600008A RID: 138 RVA: 0x000040D4 File Offset: 0x000022D4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00004118 File Offset: 0x00002318
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored_items.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, runtimes.runtime_storage.For(i), runtimes.runtime_held_item.For(i), runtimes.runtime_cycle.For(i));
				}
			}

			// Token: 0x0600008C RID: 140 RVA: 0x000041B1 File Offset: 0x000023B1
			public void ScheduleTimeInitialize(CycleStorageAppliance componentSystem, ref CycleStorageAppliance.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600008D RID: 141 RVA: 0x000041CC File Offset: 0x000023CC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000085 RID: 133
			public EntityContext ctx;

			// Token: 0x04000086 RID: 134
			private CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000087 RID: 135
			[NativeDisableUnsafePtrRestriction]
			private unsafe CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000088 RID: 136
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200005F RID: 95
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600008E RID: 142 RVA: 0x000041F0 File Offset: 0x000023F0
				public void ScheduleTimeInitialize(CycleStorageAppliance componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_stored_items.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_storage.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_held_item.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cycle.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600008F RID: 143 RVA: 0x00004240 File Offset: 0x00002440
				public CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CycleStorageAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_stored_items = this.forParameter_stored_items.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_storage = this.forParameter_storage.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held_item = this.forParameter_held_item.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cycle = this.forParameter_cycle.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000089 RID: 137
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400008A RID: 138
				private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored_items;

				// Token: 0x0400008B RID: 139
				private LambdaParameterValueProvider_IComponentData<CItemStorage> forParameter_storage;

				// Token: 0x0400008C RID: 140
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_held_item;

				// Token: 0x0400008D RID: 141
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCycleItemStorage> forParameter_cycle;

				// Token: 0x02000060 RID: 96
				public struct Runtimes
				{
					// Token: 0x0400008E RID: 142
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400008F RID: 143
					public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored_items;

					// Token: 0x04000090 RID: 144
					public LambdaParameterValueProvider_IComponentData<CItemStorage>.Runtime runtime_storage;

					// Token: 0x04000091 RID: 145
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_held_item;

					// Token: 0x04000092 RID: 146
					public LambdaParameterValueProvider_IComponentData<CCycleItemStorage>.Runtime runtime_cycle;
				}
			}
		}
	}
}
