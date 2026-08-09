using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000507 RID: 1287
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
	public class EndTimerSystem : GenericSystemBase
	{
		// Token: 0x06000F1E RID: 3870 RVA: 0x000402E3 File Offset: 0x0003E4E3
		protected override void OnUpdate()
		{
			TimerSystems.FrameTime = (global::UnityEngine.Time.realtimeSinceStartup - TimerSystems.FrameStartTime) * 0.75f + TimerSystems.FrameTime * 0.25f;
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
