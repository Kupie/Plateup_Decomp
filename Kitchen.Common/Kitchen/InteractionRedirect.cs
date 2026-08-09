using System;
using Controllers;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000162 RID: 354
	public class InteractionRedirect : IModule
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x00011A03 File Offset: 0x0000FC03
		public InteractionRedirect(Func<InputState, bool> handler, Action clear, Bounds bounds)
		{
			this.Handler = handler;
			this.Clear = clear;
			this.BoundingBox = bounds;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00011A20 File Offset: 0x0000FC20
		public bool HandleInteraction(InputState state)
		{
			return this.Handler(state);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00011A2E File Offset: 0x0000FC2E
		public void Destroy()
		{
			this.Clear();
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00011A3B File Offset: 0x0000FC3B
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00011A43 File Offset: 0x0000FC43
		public Vector2 Position { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00011A4C File Offset: 0x0000FC4C
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00011A54 File Offset: 0x0000FC54
		public Bounds BoundingBox { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x000031ED File Offset: 0x000013ED
		public bool IsSelectable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x000034D0 File Offset: 0x000016D0
		public void GainFocus()
		{
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000034D0 File Offset: 0x000016D0
		public void LoseFocus()
		{
		}

		// Token: 0x040003C9 RID: 969
		private readonly Func<InputState, bool> Handler;

		// Token: 0x040003CA RID: 970
		private readonly Action Clear;
	}
}
