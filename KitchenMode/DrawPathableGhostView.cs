using System;
using System.Runtime.InteropServices;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000303 RID: 771
	[Serializable]
	public class DrawPathableGhostView : UpdatableObjectView<DrawPathableGhostView.ViewData>
	{
		// Token: 0x060008C7 RID: 2247 RVA: 0x00023EB8 File Offset: 0x000220B8
		protected override void UpdateData(DrawPathableGhostView.ViewData view_data)
		{
			if (view_data.IsEmptyAhead)
			{
				this.Customer.position = this.FarPosition.position;
			}
			else
			{
				this.Customer.position = this.NearPosition.position;
			}
			if (this.Renderers == null)
			{
				this.Renderers = this.Customer.GetComponentsInChildren<Renderer>();
			}
			foreach (Renderer renderer in this.Renderers)
			{
				renderer.enabled = view_data.IsCustomerVisible;
				renderer.sharedMaterial = (view_data.IsPathable ? this.PathableMaterial : this.NonPathableMaterial);
			}
		}

		// Token: 0x040007FC RID: 2044
		[Header("References")]
		[SerializeField]
		private Transform Customer;

		// Token: 0x040007FD RID: 2045
		[SerializeField]
		private Transform NearPosition;

		// Token: 0x040007FE RID: 2046
		[SerializeField]
		private Transform FarPosition;

		// Token: 0x040007FF RID: 2047
		[SerializeField]
		private Material PathableMaterial;

		// Token: 0x04000800 RID: 2048
		[SerializeField]
		private Material NonPathableMaterial;

		// Token: 0x04000801 RID: 2049
		[Header("State")]
		private Renderer[] Renderers;

		// Token: 0x02000304 RID: 772
		public class UpdateView : IncrementalViewSystemBase<DrawPathableGhostView.ViewData>
		{
			// Token: 0x060008C9 RID: 2249 RVA: 0x00023F5C File Offset: 0x0002215C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060008CC RID: 2252 RVA: 0x00024032 File Offset: 0x00022232
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = DrawPathableGhostView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060008CD RID: 2253 RVA: 0x00024068 File Offset: 0x00022268
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CLinkedView>() };
				entityQueryDesc.Any = new ComponentType[]
				{
					ComponentType.ReadWrite<CApplianceHostStand>(),
					ComponentType.ReadWrite<CApplianceRequiresPathable>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000802 RID: 2050
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000803 RID: 2051
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000305 RID: 773
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060008CE RID: 2254 RVA: 0x000240FE File Offset: 0x000222FE
				public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, in linked_view);
				}

				// Token: 0x060008CF RID: 2255 RVA: 0x00024114 File Offset: 0x00022314
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060008D0 RID: 2256 RVA: 0x00024158 File Offset: 0x00022358
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060008D1 RID: 2257 RVA: 0x000241BC File Offset: 0x000223BC
				public void ScheduleTimeInitialize(DrawPathableGhostView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060008D2 RID: 2258 RVA: 0x000241D4 File Offset: 0x000223D4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000804 RID: 2052
				public DrawPathableGhostView.UpdateView hostInstance;

				// Token: 0x04000805 RID: 2053
				private DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000806 RID: 2054
				[NativeDisableUnsafePtrRestriction]
				private unsafe DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000807 RID: 2055
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000306 RID: 774
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060008D3 RID: 2259 RVA: 0x000241F5 File Offset: 0x000223F5
					public void ScheduleTimeInitialize(DrawPathableGhostView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008D4 RID: 2260 RVA: 0x00024214 File Offset: 0x00022414
					public DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new DrawPathableGhostView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000808 RID: 2056
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000809 RID: 2057
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x02000307 RID: 775
					public struct Runtimes
					{
						// Token: 0x0400080A RID: 2058
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400080B RID: 2059
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x02000308 RID: 776
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<DrawPathableGhostView.ViewData>
		{
			// Token: 0x060008D5 RID: 2261 RVA: 0x00024259 File Offset: 0x00022459
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<DrawPathableGhostView>(false);
			}

			// Token: 0x060008D6 RID: 2262 RVA: 0x00024262 File Offset: 0x00022462
			public bool IsChangedFrom(DrawPathableGhostView.ViewData check)
			{
				return this.IsPathable != check.IsPathable || this.IsCustomerVisible != check.IsCustomerVisible || this.IsEmptyAhead != check.IsEmptyAhead;
			}

			// Token: 0x0400080C RID: 2060
			[Key(0)]
			public bool IsPathable;

			// Token: 0x0400080D RID: 2061
			[Key(1)]
			public bool IsCustomerVisible;

			// Token: 0x0400080E RID: 2062
			[Key(2)]
			public bool IsEmptyAhead;
		}
	}
}
