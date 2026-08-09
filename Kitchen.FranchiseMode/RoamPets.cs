using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000101 RID: 257
	public class RoamPets : FranchiseSystem
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x000119B8 File Offset: 0x0000FBB8
		protected override void OnUpdate()
		{
			RoamPets.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RoamPets.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.Temp);
			try
			{
				CS$<>8__locals1.dt = base.Time.DeltaTime;
				ForEachLambdaJobDescription entities = base.Entities;
				RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.ecb.Playback(base.EntityManager);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ecb).Dispose();
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RoamPets.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00011AFC File Offset: 0x0000FCFC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupWait>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CGroupStartLeaving>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040002A4 RID: 676
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002A5 RID: 677
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000103 RID: 259
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002DC RID: 732 RVA: 0x00011BA8 File Offset: 0x0000FDA8
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> group)
			{
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer = group;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					if (global::UnityEngine.Random.value <= 0.03f * this.dt)
					{
						CPosition cposition = new Vector3((float)global::UnityEngine.Random.Range(4, 7), 0f, (float)global::UnityEngine.Random.Range(-2, 6));
						dynamicBuffer = group;
						if (!this._ComponentDataFromEntity_CMoveToLocation_0.HasComponent(dynamicBuffer[num]))
						{
							dynamicBuffer = group;
							this.ecb.AddComponent<CMoveToLocation>(dynamicBuffer[num]);
						}
						dynamicBuffer = group;
						this.ecb.SetComponent<CMoveToLocation>(dynamicBuffer[num], new CMoveToLocation
						{
							Location = cposition,
							DesiredFacing = cposition + global::UnityEngine.Random.insideUnitCircle.normalized,
							StoppingDistance = 0.5f
						});
					}
					num++;
				}
			}

			// Token: 0x060002DD RID: 733 RVA: 0x00011CB2 File Offset: 0x0000FEB2
			public void ReadFromDisplayClass(ref RoamPets.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060002DE RID: 734 RVA: 0x00011CCC File Offset: 0x0000FECC
			public void WriteToDisplayClass(ref RoamPets.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060002DF RID: 735 RVA: 0x00011CE8 File Offset: 0x0000FEE8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002E0 RID: 736 RVA: 0x00011D2C File Offset: 0x0000FF2C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer);
				}
			}

			// Token: 0x060002E1 RID: 737 RVA: 0x00011D98 File Offset: 0x0000FF98
			public void ScheduleTimeInitialize(RoamPets componentSystem, ref RoamPets.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CMoveToLocation_0 = componentSystem.GetComponentDataFromEntity<CMoveToLocation>(true);
			}

			// Token: 0x060002E2 RID: 738 RVA: 0x00011DC0 File Offset: 0x0000FFC0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002A9 RID: 681
			public float dt;

			// Token: 0x040002AA RID: 682
			public EntityCommandBuffer ecb;

			// Token: 0x040002AB RID: 683
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CMoveToLocation> _ComponentDataFromEntity_CMoveToLocation_0;

			// Token: 0x040002AC RID: 684
			private RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002AD RID: 685
			[NativeDisableUnsafePtrRestriction]
			private unsafe RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002AE RID: 686
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000104 RID: 260
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002E3 RID: 739 RVA: 0x00011DE1 File Offset: 0x0000FFE1
				public void ScheduleTimeInitialize(RoamPets componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002E4 RID: 740 RVA: 0x00011E00 File Offset: 0x00010000
				public RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RoamPets.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002AF RID: 687
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002B0 RID: 688
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x02000105 RID: 261
				public struct Runtimes
				{
					// Token: 0x040002B1 RID: 689
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002B2 RID: 690
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}
		}
	}
}
