using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000B1 RID: 177
	[UpdateInGroup(typeof(CreationGroup))]
	public class AttachApplianceProperties : GenericSystemBase
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00006D91 File Offset: 0x00004F91
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CCreateAppliance) }));
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006DC4 File Offset: 0x00004FC4
		protected override void OnUpdate()
		{
			AttachApplianceProperties.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AttachApplianceProperties.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.PostCreation);
			CS$<>8__locals1.data = base.Data;
			ForEachLambdaJobDescription entities = base.Entities;
			AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006E9C File Offset: 0x0000509C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AttachApplianceProperties.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006ED4 File Offset: 0x000050D4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCreateAppliance>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000144 RID: 324
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000145 RID: 325
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000B3 RID: 179
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000FD RID: 253 RVA: 0x00006F4C File Offset: 0x0000514C
			internal void OriginalLambdaBody(Entity e, in CCreateAppliance id)
			{
				if (this.<>4__this.Data.Has<Appliance>(id))
				{
					Appliance appliance;
					if (!this.data.TryGet<Appliance>(id, out appliance, true))
					{
						return;
					}
					ApplianceHelpers.AddApplianceComponents(this.<>4__this.EntityManager, this.ecb, e, appliance);
				}
			}

			// Token: 0x060000FE RID: 254 RVA: 0x00006FAA File Offset: 0x000051AA
			public void ReadFromDisplayClass(ref AttachApplianceProperties.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.data = displayClass.data;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060000FF RID: 255 RVA: 0x00006FD0 File Offset: 0x000051D0
			public void WriteToDisplayClass(ref AttachApplianceProperties.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.data = this.data;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000100 RID: 256 RVA: 0x00006FF8 File Offset: 0x000051F8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000101 RID: 257 RVA: 0x0000703C File Offset: 0x0000523C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_id.For(i));
				}
			}

			// Token: 0x06000102 RID: 258 RVA: 0x000070A0 File Offset: 0x000052A0
			public void ScheduleTimeInitialize(AttachApplianceProperties componentSystem, ref AttachApplianceProperties.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000103 RID: 259 RVA: 0x000070B8 File Offset: 0x000052B8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000149 RID: 329
			public AttachApplianceProperties <>4__this;

			// Token: 0x0400014A RID: 330
			public GameData data;

			// Token: 0x0400014B RID: 331
			public EntityCommandBuffer ecb;

			// Token: 0x0400014C RID: 332
			private AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400014D RID: 333
			[NativeDisableUnsafePtrRestriction]
			private unsafe AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400014E RID: 334
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000B4 RID: 180
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000104 RID: 260 RVA: 0x000070D9 File Offset: 0x000052D9
				public void ScheduleTimeInitialize(AttachApplianceProperties componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_id.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000105 RID: 261 RVA: 0x000070F8 File Offset: 0x000052F8
				public AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AttachApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_id = this.forParameter_id.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400014F RID: 335
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000150 RID: 336
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreateAppliance> forParameter_id;

				// Token: 0x020000B5 RID: 181
				public struct Runtimes
				{
					// Token: 0x04000151 RID: 337
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000152 RID: 338
					public LambdaParameterValueProvider_IComponentData<CCreateAppliance>.Runtime runtime_id;
				}
			}
		}
	}
}
