using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200045D RID: 1117
	public class SpawnTableDirt : GameSystemBase
	{
		// Token: 0x06000C5F RID: 3167 RVA: 0x0003409B File Offset: 0x0003229B
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CTableSpawnDirt) }));
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x000340CC File Offset: 0x000322CC
		protected override void OnUpdate()
		{
			SpawnTableDirt.<>c__DisplayClass1_0 CS$<>8__locals1 = default(SpawnTableDirt.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00034188 File Offset: 0x00032388
		private void SpawnDirt(DynamicBuffer<CTableSetParts> parts, DynamicBuffer<CDirtItem> dirt_items, EntityCommandBuffer ecb, Entity e, CTableSpawnDirt request)
		{
			if (parts.IsEmpty)
			{
				return;
			}
			CTableSetParts ctableSetParts = parts[0];
			foreach (CDirtItem cdirtItem in dirt_items)
			{
				int num = cdirtItem.ID;
				bool flag = false;
				CHalloweenOrder challoweenOrder;
				if (base.Require<CHalloweenOrder>(e, out challoweenOrder))
				{
					flag = challoweenOrder.State == TrickTreatStates.TrickExtraRubbish;
				}
				Item item;
				if (!request.BlockExtendedDirt && (flag || (global::UnityEngine.Random.value < 0.5f && base.HasStatus(RestaurantStatus.LeaveExtendedDirt))) && base.Data.TryGet<Item>(num, out item, false) && item.ExtendedDirtItem != null)
				{
					num = item.ExtendedDirtItem.ID;
				}
				Entity entity = ecb.CreateEntity();
				ecb.AddComponent<CCreateItem>(entity, new CCreateItem
				{
					ID = num
				});
				ecb.AddComponent<CStoredBy>(entity, new CStoredBy
				{
					Storage = ctableSetParts
				});
				ecb.AppendToBuffer<CItemStored>(ctableSetParts, new CItemStored
				{
					StoredItem = entity
				});
			}
			dirt_items.Clear();
			for (int i = 0; i < parts.Length; i++)
			{
				CTableSetParts ctableSetParts2 = parts[i];
				if (!request.ReuseConsumables && !base.Has<CPreserveTableConsumables>(ctableSetParts2))
				{
					DynamicBuffer<CAttachments> buffer = base.GetBuffer<CAttachments>(ctableSetParts2);
					for (int j = 0; j < buffer.Length; j++)
					{
						CAttachments cattachments = buffer[j];
						if (base.HasComponent<CDestroyAfterTableUsed>(cattachments))
						{
							ecb.DestroyEntity(cattachments);
						}
					}
				}
			}
			ecb.RemoveComponent<CTableSpawnDirt>(e);
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00034358 File Offset: 0x00032558
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SpawnTableDirt.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00034390 File Offset: 0x00032590
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTableSpawnDirt>(),
				ComponentType.ReadWrite<CDirtItem>(),
				ComponentType.ReadOnly<CTableSetParts>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000B9C RID: 2972
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000B9D RID: 2973
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200045F RID: 1119
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000C67 RID: 3175 RVA: 0x00034413 File Offset: 0x00032613
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CDirtItem> dirt_items, in DynamicBuffer<CTableSetParts> parts, in CTableSpawnDirt request)
			{
				this.<>4__this.SpawnDirt(parts, dirt_items, this.ecb, e, request);
			}

			// Token: 0x06000C68 RID: 3176 RVA: 0x0003443A File Offset: 0x0003263A
			public void ReadFromDisplayClass(ref SpawnTableDirt.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000C69 RID: 3177 RVA: 0x00034454 File Offset: 0x00032654
			public void WriteToDisplayClass(ref SpawnTableDirt.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000C6A RID: 3178 RVA: 0x00034470 File Offset: 0x00032670
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000C6B RID: 3179 RVA: 0x000344B4 File Offset: 0x000326B4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CDirtItem> dynamicBuffer = runtimes.runtime_dirt_items.For(i);
					DynamicBuffer<CTableSetParts> dynamicBuffer2 = runtimes.runtime_parts.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, in dynamicBuffer2, runtimes.runtime_request.For(i));
				}
			}

			// Token: 0x06000C6C RID: 3180 RVA: 0x00034546 File Offset: 0x00032746
			public void ScheduleTimeInitialize(SpawnTableDirt componentSystem, ref SpawnTableDirt.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000C6D RID: 3181 RVA: 0x00034560 File Offset: 0x00032760
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000BA0 RID: 2976
			public SpawnTableDirt <>4__this;

			// Token: 0x04000BA1 RID: 2977
			public EntityCommandBuffer ecb;

			// Token: 0x04000BA2 RID: 2978
			private SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000BA3 RID: 2979
			[NativeDisableUnsafePtrRestriction]
			private unsafe SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000BA4 RID: 2980
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000460 RID: 1120
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000C6E RID: 3182 RVA: 0x00034581 File Offset: 0x00032781
				public void ScheduleTimeInitialize(SpawnTableDirt componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_dirt_items.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_parts.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_request.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000C6F RID: 3183 RVA: 0x000345B8 File Offset: 0x000327B8
				public SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SpawnTableDirt.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_dirt_items = this.forParameter_dirt_items.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_parts = this.forParameter_parts.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_request = this.forParameter_request.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000BA5 RID: 2981
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000BA6 RID: 2982
				private LambdaParameterValueProvider_DynamicBuffer<CDirtItem> forParameter_dirt_items;

				// Token: 0x04000BA7 RID: 2983
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CTableSetParts> forParameter_parts;

				// Token: 0x04000BA8 RID: 2984
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTableSpawnDirt> forParameter_request;

				// Token: 0x02000461 RID: 1121
				public struct Runtimes
				{
					// Token: 0x04000BA9 RID: 2985
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000BAA RID: 2986
					public LambdaParameterValueProvider_DynamicBuffer<CDirtItem>.Runtime runtime_dirt_items;

					// Token: 0x04000BAB RID: 2987
					public LambdaParameterValueProvider_DynamicBuffer<CTableSetParts>.Runtime runtime_parts;

					// Token: 0x04000BAC RID: 2988
					public LambdaParameterValueProvider_IComponentData<CTableSpawnDirt>.Runtime runtime_request;
				}
			}
		}
	}
}
