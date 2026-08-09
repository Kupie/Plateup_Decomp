using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200064D RID: 1613
	[UpdateBefore(typeof(UpdateTakesDuration))]
	[UpdateInGroup(typeof(HighPriorityInteractionGroup))]
	public class InstantProcessToolCompleteDuration : InteractionSystem
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x00002827 File Offset: 0x00000A27
		protected override bool RequirePress
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x0004FF38 File Offset: 0x0004E138
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CToolUser>(data.Interactor, out this.Tool) && base.Has<CInstantProcessTool>(this.Tool.CurrentTool) && !base.Has<CInstantProcessToolOnCooldown>(this.Tool.CurrentTool) && (!base.Has<CRequiresActivation>(data.Target) || !base.Has<CIsInactive>(data.Target)) && base.Require<CTakesDuration>(data.Target, out this.Duration) && !this.Duration.IsLocked;
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0004FFC9 File Offset: 0x0004E1C9
		protected override void Perform(ref InteractionData data)
		{
			base.Set<CInstantlyCompleteDuration>(data.Target);
			base.Set<CInstantProcessToolOnCooldown>(this.Tool.CurrentTool);
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400123B RID: 4667
		private CTakesDuration Duration;

		// Token: 0x0400123C RID: 4668
		private CToolUser Tool;
	}
}
