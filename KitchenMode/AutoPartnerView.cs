using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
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
	// Token: 0x020002DC RID: 732
	public class AutoPartnerView : UpdatableObjectView<AutoPartnerView.ViewData>
	{
		// Token: 0x0600084A RID: 2122 RVA: 0x00021E28 File Offset: 0x00020028
		protected override void UpdateData(AutoPartnerView.ViewData view_data)
		{
			ref AutoPartnerView.ViewData data = this.Data;
			this.Data = view_data;
			if (data.GroupID != view_data.GroupID && this.GroupIdentifiers != null)
			{
				foreach (TextMeshPro textMeshPro in this.GroupIdentifiers)
				{
					if (textMeshPro != null)
					{
						textMeshPro.gameObject.SetActive(view_data.GroupID != 0);
						textMeshPro.text = view_data.GroupID.ToString();
					}
				}
			}
		}

		// Token: 0x0400076D RID: 1901
		[SerializeField]
		[Header("References")]
		private List<TextMeshPro> GroupIdentifiers;

		// Token: 0x0400076E RID: 1902
		[Header("State")]
		private AutoPartnerView.ViewData Data;

		// Token: 0x020002DD RID: 733
		public class UpdateView : IncrementalViewSystemBase<AutoPartnerView.ViewData>
		{
			// Token: 0x0600084C RID: 2124 RVA: 0x00021ED0 File Offset: 0x000200D0
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600084F RID: 2127 RVA: 0x00021F8B File Offset: 0x0002018B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = AutoPartnerView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000850 RID: 2128 RVA: 0x00021FC0 File Offset: 0x000201C0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAutoPartner>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400076F RID: 1903
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000770 RID: 1904
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020002DE RID: 734
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000851 RID: 2129 RVA: 0x00022033 File Offset: 0x00020233
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CAutoPartner partner, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in partner, in linked_view);
				}

				// Token: 0x06000852 RID: 2130 RVA: 0x00022050 File Offset: 0x00020250
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000853 RID: 2131 RVA: 0x00022094 File Offset: 0x00020294
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_partner.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x06000854 RID: 2132 RVA: 0x00022116 File Offset: 0x00020316
				public void ScheduleTimeInitialize(AutoPartnerView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000855 RID: 2133 RVA: 0x00022130 File Offset: 0x00020330
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000771 RID: 1905
				public AutoPartnerView.UpdateView hostInstance;

				// Token: 0x04000772 RID: 1906
				private AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000773 RID: 1907
				[NativeDisableUnsafePtrRestriction]
				private unsafe AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000774 RID: 1908
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020002DF RID: 735
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000856 RID: 2134 RVA: 0x00022151 File Offset: 0x00020351
					public void ScheduleTimeInitialize(AutoPartnerView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_partner.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000857 RID: 2135 RVA: 0x00022188 File Offset: 0x00020388
					public AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new AutoPartnerView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_partner = this.forParameter_partner.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000775 RID: 1909
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000776 RID: 1910
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000777 RID: 1911
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CAutoPartner> forParameter_partner;

					// Token: 0x04000778 RID: 1912
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020002E0 RID: 736
					public struct Runtimes
					{
						// Token: 0x04000779 RID: 1913
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400077A RID: 1914
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400077B RID: 1915
						public LambdaParameterValueProvider_IComponentData<CAutoPartner>.Runtime runtime_partner;

						// Token: 0x0400077C RID: 1916
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x020002E1 RID: 737
		[MessagePackObject(false)]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<AutoPartnerView.ViewData>
		{
			// Token: 0x06000858 RID: 2136 RVA: 0x000221F9 File Offset: 0x000203F9
			public bool IsChangedFrom(AutoPartnerView.ViewData check)
			{
				return this.GroupID != check.GroupID;
			}

			// Token: 0x06000859 RID: 2137 RVA: 0x0002220C File Offset: 0x0002040C
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<AutoPartnerView>(false);
			}

			// Token: 0x0400077D RID: 1917
			[Key(0)]
			public int GroupID;
		}
	}
}
