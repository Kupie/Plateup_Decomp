using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005EC RID: 1516
	public class CharacterInputElement : LabelElement
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0004B312 File Offset: 0x00049512
		public override void UpdateFocus()
		{
			base.UpdateFocus();
			this.Selected.SetActive(this.HasFocus);
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x0004B32B File Offset: 0x0004952B
		public void RefreshDisplay()
		{
			this.Move(false, true);
			this.Selected.SetActive(this.HasFocus);
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x0004B348 File Offset: 0x00049548
		public void Move(bool back = false, bool just_refresh = false)
		{
			string text = this.Label.text;
			if (string.IsNullOrEmpty(text) || text.Length != 1)
			{
				this.SetIndex(0);
				return;
			}
			char c = text[0];
			int num = this.CharSet.IndexOf(c);
			if (num < 0)
			{
				num = 0;
			}
			if (!just_refresh)
			{
				num += (back ? (-1) : 1);
			}
			num = this.WrapIndex(num);
			this.SetIndex(num);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x0004B3B1 File Offset: 0x000495B1
		public void Clear()
		{
			this.SetIndex(0);
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0004B3BC File Offset: 0x000495BC
		public char Current
		{
			get
			{
				string text = this.Label.text;
				if (string.IsNullOrEmpty(text) || text.Length != 1)
				{
					this.SetIndex(0);
					return this.CharSet[0];
				}
				return text[0];
			}
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x0004B404 File Offset: 0x00049604
		private void SetIndex(int i)
		{
			if (i < 0)
			{
				i = 0;
			}
			if (i >= this.CharSet.Length)
			{
				i = this.CharSet.Length - 1;
			}
			this.Label.text = this.CharSet[i].ToString();
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x0004B454 File Offset: 0x00049654
		private int WrapIndex(int i)
		{
			int length = this.CharSet.Length;
			return (i % length + length) % length;
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x0004B474 File Offset: 0x00049674
		public override LabelElement SetSize(float width, float height)
		{
			return this;
		}

		// Token: 0x04000F86 RID: 3974
		public GameObject Selected;

		// Token: 0x04000F87 RID: 3975
		[Header("State")]
		private string CharSet = " abcdefghijklmnopqrstuvwxyz123456789";
	}
}
