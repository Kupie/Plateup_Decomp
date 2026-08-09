using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000232 RID: 562
	public class DeskIterateDiscount : GameSystemBase
	{
		// Token: 0x060005F4 RID: 1524 RVA: 0x00018FB0 File Offset: 0x000171B0
		protected override void OnUpdate()
		{
			DeskIterateDiscount.<>c__DisplayClass1_0 CS$<>8__locals1 = default(DeskIterateDiscount.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.time = base.Time.TotalTime;
			ForEachLambdaJobDescription entities = base.Entities;
			DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00019088 File Offset: 0x00017288
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DeskIterateDiscount.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000190C0 File Offset: 0x000172C0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplianceDeskIterate>(),
				ComponentType.ReadWrite<CGrantsShopDiscount>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000531 RID: 1329
		public readonly float[] Discounts = new float[]
		{
			1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f,
			20f
		};

		// Token: 0x04000532 RID: 1330
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000533 RID: 1331
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000234 RID: 564
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005FA RID: 1530 RVA: 0x00019148 File Offset: 0x00017348
			internal void OriginalLambdaBody(Entity e, ref CApplianceDeskIterate desk, ref CGrantsShopDiscount discount)
			{
				if (desk.RequestUpdate)
				{
					desk.RequestUpdate = false;
					int num = global::UnityEngine.Random.Range(0, this.<>4__this.Discounts.Length);
					discount.Amount = this.<>4__this.Discounts[num] / 100f;
					desk.AverageTime = 15f - (float)num;
					desk.NextUpdateTime = this.time + (0.75f + 0.5f * global::UnityEngine.Random.value) * desk.AverageTime;
				}
			}

			// Token: 0x060005FB RID: 1531 RVA: 0x000191C4 File Offset: 0x000173C4
			public void ReadFromDisplayClass(ref DeskIterateDiscount.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.time = displayClass.time;
			}

			// Token: 0x060005FC RID: 1532 RVA: 0x000191DE File Offset: 0x000173DE
			public void WriteToDisplayClass(ref DeskIterateDiscount.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.time = this.time;
			}

			// Token: 0x060005FD RID: 1533 RVA: 0x000191F8 File Offset: 0x000173F8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005FE RID: 1534 RVA: 0x0001923C File Offset: 0x0001743C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_desk.For(i), runtimes.runtime_discount.For(i));
				}
			}

			// Token: 0x060005FF RID: 1535 RVA: 0x000192AF File Offset: 0x000174AF
			public void ScheduleTimeInitialize(DeskIterateDiscount componentSystem, ref DeskIterateDiscount.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000600 RID: 1536 RVA: 0x000192C8 File Offset: 0x000174C8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000536 RID: 1334
			public DeskIterateDiscount <>4__this;

			// Token: 0x04000537 RID: 1335
			public float time;

			// Token: 0x04000538 RID: 1336
			private DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000539 RID: 1337
			[NativeDisableUnsafePtrRestriction]
			private unsafe DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400053A RID: 1338
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000235 RID: 565
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000601 RID: 1537 RVA: 0x000192E9 File Offset: 0x000174E9
				public void ScheduleTimeInitialize(DeskIterateDiscount componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_discount.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000602 RID: 1538 RVA: 0x00019314 File Offset: 0x00017514
				public DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DeskIterateDiscount.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_discount = this.forParameter_discount.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400053B RID: 1339
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400053C RID: 1340
				private LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate> forParameter_desk;

				// Token: 0x0400053D RID: 1341
				private LambdaParameterValueProvider_IComponentData<CGrantsShopDiscount> forParameter_discount;

				// Token: 0x02000236 RID: 566
				public struct Runtimes
				{
					// Token: 0x0400053E RID: 1342
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400053F RID: 1343
					public LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate>.Runtime runtime_desk;

					// Token: 0x04000540 RID: 1344
					public LambdaParameterValueProvider_IComponentData<CGrantsShopDiscount>.Runtime runtime_discount;
				}
			}
		}
	}
}
