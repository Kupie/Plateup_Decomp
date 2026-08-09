using System;
using Kitchen;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000036 RID: 54
[DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__2349825711
{
	// Token: 0x060000A7 RID: 167 RVA: 0x00005168 File Offset: 0x00003368
	public static void CreateJobReflectionData()
	{
		try
		{
			JobChunkExtensions.EarlyJobInit<CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(CardPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex2)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex3)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex4)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex4, typeof(SetInteractionModeBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex5)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex5, typeof(CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>();
		}
		catch (Exception ex6)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex6, typeof(CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1));
		}
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00005284 File Offset: 0x00003484
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		EarlyInitHelpers.AddEarlyInitFunction(new EarlyInitHelpers.EarlyInitFunction(__JobReflectionRegistrationOutput__2349825711.CreateJobReflectionData));
	}
}
