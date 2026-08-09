using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200009C RID: 156
	[Serializable]
	public class CrateView : UpdatableObjectView<CrateView.ViewData>
	{
		// Token: 0x06000175 RID: 373 RVA: 0x000070F8 File Offset: 0x000052F8
		protected override void UpdateData(CrateView.ViewData data)
		{
			Appliance appliance;
			if (data.Prefab != 0 && GameData.Main.TryGet<Appliance>(data.Prefab, out appliance, false))
			{
				if (this.Container != null)
				{
					global::UnityEngine.Object.Destroy(this.Container);
				}
				if (appliance.IsNonCrated)
				{
					this.Crate.SetActive(false);
					this.Container = global::UnityEngine.Object.Instantiate<GameObject>(appliance.Prefab, base.transform, true);
					this.Container.transform.localPosition = Vector3.zero;
					this.Container.transform.localRotation = Quaternion.identity;
					this.Container.transform.localScale = Vector3.one;
					return;
				}
				this.Crate.SetActive(true);
				base.RegisterDisposable<Material>(this.IconRenderer.material).SetTexture(CrateView.Image, PrefabSnapshot.GetSnapshot(GameData.Main.GetPrefab(data.Prefab), false));
			}
		}

		// Token: 0x0400014A RID: 330
		[SerializeField]
		[Header("References")]
		private Renderer IconRenderer;

		// Token: 0x0400014B RID: 331
		[SerializeField]
		private GameObject Crate;

		// Token: 0x0400014C RID: 332
		[Header("State")]
		protected GameObject Container;

		// Token: 0x0400014D RID: 333
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x0200009D RID: 157
		public class UpdateView : IncrementalViewSystemBase<CrateView.ViewData>
		{
			// Token: 0x06000178 RID: 376 RVA: 0x00007204 File Offset: 0x00005404
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600017B RID: 379 RVA: 0x000072D2 File Offset: 0x000054D2
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CrateView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600017C RID: 380 RVA: 0x00007308 File Offset: 0x00005508
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCrate>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400014E RID: 334
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400014F RID: 335
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200009E RID: 158
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600017D RID: 381 RVA: 0x0000737B File Offset: 0x0000557B
				public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, in view);
				}

				// Token: 0x0600017E RID: 382 RVA: 0x00007390 File Offset: 0x00005590
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600017F RID: 383 RVA: 0x000073D4 File Offset: 0x000055D4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x06000180 RID: 384 RVA: 0x00007438 File Offset: 0x00005638
				public void ScheduleTimeInitialize(CrateView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000181 RID: 385 RVA: 0x00007450 File Offset: 0x00005650
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000150 RID: 336
				public CrateView.UpdateView hostInstance;

				// Token: 0x04000151 RID: 337
				private CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000152 RID: 338
				[NativeDisableUnsafePtrRestriction]
				private unsafe CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000153 RID: 339
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200009F RID: 159
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000182 RID: 386 RVA: 0x00007471 File Offset: 0x00005671
					public void ScheduleTimeInitialize(CrateView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000183 RID: 387 RVA: 0x00007490 File Offset: 0x00005690
					public CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CrateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000154 RID: 340
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000155 RID: 341
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x020000A0 RID: 160
					public struct Runtimes
					{
						// Token: 0x04000156 RID: 342
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000157 RID: 343
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x020000A1 RID: 161
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CrateView.ViewData>
		{
			// Token: 0x06000184 RID: 388 RVA: 0x000074D5 File Offset: 0x000056D5
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CrateView>(false);
			}

			// Token: 0x06000185 RID: 389 RVA: 0x000074DE File Offset: 0x000056DE
			public bool IsChangedFrom(CrateView.ViewData check)
			{
				return this.Prefab != check.Prefab;
			}

			// Token: 0x04000158 RID: 344
			[Key(0)]
			public int Prefab;
		}
	}
}
