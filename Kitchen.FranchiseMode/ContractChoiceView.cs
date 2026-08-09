using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class ContractChoiceView : UpdatableObjectView<ContractChoiceView.ViewData>
	{
		// Token: 0x060003BD RID: 957 RVA: 0x00016458 File Offset: 0x00014658
		protected override void UpdateData(ContractChoiceView.ViewData data)
		{
			ContractChoiceView.ViewData data2 = this.Data;
			this.Data = data;
			Contract contract;
			if (GameData.Main.TryGet<Contract>(data.Contract, out contract, true) && this.Label != null)
			{
				this.Label.text = contract.Name;
			}
		}

		// Token: 0x04000385 RID: 901
		[SerializeField]
		[Header("References")]
		private TextMeshPro Label;

		// Token: 0x04000386 RID: 902
		[Header("State")]
		private ContractChoiceView.ViewData Data;

		// Token: 0x0200014C RID: 332
		public class UpdateView : IncrementalViewSystemBase<ContractChoiceView.ViewData>
		{
			// Token: 0x060003BF RID: 959 RVA: 0x000164B0 File Offset: 0x000146B0
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060003C2 RID: 962 RVA: 0x0001656B File Offset: 0x0001476B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ContractChoiceView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x000165A0 File Offset: 0x000147A0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CContractChoice>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000387 RID: 903
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000388 RID: 904
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200014D RID: 333
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003C4 RID: 964 RVA: 0x00016613 File Offset: 0x00014813
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked, [In] ref CContractChoice choice)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked, in choice);
				}

				// Token: 0x060003C5 RID: 965 RVA: 0x00016630 File Offset: 0x00014830
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003C6 RID: 966 RVA: 0x00016674 File Offset: 0x00014874
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked.For(i), runtimes.runtime_choice.For(i));
					}
				}

				// Token: 0x060003C7 RID: 967 RVA: 0x000166F6 File Offset: 0x000148F6
				public void ScheduleTimeInitialize(ContractChoiceView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060003C8 RID: 968 RVA: 0x00016710 File Offset: 0x00014910
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000389 RID: 905
				public ContractChoiceView.UpdateView hostInstance;

				// Token: 0x0400038A RID: 906
				private ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400038B RID: 907
				[NativeDisableUnsafePtrRestriction]
				private unsafe ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400038C RID: 908
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200014E RID: 334
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003C9 RID: 969 RVA: 0x00016731 File Offset: 0x00014931
					public void ScheduleTimeInitialize(ContractChoiceView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_choice.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003CA RID: 970 RVA: 0x00016768 File Offset: 0x00014968
					public ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ContractChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked = this.forParameter_linked.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_choice = this.forParameter_choice.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400038D RID: 909
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400038E RID: 910
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400038F RID: 911
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked;

					// Token: 0x04000390 RID: 912
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CContractChoice> forParameter_choice;

					// Token: 0x0200014F RID: 335
					public struct Runtimes
					{
						// Token: 0x04000391 RID: 913
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000392 RID: 914
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000393 RID: 915
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked;

						// Token: 0x04000394 RID: 916
						public LambdaParameterValueProvider_IComponentData<CContractChoice>.Runtime runtime_choice;
					}
				}
			}
		}

		// Token: 0x02000150 RID: 336
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ContractChoiceView.ViewData>
		{
			// Token: 0x060003CB RID: 971 RVA: 0x000167D9 File Offset: 0x000149D9
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ContractChoiceView>(false);
			}

			// Token: 0x060003CC RID: 972 RVA: 0x000167E2 File Offset: 0x000149E2
			public bool IsChangedFrom(ContractChoiceView.ViewData check)
			{
				return this.Contract != check.Contract;
			}

			// Token: 0x04000395 RID: 917
			[Key(0)]
			public int Contract;
		}
	}
}
