using System;
using System.Runtime.CompilerServices;
using Kitchen.Components;
using MessagePack;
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
	// Token: 0x020002A1 RID: 673
	[Serializable]
	public class ApplianceProcessView : UpdatableObjectView<ApplianceProcessView.ViewData>
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x0001EF24 File Offset: 0x0001D124
		protected override void UpdateData(ApplianceProcessView.ViewData view_data)
		{
			if (this.Animator == null)
			{
				return;
			}
			this.Animator.SetInteger(ApplianceProcessView.Process, view_data.CurrentProcess);
			this.Animator.SetFloat(ApplianceProcessView.ProgressAnim, view_data.Progress);
			this.Animator.SetBool(ApplianceProcessView.IsBad, view_data.IsBad);
			this.Animator.SetBool(ApplianceProcessView.IsActive, view_data.IsActive);
			if (!view_data.IsGhost && this.Clip != null && this.Clip)
			{
				if (!this.Sound)
				{
					this.Sound = base.gameObject.AddComponent<SoundSource>();
					this.Sound.Configure(SoundCategory.Effects, this.Clip);
				}
				this.Sound.Toggle(this.PlayOnActive ? view_data.IsActive : (view_data.CurrentProcess != 0));
			}
		}

		// Token: 0x040006A9 RID: 1705
		[Header("Configuration")]
		[SerializeField]
		private bool PlayOnActive;

		// Token: 0x040006AA RID: 1706
		[SerializeField]
		[Header("References")]
		private Animator Animator;

		// Token: 0x040006AB RID: 1707
		[SerializeField]
		private AudioClip Clip;

		// Token: 0x040006AC RID: 1708
		[Header("State")]
		private SoundSource Sound;

		// Token: 0x040006AD RID: 1709
		private static readonly int Process = Animator.StringToHash("Process");

		// Token: 0x040006AE RID: 1710
		private static readonly int ProgressAnim = Animator.StringToHash("Progress");

		// Token: 0x040006AF RID: 1711
		private static readonly int IsBad = Animator.StringToHash("IsBad");

		// Token: 0x040006B0 RID: 1712
		private static readonly int IsActive = Animator.StringToHash("IsActive");

		// Token: 0x020002A2 RID: 674
		public class UpdateView : BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>
		{
			// Token: 0x1700002B RID: 43
			// (get) Token: 0x06000763 RID: 1891 RVA: 0x0001F055 File Offset: 0x0001D255
			protected override MessageType MessageType
			{
				get
				{
					return MessageType.SpecificViewUpdate;
				}
			}

			// Token: 0x06000764 RID: 1892 RVA: 0x0001F058 File Offset: 0x0001D258
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx)
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ApplianceProcessView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.bctx = bctx;
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities2 = base.Entities;
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities3 = base.Entities;
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3 = default(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery3 = this.<>PopulateNewViewUpdates_LambdaJob2_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate3 = (JobsUtility.JobCompilerEnabled ? ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3, entityQuery3, jobChunkRunWithoutJobSystemDelegate3);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities4 = base.Entities;
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4 = default(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery4 = this.<>PopulateNewViewUpdates_LambdaJob3_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate4 = (JobsUtility.JobCompilerEnabled ? ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob3_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4, entityQuery4, jobChunkRunWithoutJobSystemDelegate4);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob3_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities5 = base.Entities;
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5 = default(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery5 = this.<>PopulateNewViewUpdates_LambdaJob4_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate5 = (JobsUtility.JobCompilerEnabled ? ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob4_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5, entityQuery5, jobChunkRunWithoutJobSystemDelegate5);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob4_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities6 = base.Entities;
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6 = default(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery6 = this.<>PopulateNewViewUpdates_LambdaJob5_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate6 = (JobsUtility.JobCompilerEnabled ? ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob5_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6, entityQuery6, jobChunkRunWithoutJobSystemDelegate6);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob5_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities7 = base.Entities;
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob7 = default(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob7.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery7 = this.<>PopulateNewViewUpdates_LambdaJob6_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate7 = (JobsUtility.JobCompilerEnabled ? ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob6_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob7, entityQuery7, jobChunkRunWithoutJobSystemDelegate7);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob6_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob7.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000766 RID: 1894 RVA: 0x0001F4E0 File Offset: 0x0001D6E0
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ApplianceProcessView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = ApplianceProcessView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
				this.<>PopulateNewViewUpdates_LambdaJob2_entityQuery = ApplianceProcessView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob2_From(this);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob2");
				this.<>PopulateNewViewUpdates_LambdaJob3_entityQuery = ApplianceProcessView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob3_From(this);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob3_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob3");
				this.<>PopulateNewViewUpdates_LambdaJob4_entityQuery = ApplianceProcessView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob4_From(this);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob4_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob4");
				this.<>PopulateNewViewUpdates_LambdaJob5_entityQuery = ApplianceProcessView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob5_From(this);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob5_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob5");
				this.<>PopulateNewViewUpdates_LambdaJob6_entityQuery = ApplianceProcessView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob6_From(this);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem);
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob6_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob6");
			}

			// Token: 0x06000767 RID: 1895 RVA: 0x0001F698 File Offset: 0x0001D898
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CDisplayDuration>(),
					ComponentType.ReadOnly<CTakesDuration>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000768 RID: 1896 RVA: 0x0001F72C File Offset: 0x0001D92C
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CTakesDuration>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDisplayDuration>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000769 RID: 1897 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob2_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CApplyingProcess>()
				};
				entityQueryDesc.None = new ComponentType[]
				{
					ComponentType.ReadWrite<CTakesDuration>(),
					ComponentType.ReadWrite<CIsInactive>(),
					ComponentType.ReadWrite<CApplianceGhost>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600076A RID: 1898 RVA: 0x0001F89C File Offset: 0x0001DA9C
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob3_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CApplyingProcess>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CTakesDuration>() };
				entityQueryDesc.Any = new ComponentType[]
				{
					ComponentType.ReadWrite<CIsInactive>(),
					ComponentType.ReadWrite<CApplianceGhost>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600076B RID: 1899 RVA: 0x0001F978 File Offset: 0x0001DB78
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob4_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CApplyingProcess>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDisplayDuration>() };
				entityQueryDesc.Any = new ComponentType[]
				{
					ComponentType.ReadWrite<CIsInactive>(),
					ComponentType.ReadWrite<CApplianceGhost>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600076C RID: 1900 RVA: 0x0001FA54 File Offset: 0x0001DC54
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob5_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>()
				};
				entityQueryDesc.None = new ComponentType[]
				{
					ComponentType.ReadWrite<CTakesDuration>(),
					ComponentType.ReadWrite<CApplyingProcess>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600076D RID: 1901 RVA: 0x0001FAFC File Offset: 0x0001DCFC
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob6_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>()
				};
				entityQueryDesc.None = new ComponentType[]
				{
					ComponentType.ReadWrite<CDisplayDuration>(),
					ComponentType.ReadWrite<CApplyingProcess>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600076E RID: 1902 RVA: 0x0001FBA2 File Offset: 0x0001DDA2
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000608$BurstDirectCall()
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.Initialize();
			}

			// Token: 0x0600076F RID: 1903 RVA: 0x0001FBA9 File Offset: 0x0001DDA9
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_00000611$BurstDirectCall()
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.Initialize();
			}

			// Token: 0x06000770 RID: 1904 RVA: 0x0001FBB0 File Offset: 0x0001DDB0
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2_RunWithoutJobSystem_0000061A$BurstDirectCall()
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.Initialize();
			}

			// Token: 0x06000771 RID: 1905 RVA: 0x0001FBB7 File Offset: 0x0001DDB7
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3_RunWithoutJobSystem_00000623$BurstDirectCall()
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.Initialize();
			}

			// Token: 0x06000772 RID: 1906 RVA: 0x0001FBBE File Offset: 0x0001DDBE
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4_RunWithoutJobSystem_0000062C$BurstDirectCall()
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.Initialize();
			}

			// Token: 0x06000773 RID: 1907 RVA: 0x0001FBC5 File Offset: 0x0001DDC5
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5_RunWithoutJobSystem_00000635$BurstDirectCall()
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.Initialize();
			}

			// Token: 0x06000774 RID: 1908 RVA: 0x0001FBCC File Offset: 0x0001DDCC
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6_RunWithoutJobSystem_0000063E$BurstDirectCall()
			{
				ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.Initialize();
			}

			// Token: 0x040006B1 RID: 1713
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040006B2 RID: 1714
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x040006B3 RID: 1715
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

			// Token: 0x040006B4 RID: 1716
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

			// Token: 0x040006B5 RID: 1717
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob2_entityQuery;

			// Token: 0x040006B6 RID: 1718
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob2_profilerMarker;

			// Token: 0x040006B7 RID: 1719
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob3_entityQuery;

			// Token: 0x040006B8 RID: 1720
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob3_profilerMarker;

			// Token: 0x040006B9 RID: 1721
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob4_entityQuery;

			// Token: 0x040006BA RID: 1722
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob4_profilerMarker;

			// Token: 0x040006BB RID: 1723
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob5_entityQuery;

			// Token: 0x040006BC RID: 1724
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob5_profilerMarker;

			// Token: 0x040006BD RID: 1725
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob6_entityQuery;

			// Token: 0x040006BE RID: 1726
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob6_profilerMarker;

			// Token: 0x020002A4 RID: 676
			[BurstCompile]
			[DOTSCompilerGenerated]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600077D RID: 1917 RVA: 0x0001FC60 File Offset: 0x0001DE60
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CDisplayDuration display, in CTakesDuration duration)
				{
					ApplianceProcessView.ViewData viewData = new ApplianceProcessView.ViewData
					{
						CurrentProcess = 0,
						IsActive = !this._ComponentDataFromEntity_CIsInactive_0.HasComponent(entity),
						IsGhost = this._ComponentDataFromEntity_CApplianceGhost_1.HasComponent(entity)
					};
					if (duration.Active && duration.CurrentChange > 0f)
					{
						viewData.CurrentProcess = display.Process;
						viewData.IsBad = display.IsBad;
						viewData.Progress = 1f - duration.Remaining / duration.Total;
					}
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x0600077E RID: 1918 RVA: 0x0001FD11 File Offset: 0x0001DF11
				public void ReadFromDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x0600077F RID: 1919 RVA: 0x0001FD1F File Offset: 0x0001DF1F
				public void WriteToDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x06000780 RID: 1920 RVA: 0x0001FD30 File Offset: 0x0001DF30
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000781 RID: 1921 RVA: 0x0001FD74 File Offset: 0x0001DF74
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_display.For(i), runtimes.runtime_duration.For(i));
					}
				}

				// Token: 0x06000782 RID: 1922 RVA: 0x0001FE05 File Offset: 0x0001E005
				public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem, ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
					this._ComponentDataFromEntity_CApplianceGhost_1 = componentSystem.GetComponentDataFromEntity<CApplianceGhost>(true);
				}

				// Token: 0x06000783 RID: 1923 RVA: 0x0001FE37 File Offset: 0x0001E037
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06000784 RID: 1924 RVA: 0x0001FE40 File Offset: 0x0001E040
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040006C1 RID: 1729
				public BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx;

				// Token: 0x040006C2 RID: 1730
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

				// Token: 0x040006C3 RID: 1731
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CApplianceGhost> _ComponentDataFromEntity_CApplianceGhost_1;

				// Token: 0x040006C4 RID: 1732
				private ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040006C5 RID: 1733
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040006C6 RID: 1734
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040006C7 RID: 1735
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002A5 RID: 677
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000785 RID: 1925 RVA: 0x0001FE64 File Offset: 0x0001E064
					public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_display.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000786 RID: 1926 RVA: 0x0001FEB4 File Offset: 0x0001E0B4
					public ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_display = this.forParameter_display.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040006C8 RID: 1736
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040006C9 RID: 1737
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040006CA RID: 1738
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040006CB RID: 1739
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CDisplayDuration> forParameter_display;

					// Token: 0x040006CC RID: 1740
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

					// Token: 0x020002A6 RID: 678
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040006CD RID: 1741
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040006CE RID: 1742
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040006CF RID: 1743
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040006D0 RID: 1744
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CDisplayDuration>.Runtime runtime_display;

						// Token: 0x040006D1 RID: 1745
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
					}
				}

				// Token: 0x020002A7 RID: 679
				// (Invoke) Token: 0x06000788 RID: 1928
				public unsafe delegate void RunWithoutJobSystem_00000608$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002A8 RID: 680
				internal static class RunWithoutJobSystem_00000608$BurstDirectCall
				{
					// Token: 0x0600078B RID: 1931 RVA: 0x0001FF3A File Offset: 0x0001E13A
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.Pointer == 0)
						{
							ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.DeferredCompilation, methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.Pointer;
					}

					// Token: 0x0600078C RID: 1932 RVA: 0x0001FF68 File Offset: 0x0001E168
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x0600078D RID: 1933 RVA: 0x0001FF80 File Offset: 0x0001E180
					public unsafe static void Constructor()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x0600078E RID: 1934 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x0600078F RID: 1935 RVA: 0x0001FF91 File Offset: 0x0001E191
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000608$BurstDirectCall()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.Constructor();
					}

					// Token: 0x06000790 RID: 1936 RVA: 0x0001FF98 File Offset: 0x0001E198
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000608$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040006D2 RID: 1746
					private static IntPtr Pointer;

					// Token: 0x040006D3 RID: 1747
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002A9 RID: 681
			[NoAlias]
			[DOTSCompilerGenerated]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
			{
				// Token: 0x06000791 RID: 1937 RVA: 0x0001FFCC File Offset: 0x0001E1CC
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CTakesDuration duration)
				{
					ApplianceProcessView.ViewData viewData = new ApplianceProcessView.ViewData
					{
						CurrentProcess = 0,
						IsActive = !this._ComponentDataFromEntity_CIsInactive_0.HasComponent(entity),
						IsGhost = this._ComponentDataFromEntity_CApplianceGhost_1.HasComponent(entity)
					};
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x06000792 RID: 1938 RVA: 0x0002002E File Offset: 0x0001E22E
				public void ReadFromDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x06000793 RID: 1939 RVA: 0x0002003C File Offset: 0x0001E23C
				public void WriteToDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x06000794 RID: 1940 RVA: 0x0002004C File Offset: 0x0001E24C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000795 RID: 1941 RVA: 0x00020090 File Offset: 0x0001E290
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_duration.For(i));
					}
				}

				// Token: 0x06000796 RID: 1942 RVA: 0x00020112 File Offset: 0x0001E312
				public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem, ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
					this._ComponentDataFromEntity_CApplianceGhost_1 = componentSystem.GetComponentDataFromEntity<CApplianceGhost>(true);
				}

				// Token: 0x06000797 RID: 1943 RVA: 0x00020144 File Offset: 0x0001E344
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06000798 RID: 1944 RVA: 0x00020150 File Offset: 0x0001E350
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040006D4 RID: 1748
				public BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx;

				// Token: 0x040006D5 RID: 1749
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

				// Token: 0x040006D6 RID: 1750
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CApplianceGhost> _ComponentDataFromEntity_CApplianceGhost_1;

				// Token: 0x040006D7 RID: 1751
				private ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040006D8 RID: 1752
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040006D9 RID: 1753
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040006DA RID: 1754
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002AA RID: 682
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000799 RID: 1945 RVA: 0x00020171 File Offset: 0x0001E371
					public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600079A RID: 1946 RVA: 0x000201A8 File Offset: 0x0001E3A8
					public ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040006DB RID: 1755
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040006DC RID: 1756
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040006DD RID: 1757
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040006DE RID: 1758
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

					// Token: 0x020002AB RID: 683
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040006DF RID: 1759
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040006E0 RID: 1760
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040006E1 RID: 1761
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040006E2 RID: 1762
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
					}
				}

				// Token: 0x020002AC RID: 684
				// (Invoke) Token: 0x0600079C RID: 1948
				public unsafe delegate void RunWithoutJobSystem_00000611$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002AD RID: 685
				internal static class RunWithoutJobSystem_00000611$BurstDirectCall
				{
					// Token: 0x0600079F RID: 1951 RVA: 0x00020219 File Offset: 0x0001E419
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.Pointer == 0)
						{
							ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.DeferredCompilation, methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.Pointer;
					}

					// Token: 0x060007A0 RID: 1952 RVA: 0x00020248 File Offset: 0x0001E448
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060007A1 RID: 1953 RVA: 0x00020260 File Offset: 0x0001E460
					public unsafe static void Constructor()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060007A2 RID: 1954 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060007A3 RID: 1955 RVA: 0x00020271 File Offset: 0x0001E471
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000611$BurstDirectCall()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.Constructor();
					}

					// Token: 0x060007A4 RID: 1956 RVA: 0x00020278 File Offset: 0x0001E478
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000611$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040006E3 RID: 1763
					private static IntPtr Pointer;

					// Token: 0x040006E4 RID: 1764
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002AE RID: 686
			[BurstCompile]
			[NoAlias]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 : IJobChunk
			{
				// Token: 0x060007A5 RID: 1957 RVA: 0x000202AC File Offset: 0x0001E4AC
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CApplyingProcess ap)
				{
					ApplianceProcessView.ViewData viewData = new ApplianceProcessView.ViewData
					{
						CurrentProcess = 0,
						IsActive = true,
						IsGhost = false
					};
					viewData.CurrentProcess = ap.Process;
					viewData.IsBad = ap.IsBad;
					viewData.Progress = ap.Progress;
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x060007A6 RID: 1958 RVA: 0x0002031D File Offset: 0x0001E51D
				public void ReadFromDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060007A7 RID: 1959 RVA: 0x0002032B File Offset: 0x0001E52B
				public void WriteToDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060007A8 RID: 1960 RVA: 0x0002033C File Offset: 0x0001E53C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060007A9 RID: 1961 RVA: 0x00020380 File Offset: 0x0001E580
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_ap.For(i));
					}
				}

				// Token: 0x060007AA RID: 1962 RVA: 0x00020402 File Offset: 0x0001E602
				public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem, ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060007AB RID: 1963 RVA: 0x0002041A File Offset: 0x0001E61A
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060007AC RID: 1964 RVA: 0x00020424 File Offset: 0x0001E624
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 ptr = ref UnsafeUtility.AsRef<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040006E5 RID: 1765
				public BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx;

				// Token: 0x040006E6 RID: 1766
				private ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040006E7 RID: 1767
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040006E8 RID: 1768
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040006E9 RID: 1769
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002AF RID: 687
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060007AD RID: 1965 RVA: 0x00020445 File Offset: 0x0001E645
					public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_ap.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060007AE RID: 1966 RVA: 0x0002047C File Offset: 0x0001E67C
					public ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_ap = this.forParameter_ap.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040006EA RID: 1770
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040006EB RID: 1771
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040006EC RID: 1772
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040006ED RID: 1773
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplyingProcess> forParameter_ap;

					// Token: 0x020002B0 RID: 688
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040006EE RID: 1774
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040006EF RID: 1775
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040006F0 RID: 1776
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040006F1 RID: 1777
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CApplyingProcess>.Runtime runtime_ap;
					}
				}

				// Token: 0x020002B1 RID: 689
				// (Invoke) Token: 0x060007B0 RID: 1968
				public unsafe delegate void RunWithoutJobSystem_0000061A$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002B2 RID: 690
				internal static class RunWithoutJobSystem_0000061A$BurstDirectCall
				{
					// Token: 0x060007B3 RID: 1971 RVA: 0x000204ED File Offset: 0x0001E6ED
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.Pointer == 0)
						{
							ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.DeferredCompilation, methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.Pointer;
					}

					// Token: 0x060007B4 RID: 1972 RVA: 0x0002051C File Offset: 0x0001E71C
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060007B5 RID: 1973 RVA: 0x00020534 File Offset: 0x0001E734
					public unsafe static void Constructor()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060007B6 RID: 1974 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060007B7 RID: 1975 RVA: 0x00020545 File Offset: 0x0001E745
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_0000061A$BurstDirectCall()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.Constructor();
					}

					// Token: 0x060007B8 RID: 1976 RVA: 0x0002054C File Offset: 0x0001E74C
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000061A$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040006F2 RID: 1778
					private static IntPtr Pointer;

					// Token: 0x040006F3 RID: 1779
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002B3 RID: 691
			[NoAlias]
			[DOTSCompilerGenerated]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3 : IJobChunk
			{
				// Token: 0x060007B9 RID: 1977 RVA: 0x00020580 File Offset: 0x0001E780
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CApplyingProcess ap)
				{
					ApplianceProcessView.ViewData viewData = new ApplianceProcessView.ViewData
					{
						CurrentProcess = 0,
						IsActive = !this._ComponentDataFromEntity_CIsInactive_0.HasComponent(entity),
						IsGhost = this._ComponentDataFromEntity_CApplianceGhost_1.HasComponent(entity)
					};
					viewData.CurrentProcess = ap.Process;
					viewData.IsBad = ap.IsBad;
					viewData.Progress = ap.Progress;
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x060007BA RID: 1978 RVA: 0x0002060C File Offset: 0x0001E80C
				public void ReadFromDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060007BB RID: 1979 RVA: 0x0002061A File Offset: 0x0001E81A
				public void WriteToDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060007BC RID: 1980 RVA: 0x00020628 File Offset: 0x0001E828
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060007BD RID: 1981 RVA: 0x0002066C File Offset: 0x0001E86C
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_ap.For(i));
					}
				}

				// Token: 0x060007BE RID: 1982 RVA: 0x000206EE File Offset: 0x0001E8EE
				public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem, ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
					this._ComponentDataFromEntity_CApplianceGhost_1 = componentSystem.GetComponentDataFromEntity<CApplianceGhost>(true);
				}

				// Token: 0x060007BF RID: 1983 RVA: 0x00020720 File Offset: 0x0001E920
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060007C0 RID: 1984 RVA: 0x0002072C File Offset: 0x0001E92C
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3 ptr = ref UnsafeUtility.AsRef<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040006F4 RID: 1780
				public BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx;

				// Token: 0x040006F5 RID: 1781
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

				// Token: 0x040006F6 RID: 1782
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CApplianceGhost> _ComponentDataFromEntity_CApplianceGhost_1;

				// Token: 0x040006F7 RID: 1783
				private ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040006F8 RID: 1784
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040006F9 RID: 1785
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040006FA RID: 1786
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002B4 RID: 692
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060007C1 RID: 1985 RVA: 0x0002074D File Offset: 0x0001E94D
					public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_ap.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060007C2 RID: 1986 RVA: 0x00020784 File Offset: 0x0001E984
					public ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_ap = this.forParameter_ap.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040006FB RID: 1787
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040006FC RID: 1788
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040006FD RID: 1789
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040006FE RID: 1790
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplyingProcess> forParameter_ap;

					// Token: 0x020002B5 RID: 693
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040006FF RID: 1791
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000700 RID: 1792
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000701 RID: 1793
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000702 RID: 1794
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CApplyingProcess>.Runtime runtime_ap;
					}
				}

				// Token: 0x020002B6 RID: 694
				// (Invoke) Token: 0x060007C4 RID: 1988
				public unsafe delegate void RunWithoutJobSystem_00000623$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002B7 RID: 695
				internal static class RunWithoutJobSystem_00000623$BurstDirectCall
				{
					// Token: 0x060007C7 RID: 1991 RVA: 0x000207F5 File Offset: 0x0001E9F5
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.Pointer == 0)
						{
							ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.DeferredCompilation, methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.Pointer;
					}

					// Token: 0x060007C8 RID: 1992 RVA: 0x00020824 File Offset: 0x0001EA24
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060007C9 RID: 1993 RVA: 0x0002083C File Offset: 0x0001EA3C
					public unsafe static void Constructor()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060007CA RID: 1994 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060007CB RID: 1995 RVA: 0x0002084D File Offset: 0x0001EA4D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000623$BurstDirectCall()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.Constructor();
					}

					// Token: 0x060007CC RID: 1996 RVA: 0x00020854 File Offset: 0x0001EA54
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem_00000623$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000703 RID: 1795
					private static IntPtr Pointer;

					// Token: 0x04000704 RID: 1796
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002B8 RID: 696
			[BurstCompile]
			[NoAlias]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4 : IJobChunk
			{
				// Token: 0x060007CD RID: 1997 RVA: 0x00020888 File Offset: 0x0001EA88
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CApplyingProcess ap)
				{
					ApplianceProcessView.ViewData viewData = new ApplianceProcessView.ViewData
					{
						CurrentProcess = 0,
						IsActive = !this._ComponentDataFromEntity_CIsInactive_0.HasComponent(entity),
						IsGhost = this._ComponentDataFromEntity_CApplianceGhost_1.HasComponent(entity)
					};
					viewData.CurrentProcess = ap.Process;
					viewData.IsBad = ap.IsBad;
					viewData.Progress = ap.Progress;
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x060007CE RID: 1998 RVA: 0x00020914 File Offset: 0x0001EB14
				public void ReadFromDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060007CF RID: 1999 RVA: 0x00020922 File Offset: 0x0001EB22
				public void WriteToDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060007D0 RID: 2000 RVA: 0x00020930 File Offset: 0x0001EB30
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060007D1 RID: 2001 RVA: 0x00020974 File Offset: 0x0001EB74
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_ap.For(i));
					}
				}

				// Token: 0x060007D2 RID: 2002 RVA: 0x000209F6 File Offset: 0x0001EBF6
				public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem, ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
					this._ComponentDataFromEntity_CApplianceGhost_1 = componentSystem.GetComponentDataFromEntity<CApplianceGhost>(true);
				}

				// Token: 0x060007D3 RID: 2003 RVA: 0x00020A28 File Offset: 0x0001EC28
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060007D4 RID: 2004 RVA: 0x00020A34 File Offset: 0x0001EC34
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4 ptr = ref UnsafeUtility.AsRef<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000705 RID: 1797
				public BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx;

				// Token: 0x04000706 RID: 1798
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

				// Token: 0x04000707 RID: 1799
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CApplianceGhost> _ComponentDataFromEntity_CApplianceGhost_1;

				// Token: 0x04000708 RID: 1800
				private ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000709 RID: 1801
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400070A RID: 1802
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0400070B RID: 1803
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002B9 RID: 697
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060007D5 RID: 2005 RVA: 0x00020A55 File Offset: 0x0001EC55
					public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_ap.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060007D6 RID: 2006 RVA: 0x00020A8C File Offset: 0x0001EC8C
					public ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_ap = this.forParameter_ap.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400070C RID: 1804
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400070D RID: 1805
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400070E RID: 1806
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400070F RID: 1807
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CApplyingProcess> forParameter_ap;

					// Token: 0x020002BA RID: 698
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000710 RID: 1808
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000711 RID: 1809
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000712 RID: 1810
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000713 RID: 1811
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CApplyingProcess>.Runtime runtime_ap;
					}
				}

				// Token: 0x020002BB RID: 699
				// (Invoke) Token: 0x060007D8 RID: 2008
				public unsafe delegate void RunWithoutJobSystem_0000062C$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002BC RID: 700
				internal static class RunWithoutJobSystem_0000062C$BurstDirectCall
				{
					// Token: 0x060007DB RID: 2011 RVA: 0x00020AFD File Offset: 0x0001ECFD
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.Pointer == 0)
						{
							ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.DeferredCompilation, methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.Pointer;
					}

					// Token: 0x060007DC RID: 2012 RVA: 0x00020B2C File Offset: 0x0001ED2C
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060007DD RID: 2013 RVA: 0x00020B44 File Offset: 0x0001ED44
					public unsafe static void Constructor()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060007DE RID: 2014 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060007DF RID: 2015 RVA: 0x00020B55 File Offset: 0x0001ED55
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_0000062C$BurstDirectCall()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.Constructor();
					}

					// Token: 0x060007E0 RID: 2016 RVA: 0x00020B5C File Offset: 0x0001ED5C
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem_0000062C$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob4.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000714 RID: 1812
					private static IntPtr Pointer;

					// Token: 0x04000715 RID: 1813
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002BD RID: 701
			[DOTSCompilerGenerated]
			[NoAlias]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5 : IJobChunk
			{
				// Token: 0x060007E1 RID: 2017 RVA: 0x00020B90 File Offset: 0x0001ED90
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view)
				{
					ApplianceProcessView.ViewData viewData = new ApplianceProcessView.ViewData
					{
						CurrentProcess = 0,
						IsActive = !this._ComponentDataFromEntity_CIsInactive_0.HasComponent(entity),
						IsGhost = this._ComponentDataFromEntity_CApplianceGhost_1.HasComponent(entity)
					};
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x060007E2 RID: 2018 RVA: 0x00020BF2 File Offset: 0x0001EDF2
				public void ReadFromDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060007E3 RID: 2019 RVA: 0x00020C00 File Offset: 0x0001EE00
				public void WriteToDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060007E4 RID: 2020 RVA: 0x00020C10 File Offset: 0x0001EE10
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060007E5 RID: 2021 RVA: 0x00020C54 File Offset: 0x0001EE54
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060007E6 RID: 2022 RVA: 0x00020CC7 File Offset: 0x0001EEC7
				public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem, ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
					this._ComponentDataFromEntity_CApplianceGhost_1 = componentSystem.GetComponentDataFromEntity<CApplianceGhost>(true);
				}

				// Token: 0x060007E7 RID: 2023 RVA: 0x00020CF9 File Offset: 0x0001EEF9
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060007E8 RID: 2024 RVA: 0x00020D04 File Offset: 0x0001EF04
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5 ptr = ref UnsafeUtility.AsRef<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000716 RID: 1814
				public BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx;

				// Token: 0x04000717 RID: 1815
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

				// Token: 0x04000718 RID: 1816
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CApplianceGhost> _ComponentDataFromEntity_CApplianceGhost_1;

				// Token: 0x04000719 RID: 1817
				private ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400071A RID: 1818
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400071B RID: 1819
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0400071C RID: 1820
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002BE RID: 702
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060007E9 RID: 2025 RVA: 0x00020D25 File Offset: 0x0001EF25
					public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060007EA RID: 2026 RVA: 0x00020D50 File Offset: 0x0001EF50
					public ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400071D RID: 1821
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400071E RID: 1822
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400071F RID: 1823
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020002BF RID: 703
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000720 RID: 1824
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000721 RID: 1825
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000722 RID: 1826
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}

				// Token: 0x020002C0 RID: 704
				// (Invoke) Token: 0x060007EC RID: 2028
				public unsafe delegate void RunWithoutJobSystem_00000635$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002C1 RID: 705
				internal static class RunWithoutJobSystem_00000635$BurstDirectCall
				{
					// Token: 0x060007EF RID: 2031 RVA: 0x00020DAC File Offset: 0x0001EFAC
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.Pointer == 0)
						{
							ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.DeferredCompilation, methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.Pointer;
					}

					// Token: 0x060007F0 RID: 2032 RVA: 0x00020DD8 File Offset: 0x0001EFD8
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060007F1 RID: 2033 RVA: 0x00020DF0 File Offset: 0x0001EFF0
					public unsafe static void Constructor()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060007F2 RID: 2034 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060007F3 RID: 2035 RVA: 0x00020E01 File Offset: 0x0001F001
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000635$BurstDirectCall()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.Constructor();
					}

					// Token: 0x060007F4 RID: 2036 RVA: 0x00020E08 File Offset: 0x0001F008
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem_00000635$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob5.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000723 RID: 1827
					private static IntPtr Pointer;

					// Token: 0x04000724 RID: 1828
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002C2 RID: 706
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6 : IJobChunk
			{
				// Token: 0x060007F5 RID: 2037 RVA: 0x00020E3C File Offset: 0x0001F03C
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view)
				{
					ApplianceProcessView.ViewData viewData = new ApplianceProcessView.ViewData
					{
						CurrentProcess = 0,
						IsActive = !this._ComponentDataFromEntity_CIsInactive_0.HasComponent(entity),
						IsGhost = this._ComponentDataFromEntity_CApplianceGhost_1.HasComponent(entity)
					};
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x060007F6 RID: 2038 RVA: 0x00020E9E File Offset: 0x0001F09E
				public void ReadFromDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060007F7 RID: 2039 RVA: 0x00020EAC File Offset: 0x0001F0AC
				public void WriteToDisplayClass(ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060007F8 RID: 2040 RVA: 0x00020EBC File Offset: 0x0001F0BC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060007F9 RID: 2041 RVA: 0x00020F00 File Offset: 0x0001F100
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060007FA RID: 2042 RVA: 0x00020F73 File Offset: 0x0001F173
				public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem, ref ApplianceProcessView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
					this._ComponentDataFromEntity_CApplianceGhost_1 = componentSystem.GetComponentDataFromEntity<CApplianceGhost>(true);
				}

				// Token: 0x060007FB RID: 2043 RVA: 0x00020FA5 File Offset: 0x0001F1A5
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060007FC RID: 2044 RVA: 0x00020FB0 File Offset: 0x0001F1B0
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6 ptr = ref UnsafeUtility.AsRef<ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000725 RID: 1829
				public BurstIncrementalViewSystemBase<ApplianceProcessView.ViewData>.BurstContext bctx;

				// Token: 0x04000726 RID: 1830
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

				// Token: 0x04000727 RID: 1831
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CApplianceGhost> _ComponentDataFromEntity_CApplianceGhost_1;

				// Token: 0x04000728 RID: 1832
				private ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000729 RID: 1833
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400072A RID: 1834
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0400072B RID: 1835
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002C3 RID: 707
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060007FD RID: 2045 RVA: 0x00020FD1 File Offset: 0x0001F1D1
					public void ScheduleTimeInitialize(ApplianceProcessView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060007FE RID: 2046 RVA: 0x00020FFC File Offset: 0x0001F1FC
					public ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400072C RID: 1836
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400072D RID: 1837
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400072E RID: 1838
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020002C4 RID: 708
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x0400072F RID: 1839
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000730 RID: 1840
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000731 RID: 1841
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}

				// Token: 0x020002C5 RID: 709
				// (Invoke) Token: 0x06000800 RID: 2048
				public unsafe delegate void RunWithoutJobSystem_0000063E$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002C6 RID: 710
				internal static class RunWithoutJobSystem_0000063E$BurstDirectCall
				{
					// Token: 0x06000803 RID: 2051 RVA: 0x00021058 File Offset: 0x0001F258
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.Pointer == 0)
						{
							ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.DeferredCompilation, methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.Pointer;
					}

					// Token: 0x06000804 RID: 2052 RVA: 0x00021084 File Offset: 0x0001F284
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06000805 RID: 2053 RVA: 0x0002109C File Offset: 0x0001F29C
					public unsafe static void Constructor()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06000806 RID: 2054 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06000807 RID: 2055 RVA: 0x000210AD File Offset: 0x0001F2AD
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_0000063E$BurstDirectCall()
					{
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.Constructor();
					}

					// Token: 0x06000808 RID: 2056 RVA: 0x000210B4 File Offset: 0x0001F2B4
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem_0000063E$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceProcessView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob6.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000732 RID: 1842
					private static IntPtr Pointer;

					// Token: 0x04000733 RID: 1843
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020002C7 RID: 711
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceProcessView.ViewData>
		{
			// Token: 0x06000809 RID: 2057 RVA: 0x000210E7 File Offset: 0x0001F2E7
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ApplianceProcessView>(false);
			}

			// Token: 0x0600080A RID: 2058 RVA: 0x000210F0 File Offset: 0x0001F2F0
			public bool IsChangedFrom(ApplianceProcessView.ViewData check)
			{
				return this.CurrentProcess != check.CurrentProcess || this.IsBad != check.IsBad || Math.Abs(this.Progress - check.Progress) > 0.0001f || this.IsActive != check.IsActive || this.IsGhost != check.IsGhost;
			}

			// Token: 0x04000734 RID: 1844
			[Key(0)]
			public int CurrentProcess;

			// Token: 0x04000735 RID: 1845
			[Key(1)]
			public bool IsBad;

			// Token: 0x04000736 RID: 1846
			[Key(2)]
			public float Progress;

			// Token: 0x04000737 RID: 1847
			[Key(3)]
			public bool IsActive;

			// Token: 0x04000738 RID: 1848
			[Key(4)]
			public bool IsGhost;
		}
	}
}
