using System;
using System.Collections.Generic;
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
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x020005C0 RID: 1472
	[Serializable]
	public class WeatherView : UpdatableObjectView<WeatherView.ViewData>
	{
		// Token: 0x0600119F RID: 4511 RVA: 0x00048D04 File Offset: 0x00046F04
		protected override void UpdateData(WeatherView.ViewData data)
		{
			this.ActiveEffect = null;
			Texture globalTexture = Shader.GetGlobalTexture(WeatherView.RoomLayout);
			this.HasLayoutTexture = globalTexture != null;
			foreach (WeatherView.WeatherLookup weatherLookup in this.WeatherLookups)
			{
				bool flag = weatherLookup.Mode == data.Weather;
				if (weatherLookup.Effect != null)
				{
					weatherLookup.Effect.gameObject.SetActive(flag && this.HasLayoutTexture);
				}
				if (weatherLookup.Sound != null)
				{
					weatherLookup.Sound.gameObject.SetActive(flag);
				}
				if (flag && this.HasLayoutTexture)
				{
					if (weatherLookup.Sound != null)
					{
						weatherLookup.Sound.TargetVolume = (float)(data.IsWeatherActive ? 1 : 0);
					}
					if (weatherLookup.Effect != null)
					{
						this.ActiveEffect = weatherLookup.Effect;
						weatherLookup.Effect.SetBool("Active", data.IsWeatherActive);
						try
						{
							weatherLookup.Effect.SetTexture("_RoomLayout", globalTexture);
						}
						catch (ArgumentNullException)
						{
							Debug.LogError("Failed to set layout texture");
						}
					}
				}
			}
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00048E5C File Offset: 0x0004705C
		private void Update()
		{
			if (this.ActiveEffect)
			{
				float globalFloat = Shader.GetGlobalFloat(WeatherView.NightFade);
				try
				{
					bool flag = Preferences.Get<bool>(Pref.AccessibilityWeatherVisible);
					this.ActiveEffect.gameObject.SetActive(this.HasLayoutTexture && flag);
					if (this.ActiveEffect.HasFloat(WeatherView.NightFade))
					{
						this.ActiveEffect.SetFloat(WeatherView.NightFade, globalFloat);
					}
				}
				catch (ArgumentNullException)
				{
				}
			}
		}

		// Token: 0x04000EE4 RID: 3812
		[Header("References")]
		[SerializeField]
		private List<WeatherView.WeatherLookup> WeatherLookups = new List<WeatherView.WeatherLookup>();

		// Token: 0x04000EE5 RID: 3813
		[Header("State")]
		private VisualEffect ActiveEffect;

		// Token: 0x04000EE6 RID: 3814
		private bool HasLayoutTexture;

		// Token: 0x04000EE7 RID: 3815
		private static readonly int RoomLayout = Shader.PropertyToID("_RoomLayout");

		// Token: 0x04000EE8 RID: 3816
		private static readonly int NightFade = Shader.PropertyToID("_NightFade");

		// Token: 0x020005C1 RID: 1473
		public class UpdateView : IncrementalViewSystemBase<WeatherView.ViewData>
		{
			// Token: 0x060011A3 RID: 4515 RVA: 0x00048F10 File Offset: 0x00047110
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060011A6 RID: 4518 RVA: 0x00048FD4 File Offset: 0x000471D4
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = WeatherView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060011A7 RID: 4519 RVA: 0x0004900C File Offset: 0x0004720C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SWeatherPrecipitation>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000EE9 RID: 3817
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000EEA RID: 3818
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020005C2 RID: 1474
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060011A8 RID: 4520 RVA: 0x0004907F File Offset: 0x0004727F
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref SWeatherPrecipitation type)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in type);
				}

				// Token: 0x060011A9 RID: 4521 RVA: 0x0004909C File Offset: 0x0004729C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060011AA RID: 4522 RVA: 0x000490E0 File Offset: 0x000472E0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_type.For(i));
					}
				}

				// Token: 0x060011AB RID: 4523 RVA: 0x00049162 File Offset: 0x00047362
				public void ScheduleTimeInitialize(WeatherView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060011AC RID: 4524 RVA: 0x0004917C File Offset: 0x0004737C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000EEB RID: 3819
				public WeatherView.UpdateView hostInstance;

				// Token: 0x04000EEC RID: 3820
				private WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000EED RID: 3821
				[NativeDisableUnsafePtrRestriction]
				private unsafe WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000EEE RID: 3822
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020005C3 RID: 1475
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060011AD RID: 4525 RVA: 0x0004919D File Offset: 0x0004739D
					public void ScheduleTimeInitialize(WeatherView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_type.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060011AE RID: 4526 RVA: 0x000491D4 File Offset: 0x000473D4
					public WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new WeatherView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_type = this.forParameter_type.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000EEF RID: 3823
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000EF0 RID: 3824
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000EF1 RID: 3825
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000EF2 RID: 3826
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<SWeatherPrecipitation> forParameter_type;

					// Token: 0x020005C4 RID: 1476
					public struct Runtimes
					{
						// Token: 0x04000EF3 RID: 3827
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000EF4 RID: 3828
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000EF5 RID: 3829
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000EF6 RID: 3830
						public LambdaParameterValueProvider_IComponentData<SWeatherPrecipitation>.Runtime runtime_type;
					}
				}
			}
		}

		// Token: 0x020005C5 RID: 1477
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<WeatherView.ViewData>
		{
			// Token: 0x060011AF RID: 4527 RVA: 0x00049245 File Offset: 0x00047445
			public bool IsChangedFrom(WeatherView.ViewData check)
			{
				return this.Weather != check.Weather || this.IsWeatherActive != check.IsWeatherActive;
			}

			// Token: 0x04000EF7 RID: 3831
			[Key(0)]
			public WeatherMode Weather;

			// Token: 0x04000EF8 RID: 3832
			[Key(1)]
			public bool IsWeatherActive;
		}

		// Token: 0x020005C6 RID: 1478
		[Serializable]
		public struct WeatherLookup
		{
			// Token: 0x04000EF9 RID: 3833
			public WeatherMode Mode;

			// Token: 0x04000EFA RID: 3834
			public VisualEffect Effect;

			// Token: 0x04000EFB RID: 3835
			public SoundSource Sound;
		}
	}
}
