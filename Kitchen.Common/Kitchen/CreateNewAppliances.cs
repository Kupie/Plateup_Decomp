using System;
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
	// Token: 0x02000057 RID: 87
	[UpdateInGroup(typeof(CreationGroup))]
	public class CreateNewAppliances : GenericSystemBase
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00003785 File Offset: 0x00001985
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CCreateAppliance) }));
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000037B8 File Offset: 0x000019B8
		protected override void OnUpdate()
		{
			CreateNewAppliances.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CreateNewAppliances.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.PostCreation);
			ForEachLambdaJobDescription entities = base.Entities;
			CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003870 File Offset: 0x00001A70
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateNewAppliances.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000038A8 File Offset: 0x00001AA8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCreateAppliance>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000072 RID: 114
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000073 RID: 115
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000059 RID: 89
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000078 RID: 120 RVA: 0x00003930 File Offset: 0x00001B30
			internal void OriginalLambdaBody(Entity e, in CCreateAppliance id, in CPosition pos)
			{
				Appliance appliance;
				if (this.<>4__this.Data.TryGet<Appliance>(id, out appliance, true))
				{
					if (this._ComponentDataFromEntity_CHeldBy_0.HasComponent(e))
					{
						this.ecb.AddComponent<CHeldAppliance>(e, default(CHeldAppliance));
						this.ecb.AddComponent<CRequiresView>(e, new CRequiresView
						{
							Type = ViewType.HeldAppliance
						});
					}
					else
					{
						this.ecb.AddComponent<CRequiresView>(e, new CRequiresView
						{
							Type = ViewType.Appliance
						});
					}
					this.ecb.AddComponent<CAppliance>(e, new CAppliance
					{
						ID = id,
						Layer = appliance.Layer
					});
					this.ecb.AddComponent<CApplyingProcess>(e, default(CApplyingProcess));
					this.ecb.AddBuffer<CBeingActedOnBy>(e);
					this.ecb.RemoveComponent<CCreateAppliance>(e);
					return;
				}
				Debug.LogError(string.Format("Tried to make non-existent appliance with {0}", id.ID));
				this.ecb.DestroyEntity(e);
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00003A4A File Offset: 0x00001C4A
			public void ReadFromDisplayClass(ref CreateNewAppliances.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600007A RID: 122 RVA: 0x00003A64 File Offset: 0x00001C64
			public void WriteToDisplayClass(ref CreateNewAppliances.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600007B RID: 123 RVA: 0x00003A80 File Offset: 0x00001C80
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00003AC4 File Offset: 0x00001CC4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_id.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00003B37 File Offset: 0x00001D37
			public void ScheduleTimeInitialize(CreateNewAppliances componentSystem, ref CreateNewAppliances.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CHeldBy_0 = componentSystem.GetComponentDataFromEntity<CHeldBy>(true);
			}

			// Token: 0x0600007E RID: 126 RVA: 0x00003B5C File Offset: 0x00001D5C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000076 RID: 118
			public CreateNewAppliances <>4__this;

			// Token: 0x04000077 RID: 119
			public EntityCommandBuffer ecb;

			// Token: 0x04000078 RID: 120
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CHeldBy> _ComponentDataFromEntity_CHeldBy_0;

			// Token: 0x04000079 RID: 121
			private CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400007A RID: 122
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400007B RID: 123
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200005A RID: 90
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600007F RID: 127 RVA: 0x00003B7D File Offset: 0x00001D7D
				public void ScheduleTimeInitialize(CreateNewAppliances componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_id.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000080 RID: 128 RVA: 0x00003BA8 File Offset: 0x00001DA8
				public CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateNewAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_id = this.forParameter_id.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400007C RID: 124
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400007D RID: 125
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreateAppliance> forParameter_id;

				// Token: 0x0400007E RID: 126
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0200005B RID: 91
				public struct Runtimes
				{
					// Token: 0x0400007F RID: 127
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000080 RID: 128
					public LambdaParameterValueProvider_IComponentData<CCreateAppliance>.Runtime runtime_id;

					// Token: 0x04000081 RID: 129
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
