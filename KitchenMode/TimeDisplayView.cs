using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using KitchenData;
using MessagePack;
using Shapes;
using TMPro;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005F1 RID: 1521
	[Serializable]
	public class TimeDisplayView : UpdatableObjectView<TimeDisplayView.ViewData>
	{
		// Token: 0x06001153 RID: 4435 RVA: 0x0004A4AC File Offset: 0x000486AC
		private void SetBar(float fraction)
		{
			float num = fraction * this.BarFullWidth;
			Transform transform = this.ProgressBar.transform;
			Vector3 localPosition = transform.localPosition;
			localPosition.x = this.BarFullX - (this.BarFullWidth - num) / 2f;
			transform.localPosition = localPosition;
			this.ProgressBar.Width = num;
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0004A504 File Offset: 0x00048704
		private void SetTicks(int day)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < day; i++)
			{
				stringBuilder.Append("<sprite name=\"tick_overlay\" tint=1>");
			}
			for (int j = day; j < ProgressionHelpers.FinalDay; j++)
			{
				stringBuilder.Append("<sprite name=\"tick_overlay\" tint=1 color=#00000000>");
			}
			this.Ticks.text = stringBuilder.ToString();
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0004A55C File Offset: 0x0004875C
		private void SetLine(int day)
		{
			float num = Mathf.Clamp01(((float)day - 0.5f) / 14f) * (2f * this.LineWidth) - this.LineWidth;
			this.LineBefore.End = new Vector3(num, 0f, 0f);
			this.LineAfter.Start = new Vector3(num, 0f, 0f);
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0004A5C8 File Offset: 0x000487C8
		private void SetupLine()
		{
			if (this.LastPackList.IsEquivalent(this.Data.Packs))
			{
				return;
			}
			this.LastPackList = this.Data.Packs;
			StringBuilder stringBuilder = new StringBuilder();
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 1; i <= ProgressionHelpers.FinalDay; i++)
			{
				UnlockLabel unlockLabel = UnlockLabel.None;
				foreach (int num in this.Data.Packs)
				{
					UnlockPack unlockPack;
					if (GameData.Main.TryGet<UnlockPack>(num, out unlockPack, false))
					{
						UnlockLabel label = unlockPack.GetLabel(hashSet, new UnlockRequest(i, 0));
						if (label != UnlockLabel.None)
						{
							unlockLabel = label;
						}
					}
				}
				string text;
				if (i == 10)
				{
					text = "<sprite name=\"decoration\">";
				}
				else
				{
					string text2;
					switch (unlockLabel)
					{
					case UnlockLabel.Standard:
						text2 = "<sprite name=\"star_small\">";
						break;
					case UnlockLabel.Franchise:
						text2 = "<sprite name=\"franchise_tier\">";
						break;
					case UnlockLabel.Theme:
						text2 = "<sprite name=\"franchise\">";
						break;
					case UnlockLabel.Heat:
						text2 = "<sprite name=\"heat\">";
						break;
					default:
						text2 = "<sprite name=\"circle\" tint=1>";
						break;
					}
					text = text2;
				}
				string text3 = text;
				stringBuilder.Append(text3);
			}
			this.Icons.text = stringBuilder.ToString();
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0004A708 File Offset: 0x00048908
		public override void Initialise()
		{
			base.Initialise();
			this.BarFullX = this.ProgressBar.transform.localPosition.x;
			this.BarFullWidth = this.ProgressBar.Width;
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0004A73C File Offset: 0x0004893C
		protected override void UpdateData(TimeDisplayView.ViewData view_data)
		{
			TimeDisplayView.ViewData data = this.Data;
			this.Data = view_data;
			this.SetupLine();
			bool flag = !Preferences.Get<bool>(Pref.AccessibilityEnableNightFade);
			RestaurantSetting restaurantSetting;
			if (GameData.Main.TryGet<RestaurantSetting>(view_data.Setting, out restaurantSetting, false))
			{
				flag |= restaurantSetting.AlwaysLight;
			}
			if (view_data.IsNight)
			{
				this.TimeDisplay.SetActive(false);
				this.DayDisplay.SetActive(true);
				int num = Mathf.Clamp(view_data.Day, 0, ProgressionHelpers.FinalDay);
				this.SetLine(num);
				this.SetTicks(num);
				Shader.SetGlobalFloat(TimeDisplayView.NightFade, 0f);
				Shader.SetGlobalFloat(TimeDisplayView.IsGameplay, 0f);
				return;
			}
			Shader.SetGlobalFloat(TimeDisplayView.IsGameplay, 1f);
			this.TimeDisplay.SetActive(true);
			this.DayDisplay.SetActive(false);
			if (view_data.IsPractice)
			{
				this.SetBar(1f);
				this.ProgressBar.Color = new Color(0.62f, 1f, 0.34f);
				float num2 = this.SmoothStep(0.4f, 0.9f, 0f);
				Shader.SetGlobalFloat(TimeDisplayView.NightFade, flag ? 0f : Mathf.Clamp01(num2));
			}
			else
			{
				this.SetBar(this.Data.IsNight ? 1f : this.Data.TimeOfDay);
				this.ProgressBar.Color = (this.Data.IsNight ? new Color(0.3372549f, 0.29411766f, 0.45882353f) : (new Color(1f, 0.8901961f, 0.45882353f) * Mathf.Pow(this.Brightness, 2f)));
				float num3 = this.SmoothStep(0.4f, 0.9f, view_data.TimeOfDay);
				Shader.SetGlobalFloat(TimeDisplayView.NightFade, flag ? 0f : Mathf.Clamp01(num3));
			}
			this.SetRushMarkerActive(0, view_data.TimeOfDay, view_data.MorningRush);
			this.SetRushMarkerActive(1, view_data.TimeOfDay, view_data.LunchRush);
			this.SetRushMarkerActive(2, view_data.TimeOfDay, view_data.DinnerRush);
			if (this.PrepTimeIcon != null)
			{
				if (view_data.PrepTime > 0f)
				{
					this.PrepTimeIcon.transform.localScale = new Vector3(view_data.PrepTime / 0.2f, 1f, 1f);
				}
				this.PrepTimeIcon.SetActive(view_data.PrepTime > 0f);
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0004A9BC File Offset: 0x00048BBC
		private void SetRushMarkerActive(int rush_index, float current_time, bool has_rush)
		{
			float num;
			switch (rush_index)
			{
			case 0:
				num = 0.2f;
				break;
			case 1:
				num = 0.5f;
				break;
			case 2:
				num = 0.8f;
				break;
			default:
				num = -1f;
				break;
			}
			float num2 = num;
			if (num2 < 0f)
			{
				return;
			}
			if (this.RushMarkers.Count >= rush_index)
			{
				this.RushMarkers[rush_index].gameObject.SetActive(has_rush);
				this.RushMarkers[rush_index].SetBool(TimeDisplayView.IsTriggered, current_time > num2 - 0.05f && current_time < num2 + 0.1f);
			}
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0004AA58 File Offset: 0x00048C58
		public override void Remove()
		{
			Shader.SetGlobalFloat(TimeDisplayView.NightFade, Mathf.Clamp01(0f));
			base.Remove();
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0004AA74 File Offset: 0x00048C74
		private float SmoothStep(float a, float b, float t)
		{
			t = Mathf.Clamp01((t - a) / (b - a));
			return t * t * (3f - 2f * t);
		}

		// Token: 0x040010E4 RID: 4324
		[SerializeField]
		[Header("Configuration")]
		private float LineWidth = 3.9f;

		// Token: 0x040010E5 RID: 4325
		[SerializeField]
		private float Brightness = 1.1f;

		// Token: 0x040010E6 RID: 4326
		[Header("References")]
		[SerializeField]
		private GameObject TimeDisplay;

		// Token: 0x040010E7 RID: 4327
		[SerializeField]
		private GameObject DayDisplay;

		// Token: 0x040010E8 RID: 4328
		[SerializeField]
		private List<Animator> RushMarkers = new List<Animator>();

		// Token: 0x040010E9 RID: 4329
		[SerializeField]
		private Rectangle ProgressBar;

		// Token: 0x040010EA RID: 4330
		[SerializeField]
		private TextMeshPro Icons;

		// Token: 0x040010EB RID: 4331
		[SerializeField]
		private GameObject PrepTimeIcon;

		// Token: 0x040010EC RID: 4332
		[SerializeField]
		private TextMeshPro Ticks;

		// Token: 0x040010ED RID: 4333
		[SerializeField]
		private Line LineBefore;

		// Token: 0x040010EE RID: 4334
		[SerializeField]
		private Line LineAfter;

		// Token: 0x040010EF RID: 4335
		[Header("State")]
		private TimeDisplayView.ViewData Data;

		// Token: 0x040010F0 RID: 4336
		private float BarFullX;

		// Token: 0x040010F1 RID: 4337
		private float BarFullWidth;

		// Token: 0x040010F2 RID: 4338
		private static readonly int NightFade = Shader.PropertyToID("_NightFade");

		// Token: 0x040010F3 RID: 4339
		private static readonly int IsTriggered = Animator.StringToHash("IsTriggered");

		// Token: 0x040010F4 RID: 4340
		private static readonly int IsGameplay = Shader.PropertyToID("_IsGameplay");

		// Token: 0x040010F5 RID: 4341
		private DataObjectList LastPackList;

		// Token: 0x020005F2 RID: 1522
		public class UpdateTimeDisplayView : BurstIncrementalViewSystemBase<TimeDisplayView.ViewData>
		{
			// Token: 0x0600115E RID: 4446 RVA: 0x0004AAED File Offset: 0x00048CED
			protected override void Initialise()
			{
				base.Initialise();
				this.CardPacks = base.GetEntityQuery(new ComponentType[] { typeof(CAddUnlockPack) });
				base.RequireSingletonForUpdate<SKitchenStatus>();
			}

			// Token: 0x0600115F RID: 4447 RVA: 0x0004AB24 File Offset: 0x00048D24
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<TimeDisplayView.ViewData>.BurstContext bctx)
			{
				TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.time = this._SingletonEntityQuery_STime_18.GetSingleton<STime>();
				CS$<>8__locals1.day = this._SingletonEntityQuery_SDay_19.GetSingleton<SDay>();
				CS$<>8__locals1.is_day = base.HasSingleton<SIsDayTime>();
				CS$<>8__locals1.is_practice = base.Has<SPracticeMode>();
				SGlobalStatusList orCreate = base.GetOrCreate<SGlobalStatusList>();
				CS$<>8__locals1.morning_rush = orCreate.Has(RestaurantStatus.MorningRush);
				CS$<>8__locals1.lunch_rush = orCreate.Has(RestaurantStatus.LunchRush);
				CS$<>8__locals1.dinner_rush = orCreate.Has(RestaurantStatus.DinnerRush);
				CS$<>8__locals1.prep_time = base.GetOrDefault<SPrepTime>();
				base.Require<CSetting>(base.GetEntity<SLayout>(), out CS$<>8__locals1.setting);
				NativeArray<CAddUnlockPack> nativeArray = this.CardPacks.ToComponentDataArray<CAddUnlockPack>(Allocator.Temp);
				CS$<>8__locals1.packs = default(DataObjectList);
				foreach (CAddUnlockPack caddUnlockPack in nativeArray)
				{
					CS$<>8__locals1.packs.Add(caddUnlockPack.PackID);
				}
				ForEachLambdaJobDescription entities = base.Entities;
				TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06001161 RID: 4449 RVA: 0x0004AD50 File Offset: 0x00048F50
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = TimeDisplayView.UpdateTimeDisplayView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this._SingletonEntityQuery_STime_18 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<STime>() });
				this._SingletonEntityQuery_SDay_19 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
			}

			// Token: 0x06001162 RID: 4450 RVA: 0x0004ADEC File Offset: 0x00048FEC
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CTimeDisplay>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06001163 RID: 4451 RVA: 0x0004AE5F File Offset: 0x0004905F
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000DFF$BurstDirectCall()
			{
				TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.Initialize();
			}

			// Token: 0x040010F6 RID: 4342
			public EntityQuery CardPacks;

			// Token: 0x040010F7 RID: 4343
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040010F8 RID: 4344
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x040010F9 RID: 4345
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_STime_18;

			// Token: 0x040010FA RID: 4346
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SDay_19;

			// Token: 0x020005F4 RID: 1524
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06001166 RID: 4454 RVA: 0x0004AE7C File Offset: 0x0004907C
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CTimeDisplay time_display)
				{
					this.bctx.ProposeUpdate(linked_view, new TimeDisplayView.ViewData
					{
						TimeOfDay = this.time.TimeOfDay,
						IsNight = !this.is_day,
						Day = this.day.Day,
						IsPractice = this.is_practice,
						MorningRush = this.morning_rush,
						LunchRush = this.lunch_rush,
						DinnerRush = this.dinner_rush,
						PrepTime = this.prep_time.PrepTime,
						Setting = this.setting.RestaurantSetting,
						Packs = this.packs
					}, 0);
				}

				// Token: 0x06001167 RID: 4455 RVA: 0x0004AF44 File Offset: 0x00049144
				public void ReadFromDisplayClass(ref TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.time = displayClass.time;
					this.is_day = displayClass.is_day;
					this.day = displayClass.day;
					this.is_practice = displayClass.is_practice;
					this.morning_rush = displayClass.morning_rush;
					this.lunch_rush = displayClass.lunch_rush;
					this.dinner_rush = displayClass.dinner_rush;
					this.prep_time = displayClass.prep_time;
					this.setting = displayClass.setting;
					this.packs = displayClass.packs;
				}

				// Token: 0x06001168 RID: 4456 RVA: 0x0004AFD8 File Offset: 0x000491D8
				public void WriteToDisplayClass(ref TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.time = this.time;
					displayClass.is_day = this.is_day;
					displayClass.day = this.day;
					displayClass.is_practice = this.is_practice;
					displayClass.morning_rush = this.morning_rush;
					displayClass.lunch_rush = this.lunch_rush;
					displayClass.dinner_rush = this.dinner_rush;
					displayClass.prep_time = this.prep_time;
					displayClass.setting = this.setting;
					displayClass.packs = this.packs;
				}

				// Token: 0x06001169 RID: 4457 RVA: 0x0004B06C File Offset: 0x0004926C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600116A RID: 4458 RVA: 0x0004B0B0 File Offset: 0x000492B0
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CTimeDisplay ctimeDisplay = runtimes.runtime_time_display.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in ctimeDisplay);
					}
				}

				// Token: 0x0600116B RID: 4459 RVA: 0x0004B13A File Offset: 0x0004933A
				public void ScheduleTimeInitialize(TimeDisplayView.UpdateTimeDisplayView componentSystem, ref TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600116C RID: 4460 RVA: 0x0004B152 File Offset: 0x00049352
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x0600116D RID: 4461 RVA: 0x0004B15C File Offset: 0x0004935C
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04001106 RID: 4358
				public BurstIncrementalViewSystemBase<TimeDisplayView.ViewData>.BurstContext bctx;

				// Token: 0x04001107 RID: 4359
				public STime time;

				// Token: 0x04001108 RID: 4360
				public bool is_day;

				// Token: 0x04001109 RID: 4361
				public SDay day;

				// Token: 0x0400110A RID: 4362
				public bool is_practice;

				// Token: 0x0400110B RID: 4363
				public bool morning_rush;

				// Token: 0x0400110C RID: 4364
				public bool lunch_rush;

				// Token: 0x0400110D RID: 4365
				public bool dinner_rush;

				// Token: 0x0400110E RID: 4366
				public SPrepTime prep_time;

				// Token: 0x0400110F RID: 4367
				public CSetting setting;

				// Token: 0x04001110 RID: 4368
				public DataObjectList packs;

				// Token: 0x04001111 RID: 4369
				private TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04001112 RID: 4370
				[NativeDisableUnsafePtrRestriction]
				private unsafe TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04001113 RID: 4371
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04001114 RID: 4372
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020005F5 RID: 1525
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600116E RID: 4462 RVA: 0x0004B17D File Offset: 0x0004937D
					public void ScheduleTimeInitialize(TimeDisplayView.UpdateTimeDisplayView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_time_display.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600116F RID: 4463 RVA: 0x0004B1B4 File Offset: 0x000493B4
					public TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_time_display = this.forParameter_time_display.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04001115 RID: 4373
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04001116 RID: 4374
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04001117 RID: 4375
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04001118 RID: 4376
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CTimeDisplay> forParameter_time_display;

					// Token: 0x020005F6 RID: 1526
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04001119 RID: 4377
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400111A RID: 4378
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400111B RID: 4379
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400111C RID: 4380
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData_Tag<CTimeDisplay>.Runtime runtime_time_display;
					}
				}

				// Token: 0x020005F7 RID: 1527
				// (Invoke) Token: 0x06001171 RID: 4465
				public unsafe delegate void RunWithoutJobSystem_00000DFF$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020005F8 RID: 1528
				internal static class RunWithoutJobSystem_00000DFF$BurstDirectCall
				{
					// Token: 0x06001174 RID: 4468 RVA: 0x0004B225 File Offset: 0x00049425
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.Pointer == 0)
						{
							TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.DeferredCompilation, methodof(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.Pointer;
					}

					// Token: 0x06001175 RID: 4469 RVA: 0x0004B254 File Offset: 0x00049454
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06001176 RID: 4470 RVA: 0x0004B26C File Offset: 0x0004946C
					public unsafe static void Constructor()
					{
						TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06001177 RID: 4471 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06001178 RID: 4472 RVA: 0x0004B27D File Offset: 0x0004947D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000DFF$BurstDirectCall()
					{
						TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.Constructor();
					}

					// Token: 0x06001179 RID: 4473 RVA: 0x0004B284 File Offset: 0x00049484
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DFF$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						TimeDisplayView.UpdateTimeDisplayView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x0400111D RID: 4381
					private static IntPtr Pointer;

					// Token: 0x0400111E RID: 4382
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020005F9 RID: 1529
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<TimeDisplayView.ViewData>
		{
			// Token: 0x0600117A RID: 4474 RVA: 0x0004B2B8 File Offset: 0x000494B8
			public bool IsChangedFrom(TimeDisplayView.ViewData check)
			{
				return this.TimeOfDay != check.TimeOfDay || this.IsNight != check.IsNight || this.Day != check.Day || this.IsPractice != check.IsPractice || this.MorningRush != check.MorningRush || this.LunchRush != check.LunchRush || this.DinnerRush != check.DinnerRush || this.PrepTime != check.PrepTime || this.Setting != check.Setting || this.Packs.IsEquivalent(check.Packs);
			}

			// Token: 0x0400111F RID: 4383
			[Key(0)]
			public float TimeOfDay;

			// Token: 0x04001120 RID: 4384
			[Key(1)]
			public bool IsNight;

			// Token: 0x04001121 RID: 4385
			[Key(2)]
			public int Day;

			// Token: 0x04001122 RID: 4386
			[Key(3)]
			public bool IsPractice;

			// Token: 0x04001123 RID: 4387
			[Key(4)]
			public bool MorningRush;

			// Token: 0x04001124 RID: 4388
			[Key(5)]
			public bool LunchRush;

			// Token: 0x04001125 RID: 4389
			[Key(6)]
			public bool DinnerRush;

			// Token: 0x04001126 RID: 4390
			[Key(7)]
			public float PrepTime;

			// Token: 0x04001127 RID: 4391
			[Key(8)]
			public int Setting;

			// Token: 0x04001128 RID: 4392
			[Key(9)]
			public DataObjectList Packs;
		}
	}
}
