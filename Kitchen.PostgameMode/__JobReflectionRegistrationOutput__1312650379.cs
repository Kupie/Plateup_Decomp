using System;
using Kitchen;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000055 RID: 85
[DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__1312650379
{
	// Token: 0x060000D4 RID: 212 RVA: 0x00007180 File Offset: 0x00005380
	public static void CreateJobReflectionData()
	{
		try
		{
			JobChunkExtensions.EarlyJobInit<GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex2)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex3)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex4)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex4, typeof(NewsUIView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex5)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex5, typeof(CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
		try
		{
			JobChunkExtensions.EarlyJobInit<SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0>();
		}
		catch (Exception ex6)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex6, typeof(SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0));
		}
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x0000729C File Offset: 0x0000549C
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		EarlyInitHelpers.AddEarlyInitFunction(new EarlyInitHelpers.EarlyInitFunction(__JobReflectionRegistrationOutput__1312650379.CreateJobReflectionData));
	}
}
