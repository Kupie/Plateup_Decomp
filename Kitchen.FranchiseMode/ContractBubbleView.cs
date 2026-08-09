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
	// Token: 0x02000145 RID: 325
	[Serializable]
	public class ContractBubbleView : UpdatableObjectView<ContractBubbleView.ViewData>
	{
		// Token: 0x060003AE RID: 942 RVA: 0x00016068 File Offset: 0x00014268
		protected override void UpdateData(ContractBubbleView.ViewData data)
		{
			Contract contract;
			if (GameData.Main.TryGet<Contract>(data.Contract, out contract, false))
			{
				this.Title.text = contract.Name;
				this.Description.text = contract.Description;
				this.Multiplier.text = string.Format("x{0} XP", Mathf.Round(contract.ExperienceMultiplier * 10f) / 10f);
				this.ExpBadge.SetActive(Math.Abs(contract.ExperienceMultiplier - 1f) > 0.01f);
			}
			Animator animator = this.Animator;
			if (animator == null)
			{
				return;
			}
			animator.Update(0f);
		}

		// Token: 0x04000371 RID: 881
		[Header("References")]
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x04000372 RID: 882
		[SerializeField]
		private TextMeshPro Description;

		// Token: 0x04000373 RID: 883
		[SerializeField]
		private GameObject ExpBadge;

		// Token: 0x04000374 RID: 884
		[SerializeField]
		private TextMeshPro Multiplier;

		// Token: 0x04000375 RID: 885
		[SerializeField]
		private Animator Animator;

		// Token: 0x02000146 RID: 326
		public class UpdateView : IncrementalViewSystemBase<ContractBubbleView.ViewData>
		{
			// Token: 0x060003B0 RID: 944 RVA: 0x00016120 File Offset: 0x00014320
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060003B3 RID: 947 RVA: 0x000161D6 File Offset: 0x000143D6
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ContractBubbleView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060003B4 RID: 948 RVA: 0x0001620C File Offset: 0x0001440C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CContractBubble>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000376 RID: 886
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000377 RID: 887
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000147 RID: 327
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003B5 RID: 949 RVA: 0x0001627F File Offset: 0x0001447F
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CContractBubble info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in info);
				}

				// Token: 0x060003B6 RID: 950 RVA: 0x0001629C File Offset: 0x0001449C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003B7 RID: 951 RVA: 0x000162E0 File Offset: 0x000144E0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x060003B8 RID: 952 RVA: 0x00016362 File Offset: 0x00014562
				public void ScheduleTimeInitialize(ContractBubbleView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060003B9 RID: 953 RVA: 0x0001637C File Offset: 0x0001457C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000378 RID: 888
				public ContractBubbleView.UpdateView hostInstance;

				// Token: 0x04000379 RID: 889
				private ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400037A RID: 890
				[NativeDisableUnsafePtrRestriction]
				private unsafe ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400037B RID: 891
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000148 RID: 328
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003BA RID: 954 RVA: 0x0001639D File Offset: 0x0001459D
					public void ScheduleTimeInitialize(ContractBubbleView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003BB RID: 955 RVA: 0x000163D4 File Offset: 0x000145D4
					public ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ContractBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400037C RID: 892
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400037D RID: 893
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400037E RID: 894
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x0400037F RID: 895
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CContractBubble> forParameter_info;

					// Token: 0x02000149 RID: 329
					public struct Runtimes
					{
						// Token: 0x04000380 RID: 896
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000381 RID: 897
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000382 RID: 898
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x04000383 RID: 899
						public LambdaParameterValueProvider_IComponentData<CContractBubble>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x0200014A RID: 330
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ContractBubbleView.ViewData>
		{
			// Token: 0x060003BC RID: 956 RVA: 0x00016445 File Offset: 0x00014645
			public bool IsChangedFrom(ContractBubbleView.ViewData check)
			{
				return this.Contract != check.Contract;
			}

			// Token: 0x04000384 RID: 900
			[Key(0)]
			public int Contract;
		}
	}
}
