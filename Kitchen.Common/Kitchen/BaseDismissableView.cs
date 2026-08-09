using System;
using System.Collections.Generic;
using Controllers;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200059B RID: 1435
	public abstract class BaseDismissableView<Tview, Tresp> : ResponsiveObjectView<Tview, Tresp> where Tview : IViewData where Tresp : IResponseData, IDismissableResponse, new()
	{
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x00047C6F File Offset: 0x00045E6F
		// (set) Token: 0x06001129 RID: 4393 RVA: 0x00047C77 File Offset: 0x00045E77
		public virtual bool IsComplete { get; set; }

		// Token: 0x0600112A RID: 4394 RVA: 0x00047C80 File Offset: 0x00045E80
		public override void Initialise()
		{
			base.Initialise();
			this.CreationTime = Time.realtimeSinceStartup;
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00047C94 File Offset: 0x00045E94
		public override bool HasStateUpdate(out IResponseData state)
		{
			state = null;
			if (this.IsComplete)
			{
				Tresp tresp = new Tresp();
				tresp.IsComplete = true;
				state = tresp;
			}
			return this.IsComplete;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x00047CD0 File Offset: 0x00045ED0
		protected void CheckForDismissal(List<PlayerInputData> inputs)
		{
			if (this.IsComplete)
			{
				return;
			}
			if (Time.realtimeSinceStartup - this.CreationTime > this.GracePeriod)
			{
				foreach (PlayerInputData playerInputData in inputs)
				{
					if (playerInputData.Input.State.MenuSelect == ButtonState.Pressed || playerInputData.Input.State.MenuCancel == ButtonState.Pressed || playerInputData.Input.State.MenuTrigger == ButtonState.Pressed || playerInputData.Input.State.InteractAction == ButtonState.Pressed || playerInputData.Input.State.GrabAction == ButtonState.Pressed)
					{
						this.IsComplete = true;
						break;
					}
				}
			}
		}

		// Token: 0x04000EB8 RID: 3768
		protected float CreationTime;

		// Token: 0x04000EB9 RID: 3769
		protected float GracePeriod = 2f;
	}
}
