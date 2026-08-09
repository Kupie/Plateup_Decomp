using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200021E RID: 542
	public class MoveHoldersIntoProviders : GameSystemBase
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x00017F88 File Offset: 0x00016188
		protected override void OnUpdate()
		{
			MoveHoldersIntoProviders.<>c__DisplayClass0_0 CS$<>8__locals1 = default(MoveHoldersIntoProviders.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.data = base.Data;
			ForEachLambdaJobDescription entities = base.Entities;
			MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00018054 File Offset: 0x00016254
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MoveHoldersIntoProviders.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001808C File Offset: 0x0001628C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemHolder>(),
				ComponentType.ReadWrite<CItemProvider>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040004F2 RID: 1266
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004F3 RID: 1267
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000220 RID: 544
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005BD RID: 1469 RVA: 0x00018114 File Offset: 0x00016314
			internal void OriginalLambdaBody(Entity e, ref CItemHolder holder, ref CItemProvider provider)
			{
				if (!provider.AutoGrabFromHolder)
				{
					return;
				}
				if (holder.HeldItem == default(Entity))
				{
					return;
				}
				CItem citem = this._ComponentDataFromEntity_CItem_0[holder.HeldItem];
				Item item;
				if (!this.data.TryGet<Item>(citem, out item, true))
				{
					return;
				}
				bool flag = this._ComponentDataFromEntity_CDynamicItemProvider_1.HasComponent(e);
				if (provider.PreventReturns)
				{
					return;
				}
				if (provider.ProvidedItem != item.ID && (!flag || provider.Available != 0))
				{
					return;
				}
				if (provider.Maximum > 0 && provider.Available == provider.Maximum)
				{
					return;
				}
				if (provider.Available == 0 && flag)
				{
					if (item is ItemGroup)
					{
						return;
					}
					ItemStorage itemStorageFlags = item.ItemStorageFlags;
					ItemStorage storageFlags = this._ComponentDataFromEntity_CDynamicItemProvider_1[e].StorageFlags;
					if (!itemStorageFlags.HasFlag(storageFlags))
					{
						return;
					}
				}
				this.ecb.DestroyEntity(holder.HeldItem);
				holder.HeldItem = default(Entity);
				if (provider.Maximum > 0)
				{
					provider.Available++;
					provider.SetAsItem(item.ID);
				}
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x00018239 File Offset: 0x00016439
			public void ReadFromDisplayClass(ref MoveHoldersIntoProviders.<>c__DisplayClass0_0 displayClass)
			{
				this.data = displayClass.data;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060005BF RID: 1471 RVA: 0x00018253 File Offset: 0x00016453
			public void WriteToDisplayClass(ref MoveHoldersIntoProviders.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.data = this.data;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x00018270 File Offset: 0x00016470
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005C1 RID: 1473 RVA: 0x000182B4 File Offset: 0x000164B4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_holder.For(i), runtimes.runtime_provider.For(i));
				}
			}

			// Token: 0x060005C2 RID: 1474 RVA: 0x00018327 File Offset: 0x00016527
			public void ScheduleTimeInitialize(MoveHoldersIntoProviders componentSystem, ref MoveHoldersIntoProviders.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CItem_0 = componentSystem.GetComponentDataFromEntity<CItem>(true);
				this._ComponentDataFromEntity_CDynamicItemProvider_1 = componentSystem.GetComponentDataFromEntity<CDynamicItemProvider>(true);
			}

			// Token: 0x060005C3 RID: 1475 RVA: 0x0001835C File Offset: 0x0001655C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004F7 RID: 1271
			public GameData data;

			// Token: 0x040004F8 RID: 1272
			public EntityCommandBuffer ecb;

			// Token: 0x040004F9 RID: 1273
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CItem> _ComponentDataFromEntity_CItem_0;

			// Token: 0x040004FA RID: 1274
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CDynamicItemProvider> _ComponentDataFromEntity_CDynamicItemProvider_1;

			// Token: 0x040004FB RID: 1275
			private MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004FC RID: 1276
			[NativeDisableUnsafePtrRestriction]
			private unsafe MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004FD RID: 1277
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000221 RID: 545
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005C4 RID: 1476 RVA: 0x0001837D File Offset: 0x0001657D
				public void ScheduleTimeInitialize(MoveHoldersIntoProviders componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060005C5 RID: 1477 RVA: 0x000183A8 File Offset: 0x000165A8
				public MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MoveHoldersIntoProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004FE RID: 1278
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004FF RID: 1279
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x04000500 RID: 1280
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x02000222 RID: 546
				public struct Runtimes
				{
					// Token: 0x04000501 RID: 1281
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000502 RID: 1282
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x04000503 RID: 1283
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
				}
			}
		}
	}
}
