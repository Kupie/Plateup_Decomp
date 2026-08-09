using System;
using System.Linq;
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
	// Token: 0x02000609 RID: 1545
	[UpdateAfter(typeof(ApplyItemProcesses))]
	public class ApplyGlobalProcesses : GameSystemBase
	{
		// Token: 0x06001197 RID: 4503 RVA: 0x0004C514 File Offset: 0x0004A714
		protected override void OnUpdate()
		{
			ApplyGlobalProcesses.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ApplyGlobalProcesses.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x0004C604 File Offset: 0x0004A804
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyGlobalProcesses.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0004C63C File Offset: 0x0004A83C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400116E RID: 4462
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400116F RID: 4463
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200060C RID: 1548
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600119F RID: 4511 RVA: 0x0004C6DC File Offset: 0x0004A8DC
			internal void OriginalLambdaBody(Entity e, in CItem item_component, in CHeldBy holder)
			{
				Item item;
				if (!GameData.Main.TryGet<Item>(item_component.ID, out item, false))
				{
					return;
				}
				if (item_component.IsPartial)
				{
					return;
				}
				if (item.AutomaticItemProcess.Process == null)
				{
					return;
				}
				CItemUndergoingProcess citemUndergoingProcess;
				if (this.<>4__this.Require<CItemUndergoingProcess>(e, out citemUndergoingProcess) && citemUndergoingProcess.CurrentChange != 0f && citemUndergoingProcess.Process != 0 && citemUndergoingProcess.Process != item.AutomaticItemProcess.Process.ID)
				{
					return;
				}
				if (citemUndergoingProcess.Process != item.AutomaticItemProcess.Process.ID)
				{
					citemUndergoingProcess = default(CItemUndergoingProcess);
				}
				CAppliance cappliance;
				if (!this.<>4__this.Has<CIsInactive>(holder) && this.<>4__this.Require<CAppliance>(holder, out cappliance) && item.AutomaticItemProcess.Process.IsCounteractedBy != null)
				{
					ApplyGlobalProcesses.<>c__DisplayClass0_1 CS$<>8__locals1 = new ApplyGlobalProcesses.<>c__DisplayClass0_1();
					CS$<>8__locals1.counter = item.AutomaticItemProcess.Process.IsCounteractedBy;
					Appliance appliance;
					if (GameData.Main.TryGet<Appliance>(cappliance.ID, out appliance, false) && appliance.Processes.Any((Appliance.ApplianceProcesses p) => p.Process.ID == CS$<>8__locals1.counter.ID))
					{
						if (citemUndergoingProcess.Process != 0)
						{
							this.ecb.RemoveComponent<CItemUndergoingProcess>(e);
						}
						return;
					}
				}
				if (!this._ComponentDataFromEntity_CItemUndergoingProcess_0.HasComponent(e))
				{
					this.ecb.AddComponent<CItemUndergoingProcess>(e);
				}
				float num = 1f / item.AutomaticItemProcess.Duration;
				float num2 = this.dt * num;
				citemUndergoingProcess.Process = item.AutomaticItemProcess.Process.ID;
				citemUndergoingProcess.IsBad = item.AutomaticItemProcess.IsBad;
				citemUndergoingProcess.Progress = Mathf.Clamp01(citemUndergoingProcess.Progress + num2);
				citemUndergoingProcess.Actor = default(Entity);
				citemUndergoingProcess.Appliance = default(Entity);
				citemUndergoingProcess.IsAutomatic = true;
				citemUndergoingProcess.CurrentChange = num;
				this.ecb.SetComponent<CItemUndergoingProcess>(e, citemUndergoingProcess);
			}

			// Token: 0x060011A0 RID: 4512 RVA: 0x0004C8D9 File Offset: 0x0004AAD9
			public void ReadFromDisplayClass(ref ApplyGlobalProcesses.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
				this.dt = displayClass.dt;
			}

			// Token: 0x060011A1 RID: 4513 RVA: 0x0004C8FF File Offset: 0x0004AAFF
			public void WriteToDisplayClass(ref ApplyGlobalProcesses.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
				displayClass.dt = this.dt;
			}

			// Token: 0x060011A2 RID: 4514 RVA: 0x0004C928 File Offset: 0x0004AB28
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060011A3 RID: 4515 RVA: 0x0004C96C File Offset: 0x0004AB6C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_item_component.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x060011A4 RID: 4516 RVA: 0x0004C9DF File Offset: 0x0004ABDF
			public void ScheduleTimeInitialize(ApplyGlobalProcesses componentSystem, ref ApplyGlobalProcesses.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CItemUndergoingProcess_0 = componentSystem.GetComponentDataFromEntity<CItemUndergoingProcess>(true);
			}

			// Token: 0x060011A5 RID: 4517 RVA: 0x0004CA04 File Offset: 0x0004AC04
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001174 RID: 4468
			public ApplyGlobalProcesses <>4__this;

			// Token: 0x04001175 RID: 4469
			public EntityCommandBuffer ecb;

			// Token: 0x04001176 RID: 4470
			public float dt;

			// Token: 0x04001177 RID: 4471
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CItemUndergoingProcess> _ComponentDataFromEntity_CItemUndergoingProcess_0;

			// Token: 0x04001178 RID: 4472
			private ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001179 RID: 4473
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400117A RID: 4474
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200060D RID: 1549
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060011A6 RID: 4518 RVA: 0x0004CA25 File Offset: 0x0004AC25
				public void ScheduleTimeInitialize(ApplyGlobalProcesses componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_item_component.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060011A7 RID: 4519 RVA: 0x0004CA50 File Offset: 0x0004AC50
				public ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyGlobalProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item_component = this.forParameter_item_component.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400117B RID: 4475
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400117C RID: 4476
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item_component;

				// Token: 0x0400117D RID: 4477
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x0200060E RID: 1550
				public struct Runtimes
				{
					// Token: 0x0400117E RID: 4478
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400117F RID: 4479
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item_component;

					// Token: 0x04001180 RID: 4480
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
				}
			}
		}
	}
}
