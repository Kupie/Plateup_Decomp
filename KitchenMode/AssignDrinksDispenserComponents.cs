using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004F7 RID: 1271
	public class AssignDrinksDispenserComponents : GameSystemBase
	{
		// Token: 0x06000E69 RID: 3689 RVA: 0x0003DFDC File Offset: 0x0003C1DC
		protected override void OnUpdate()
		{
			AssignDrinksDispenserComponents.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AssignDrinksDispenserComponents.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0003E088 File Offset: 0x0003C288
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AssignDrinksDispenserComponents.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0003E0C0 File Offset: 0x0003C2C0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CApplianceDrinkDispenser>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDrinkProvider>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000DD4 RID: 3540
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000DD5 RID: 3541
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004F9 RID: 1273
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000E6F RID: 3695 RVA: 0x0003E15C File Offset: 0x0003C35C
			internal void OriginalLambdaBody(Entity e, in CApplianceDrinkDispenser drink_type)
			{
				if (drink_type.DrinkType == DrinkType.Wine)
				{
					int num = 1;
					num++;
					if (global::UnityEngine.Random.value < 0.5f)
					{
						num++;
					}
					CDrinkProvider cdrinkProvider = new CDrinkProvider
					{
						Drink = DrinkData.Create(global::UnityEngine.Random.Range(1, 6), (num >= 2) ? global::UnityEngine.Random.Range(1, 6) : (-1), (num >= 3) ? global::UnityEngine.Random.Range(1, 6) : (-1)),
						IsVisible = drink_type.IsVisible
					};
					this.ecb.AddComponent<CDrinkProvider>(e, cdrinkProvider);
				}
				if (drink_type.DrinkType == DrinkType.Beer)
				{
					CDrinkProvider cdrinkProvider = new CDrinkProvider
					{
						Drink = DrinkData.Create(global::UnityEngine.Random.Range(1, 6), -1, -1),
						IsVisible = drink_type.IsVisible
					};
					this.ecb.AddComponent<CDrinkProvider>(e, cdrinkProvider);
				}
			}

			// Token: 0x06000E70 RID: 3696 RVA: 0x0003E218 File Offset: 0x0003C418
			public void ReadFromDisplayClass(ref AssignDrinksDispenserComponents.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000E71 RID: 3697 RVA: 0x0003E226 File Offset: 0x0003C426
			public void WriteToDisplayClass(ref AssignDrinksDispenserComponents.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000E72 RID: 3698 RVA: 0x0003E234 File Offset: 0x0003C434
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000E73 RID: 3699 RVA: 0x0003E278 File Offset: 0x0003C478
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_drink_type.For(i));
				}
			}

			// Token: 0x06000E74 RID: 3700 RVA: 0x0003E2DC File Offset: 0x0003C4DC
			public void ScheduleTimeInitialize(AssignDrinksDispenserComponents componentSystem, ref AssignDrinksDispenserComponents.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000E75 RID: 3701 RVA: 0x0003E2F4 File Offset: 0x0003C4F4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000DD7 RID: 3543
			public EntityCommandBuffer ecb;

			// Token: 0x04000DD8 RID: 3544
			private AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000DD9 RID: 3545
			[NativeDisableUnsafePtrRestriction]
			private unsafe AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000DDA RID: 3546
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004FA RID: 1274
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000E76 RID: 3702 RVA: 0x0003E315 File Offset: 0x0003C515
				public void ScheduleTimeInitialize(AssignDrinksDispenserComponents componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_drink_type.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000E77 RID: 3703 RVA: 0x0003E334 File Offset: 0x0003C534
				public AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AssignDrinksDispenserComponents.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_drink_type = this.forParameter_drink_type.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000DDB RID: 3547
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000DDC RID: 3548
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CApplianceDrinkDispenser> forParameter_drink_type;

				// Token: 0x020004FB RID: 1275
				public struct Runtimes
				{
					// Token: 0x04000DDD RID: 3549
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000DDE RID: 3550
					public LambdaParameterValueProvider_IComponentData<CApplianceDrinkDispenser>.Runtime runtime_drink_type;
				}
			}
		}
	}
}
