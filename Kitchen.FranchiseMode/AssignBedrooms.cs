using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000002 RID: 2
	public class AssignBedrooms : FranchiseSystem
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
			this.PlayerMap = new Dictionary<int, Entity>();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000208C File Offset: 0x0000028C
		protected override void OnUpdate()
		{
			NativeArray<Entity> nativeArray = this.Players.ToEntityArray(Allocator.Temp);
			NativeArray<CPlayer> nativeArray2 = this.Players.ToComponentDataArray<CPlayer>(Allocator.Temp);
			this.PlayerMap.Clear();
			for (int i = 0; i < nativeArray2.Length; i++)
			{
				CPlayer cplayer = nativeArray2[i];
				this.PlayerMap.Add(cplayer.Index, nativeArray[i]);
			}
			ForEachLambdaJobDescription entities = base.Entities;
			AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			nativeArray.Dispose();
			nativeArray2.Dispose();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021FB File Offset: 0x000003FB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AssignBedrooms.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002230 File Offset: 0x00000430
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<COwnedByPlayer>(),
				ComponentType.ReadOnly<CBedroomPart>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000001 RID: 1
		private EntityQuery Players;

		// Token: 0x04000002 RID: 2
		private Dictionary<int, Entity> PlayerMap;

		// Token: 0x04000003 RID: 3
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000004 RID: 4
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000003 RID: 3
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000007 RID: 7 RVA: 0x000022A3 File Offset: 0x000004A3
			public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref COwnedByPlayer owner, [In] ref CBedroomPart part)
			{
				this.hostInstance.<OnUpdate>b__3_0(entity, entityInQueryIndex, ref owner, in part);
			}

			// Token: 0x06000008 RID: 8 RVA: 0x000022C0 File Offset: 0x000004C0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000009 RID: 9 RVA: 0x00002304 File Offset: 0x00000504
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_owner.For(i), runtimes.runtime_part.For(i));
				}
			}

			// Token: 0x0600000A RID: 10 RVA: 0x00002386 File Offset: 0x00000586
			public void ScheduleTimeInitialize(AssignBedrooms componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600000B RID: 11 RVA: 0x000023A0 File Offset: 0x000005A0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000005 RID: 5
			public AssignBedrooms hostInstance;

			// Token: 0x04000006 RID: 6
			private AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000007 RID: 7
			[NativeDisableUnsafePtrRestriction]
			private unsafe AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000008 RID: 8
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000004 RID: 4
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600000C RID: 12 RVA: 0x000023C1 File Offset: 0x000005C1
				public void ScheduleTimeInitialize(AssignBedrooms componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_owner.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_part.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600000D RID: 13 RVA: 0x000023F8 File Offset: 0x000005F8
				public AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AssignBedrooms.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_owner = this.forParameter_owner.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_part = this.forParameter_part.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000009 RID: 9
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x0400000A RID: 10
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x0400000B RID: 11
				private LambdaParameterValueProvider_IComponentData<COwnedByPlayer> forParameter_owner;

				// Token: 0x0400000C RID: 12
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CBedroomPart> forParameter_part;

				// Token: 0x02000005 RID: 5
				public struct Runtimes
				{
					// Token: 0x0400000D RID: 13
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x0400000E RID: 14
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x0400000F RID: 15
					public LambdaParameterValueProvider_IComponentData<COwnedByPlayer>.Runtime runtime_owner;

					// Token: 0x04000010 RID: 16
					public LambdaParameterValueProvider_IComponentData<CBedroomPart>.Runtime runtime_part;
				}
			}
		}
	}
}
