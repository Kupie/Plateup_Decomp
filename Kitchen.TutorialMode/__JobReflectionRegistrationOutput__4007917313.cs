using System;
using Kitchen;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000040 RID: 64
[DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__4007917313
{
	// Token: 0x060000B9 RID: 185 RVA: 0x0000606C File Offset: 0x0000426C
	public static void CreateJobReflectionData()
	{
		try
		{
			JobChunkExtensions.EarlyJobInit<MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex2)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex3)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex4)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex4, typeof(TutorialBubbleView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00006130 File Offset: 0x00004330
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		EarlyInitHelpers.AddEarlyInitFunction(new EarlyInitHelpers.EarlyInitFunction(__JobReflectionRegistrationOutput__4007917313.CreateJobReflectionData));
	}
}
