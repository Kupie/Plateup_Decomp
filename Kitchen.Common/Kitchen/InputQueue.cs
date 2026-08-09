using System;
using System.Collections.Generic;
using Controllers;

namespace Kitchen
{
	// Token: 0x020003EF RID: 1007
	public class InputQueue
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00031C08 File Offset: 0x0002FE08
		private bool HasUpdates
		{
			get
			{
				return this.Queue.Count > 0;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00031C18 File Offset: 0x0002FE18
		private bool QueueOverLimit
		{
			get
			{
				return this.Queue.Count > 5;
			}
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00031C28 File Offset: 0x0002FE28
		public void ApplyUpdates()
		{
			if (!this.HasUpdates)
			{
				this.State = this.State.ApplyUpdatedState(this.State, false);
				this.Queue.Clear();
				return;
			}
			if (this.QueueOverLimit)
			{
				InputState inputState = InputState.Neutral;
				foreach (InputState inputState2 in this.Queue)
				{
					inputState = inputState.ApplyUpdatedState(inputState2, true);
				}
				this.State = this.State.ApplyUpdatedState(inputState, false);
				this.Queue.Clear();
				return;
			}
			this.State = this.State.ApplyUpdatedState(this.Queue.Dequeue(), false);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00031CF8 File Offset: 0x0002FEF8
		public void Enqueue(InputState update)
		{
			this.Queue.Enqueue(update);
		}

		// Token: 0x04000A33 RID: 2611
		private const int QueueAggregationLimit = 5;

		// Token: 0x04000A34 RID: 2612
		public InputState State;

		// Token: 0x04000A35 RID: 2613
		private Queue<InputState> Queue = new Queue<InputState>();
	}
}
