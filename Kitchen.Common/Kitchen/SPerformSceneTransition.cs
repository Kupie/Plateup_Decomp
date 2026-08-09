using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200032E RID: 814
	public struct SPerformSceneTransition : IComponentData
	{
		// Token: 0x040008B9 RID: 2233
		public SceneType NextScene;

		// Token: 0x040008BA RID: 2234
		public TransitionStage Stage;

		// Token: 0x040008BB RID: 2235
		public bool StageComplete;
	}
}
