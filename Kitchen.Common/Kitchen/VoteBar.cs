using System;
using Shapes;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200052A RID: 1322
	public class VoteBar : MonoBehaviour
	{
		// Token: 0x06000F9E RID: 3998 RVA: 0x00041A80 File Offset: 0x0003FC80
		public void SetValues(int v1, int v2, float progress)
		{
			if (v1 == this.Target1 && v2 == this.Target2 && Math.Abs(progress - this.LastProgress) < 0.01f)
			{
				return;
			}
			this.LastUpdateTime = Time.realtimeSinceStartup;
			this.Progress = 0.5f + progress * 0.5f;
			this.LastValue1 = this.Target1;
			this.LastValue2 = this.Target2;
			this.LastProgress = progress;
			this.Target1 = v1;
			this.Target2 = v2;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00041AFF File Offset: 0x0003FCFF
		public void SetColour1(Color c1)
		{
			this.Bar1.Color = c1;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00041B0D File Offset: 0x0003FD0D
		public void SetColour2(Color c2)
		{
			this.Bar2.Color = c2;
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00041B1C File Offset: 0x0003FD1C
		private void Update()
		{
			float num = (Time.realtimeSinceStartup - this.LastUpdateTime) / 1f;
			num = Mathf.Clamp01(num);
			float width = this.GetWidth(this.LastValue1, this.LastValue2);
			float width2 = this.GetWidth(this.LastValue2, this.LastValue1);
			this.Bar1.Width = width + this.BarCurve.Evaluate(num) * (this.GetWidth(this.Target1, this.Target2) - width);
			this.Bar2.Width = width2 + this.BarCurve.Evaluate(num) * (this.GetWidth(this.Target2, this.Target1) - width2);
			this.Text1.text = Mathf.CeilToInt((float)this.LastValue1 + this.TextCurve.Evaluate(num) * (float)(this.Target1 - this.LastValue1)).ToString();
			this.Text2.text = Mathf.CeilToInt((float)this.LastValue2 + this.TextCurve.Evaluate(num) * (float)(this.Target2 - this.LastValue2)).ToString();
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00041C3B File Offset: 0x0003FE3B
		private float GetWidth(int value, int other)
		{
			if (value == 0 && other == 0)
			{
				return 0f;
			}
			return Mathf.Clamp(this.MaxWidth * (float)value / (float)Mathf.Max(value, other) * this.Progress, 0f, this.MaxWidth);
		}

		// Token: 0x04000D39 RID: 3385
		public Rectangle Bar1;

		// Token: 0x04000D3A RID: 3386
		public Rectangle Bar2;

		// Token: 0x04000D3B RID: 3387
		public TextMeshPro Text1;

		// Token: 0x04000D3C RID: 3388
		public TextMeshPro Text2;

		// Token: 0x04000D3D RID: 3389
		public int Target1;

		// Token: 0x04000D3E RID: 3390
		public int Target2;

		// Token: 0x04000D3F RID: 3391
		public float Progress;

		// Token: 0x04000D40 RID: 3392
		public float LastUpdateTime;

		// Token: 0x04000D41 RID: 3393
		public float MaxWidth;

		// Token: 0x04000D42 RID: 3394
		public int LastValue1;

		// Token: 0x04000D43 RID: 3395
		public int LastValue2;

		// Token: 0x04000D44 RID: 3396
		public float LastProgress;

		// Token: 0x04000D45 RID: 3397
		public AnimationCurve BarCurve;

		// Token: 0x04000D46 RID: 3398
		public AnimationCurve TextCurve;
	}
}
