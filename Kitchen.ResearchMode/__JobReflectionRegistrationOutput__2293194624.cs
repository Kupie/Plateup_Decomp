using System;
using Kitchen;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000015 RID: 21
[DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__2293194624
{
	// Token: 0x0600003A RID: 58 RVA: 0x00002EB4 File Offset: 0x000010B4
	public static void CreateJobReflectionData()
	{
		try
		{
			JobChunkExtensions.EarlyJobInit<ResearchMovePlayersToStart.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(ResearchMovePlayersToStart.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex2)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(UpdateAcceptsResearch.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00002F20 File Offset: 0x00001120
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		EarlyInitHelpers.AddEarlyInitFunction(new EarlyInitHelpers.EarlyInitFunction(__JobReflectionRegistrationOutput__2293194624.CreateJobReflectionData));
	}
}
