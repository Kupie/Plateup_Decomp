using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000506 RID: 1286
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
	public class StartTimerSystem : GenericSystemBase
	{
		// Token: 0x06000F1B RID: 3867 RVA: 0x000402D7 File Offset: 0x0003E4D7
		protected override void OnUpdate()
		{
			TimerSystems.FrameStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
