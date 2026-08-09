using System;
using System.Runtime.InteropServices;
using Kitchen.Components;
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
	// Token: 0x02000477 RID: 1143
	[Serializable]
	public class SoundEventView : UpdatableObjectView<SoundEventView.ViewData>
	{
		// Token: 0x06000C9F RID: 3231 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Remove()
		{
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00039634 File Offset: 0x00037834
		protected override void UpdateData(SoundEventView.ViewData data)
		{
			IAudioAsset audioAsset;
			if (GameData.Main.ReferableObjects.Clips.TryGetValue(data.Event, out audioAsset))
			{
				this.Sound.Configure(SoundCategory.Effects, audioAsset.GetClip);
				this.Sound.Play();
				return;
			}
			this.MarkForDeletion = true;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00039684 File Offset: 0x00037884
		private void Update()
		{
			if (this.Sound.IsComplete || this.MarkForDeletion)
			{
				base.Remove();
			}
		}

		// Token: 0x04000BE0 RID: 3040
		[SerializeField]
		[Header("References")]
		private SingleSoundSource Sound;

		// Token: 0x04000BE1 RID: 3041
		[Header("State")]
		private bool MarkForDeletion;

		// Token: 0x02000478 RID: 1144
		public class UpdateItemView : IncrementalViewSystemBase<SoundEventView.ViewData>
		{
			// Token: 0x06000CA3 RID: 3235 RVA: 0x000396AC File Offset: 0x000378AC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000CA6 RID: 3238 RVA: 0x00039762 File Offset: 0x00037962
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SoundEventView.UpdateItemView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000CA7 RID: 3239 RVA: 0x00039798 File Offset: 0x00037998
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CSoundEvent>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000BE2 RID: 3042
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000BE3 RID: 3043
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000479 RID: 1145
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000CA8 RID: 3240 RVA: 0x0003980B File Offset: 0x00037A0B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CSoundEvent sound)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in sound);
				}

				// Token: 0x06000CA9 RID: 3241 RVA: 0x00039828 File Offset: 0x00037A28
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000CAA RID: 3242 RVA: 0x0003986C File Offset: 0x00037A6C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_sound.For(i));
					}
				}

				// Token: 0x06000CAB RID: 3243 RVA: 0x000398EE File Offset: 0x00037AEE
				public void ScheduleTimeInitialize(SoundEventView.UpdateItemView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000CAC RID: 3244 RVA: 0x00039908 File Offset: 0x00037B08
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000BE4 RID: 3044
				public SoundEventView.UpdateItemView hostInstance;

				// Token: 0x04000BE5 RID: 3045
				private SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000BE6 RID: 3046
				[NativeDisableUnsafePtrRestriction]
				private unsafe SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000BE7 RID: 3047
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200047A RID: 1146
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000CAD RID: 3245 RVA: 0x00039929 File Offset: 0x00037B29
					public void ScheduleTimeInitialize(SoundEventView.UpdateItemView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_sound.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000CAE RID: 3246 RVA: 0x00039960 File Offset: 0x00037B60
					public SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SoundEventView.UpdateItemView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_sound = this.forParameter_sound.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000BE8 RID: 3048
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000BE9 RID: 3049
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000BEA RID: 3050
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000BEB RID: 3051
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CSoundEvent> forParameter_sound;

					// Token: 0x0200047B RID: 1147
					public struct Runtimes
					{
						// Token: 0x04000BEC RID: 3052
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000BED RID: 3053
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000BEE RID: 3054
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000BEF RID: 3055
						public LambdaParameterValueProvider_IComponentData<CSoundEvent>.Runtime runtime_sound;
					}
				}
			}
		}

		// Token: 0x0200047C RID: 1148
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<SoundEventView.ViewData>
		{
			// Token: 0x06000CAF RID: 3247 RVA: 0x000399D1 File Offset: 0x00037BD1
			public bool IsChangedFrom(SoundEventView.ViewData check)
			{
				return this.Event != check.Event;
			}

			// Token: 0x04000BF0 RID: 3056
			[Key(0)]
			public SoundEvent Event;
		}
	}
}
