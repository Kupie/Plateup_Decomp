using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000AC RID: 172
	[UpdateInGroup(typeof(CreationGroup))]
	public class AttachKitchenApplianceProperties : GameSystemBase
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x00006A2A File Offset: 0x00004C2A
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CCreateAppliance) }));
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006A5C File Offset: 0x00004C5C
		protected override void OnUpdate()
		{
			AttachKitchenApplianceProperties.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AttachKitchenApplianceProperties.<>c__DisplayClass1_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.PostCreation);
			CS$<>8__locals1.data = base.Data;
			ForEachLambdaJobDescription entities = base.Entities;
			AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006B24 File Offset: 0x00004D24
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AttachKitchenApplianceProperties.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006B5C File Offset: 0x00004D5C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCreateAppliance>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000137 RID: 311
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000138 RID: 312
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000AE RID: 174
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000ED RID: 237 RVA: 0x00006BD4 File Offset: 0x00004DD4
			internal void OriginalLambdaBody(Entity e, in CCreateAppliance id)
			{
				Appliance appliance;
				if (!this.data.TryGet<Appliance>(id, out appliance, true))
				{
					return;
				}
				this.ecb.AddBuffer<CAttachments>(e);
				EffectHelpers.AddApplianceEffectComponents(this.ecb, e, appliance);
			}

			// Token: 0x060000EE RID: 238 RVA: 0x00006C17 File Offset: 0x00004E17
			public void ReadFromDisplayClass(ref AttachKitchenApplianceProperties.<>c__DisplayClass1_0 displayClass)
			{
				this.data = displayClass.data;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060000EF RID: 239 RVA: 0x00006C31 File Offset: 0x00004E31
			public void WriteToDisplayClass(ref AttachKitchenApplianceProperties.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.data = this.data;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x00006C4C File Offset: 0x00004E4C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x00006C90 File Offset: 0x00004E90
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_id.For(i));
				}
			}

			// Token: 0x060000F2 RID: 242 RVA: 0x00006CF4 File Offset: 0x00004EF4
			public void ScheduleTimeInitialize(AttachKitchenApplianceProperties componentSystem, ref AttachKitchenApplianceProperties.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x00006D0C File Offset: 0x00004F0C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400013B RID: 315
			public GameData data;

			// Token: 0x0400013C RID: 316
			public EntityCommandBuffer ecb;

			// Token: 0x0400013D RID: 317
			private AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400013E RID: 318
			[NativeDisableUnsafePtrRestriction]
			private unsafe AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400013F RID: 319
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000AF RID: 175
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000F4 RID: 244 RVA: 0x00006D2D File Offset: 0x00004F2D
				public void ScheduleTimeInitialize(AttachKitchenApplianceProperties componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_id.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000F5 RID: 245 RVA: 0x00006D4C File Offset: 0x00004F4C
				public AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AttachKitchenApplianceProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_id = this.forParameter_id.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000140 RID: 320
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000141 RID: 321
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreateAppliance> forParameter_id;

				// Token: 0x020000B0 RID: 176
				public struct Runtimes
				{
					// Token: 0x04000142 RID: 322
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000143 RID: 323
					public LambdaParameterValueProvider_IComponentData<CCreateAppliance>.Runtime runtime_id;
				}
			}
		}
	}
}
