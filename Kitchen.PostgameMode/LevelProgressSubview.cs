using System;
using KitchenData;
using Shapes;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000049 RID: 73
	public class LevelProgressSubview : MonoBehaviour, INewsItemSubview
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00006B44 File Offset: 0x00004D44
		public void SetChange(CExpChange change, bool force = false)
		{
			if (this.HasStarted && !force)
			{
				return;
			}
			this.HasStarted = true;
			this.FullLevelUps = change.New.Level - change.Old.Level;
			this.StartExp = change.Old.GetProgressPercent();
			this.EndExp = change.New.GetProgressPercent();
			this.FinalLevel = change.New.Level;
			this.CurrentFillAmount = this.StartExp;
			this.UpdateFill(true);
			this.UpdateText();
			this.SetState(LevelProgressSubview.State.Waiting, Mathf.Clamp01(this.CurrentFillAmount + 0.1f));
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00006BE5 File Offset: 0x00004DE5
		private void Awake()
		{
			this.CurrentCurve = this.FillCurve;
			this.LineLength = this.ProgressLine.End.x;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00006C0C File Offset: 0x00004E0C
		public void Update()
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			this.AnimationProgress += unscaledDeltaTime * this.AnimationSpeed;
			this.CurrentFillAmount = this.CurrentCurve.Evaluate(this.AnimationProgress) * (this.TargetBar - this.PreviousBar) + this.PreviousBar;
			if (this.AnimationProgress >= 1f)
			{
				switch (this.CurrentState)
				{
				case LevelProgressSubview.State.Filling:
					this.LoopComplete();
					break;
				case LevelProgressSubview.State.FillingPartially:
					this.PartialFillComplete();
					break;
				case LevelProgressSubview.State.Emptying:
					this.EmptyComplete();
					break;
				case LevelProgressSubview.State.Waiting:
					this.WaitComplete();
					break;
				}
			}
			this.UpdateFill(true);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006CB8 File Offset: 0x00004EB8
		private void SetState(LevelProgressSubview.State state, float target)
		{
			this.CurrentState = state;
			AnimationCurve animationCurve;
			switch (state)
			{
			case LevelProgressSubview.State.Filling:
				animationCurve = this.FillCurve;
				break;
			case LevelProgressSubview.State.FillingPartially:
				animationCurve = this.FillPartialCurve;
				break;
			case LevelProgressSubview.State.Emptying:
				animationCurve = this.EmptyCurve;
				break;
			case LevelProgressSubview.State.Waiting:
				animationCurve = this.WaitingCurve;
				break;
			default:
				animationCurve = this.FillCurve;
				break;
			}
			this.CurrentCurve = animationCurve;
			float num;
			switch (state)
			{
			case LevelProgressSubview.State.Filling:
				num = 0.5f;
				break;
			case LevelProgressSubview.State.FillingPartially:
				num = 0.25f / ((Math.Abs(target - this.CurrentFillAmount) < 0.01f) ? 1f : (target - this.CurrentFillAmount));
				break;
			case LevelProgressSubview.State.Emptying:
				num = 1.5f;
				break;
			case LevelProgressSubview.State.Waiting:
				num = 0.5f;
				break;
			default:
				num = 1f;
				break;
			}
			this.AnimationSpeed = num;
			this.PreviousBar = this.CurrentFillAmount;
			this.TargetBar = target;
			this.AnimationProgress = 0f;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00006DA4 File Offset: 0x00004FA4
		private void UpdateText()
		{
			int num = this.FinalLevel - this.FullLevelUps;
			this.Text.text = GameData.Main.GlobalLocalisation["LEVEL", new object[] { num + 1 }];
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00006DEF File Offset: 0x00004FEF
		private void UpdateFill(bool jump = true)
		{
			this.CurrentFillAmount = Mathf.Clamp01(this.CurrentFillAmount);
			this.ProgressLine.End = new Vector3(this.LineLength * this.CurrentFillAmount, 0f, 0f);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00006E29 File Offset: 0x00005029
		private void PartialFillComplete()
		{
			this.SetState(LevelProgressSubview.State.None, this.CurrentFillAmount);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006E38 File Offset: 0x00005038
		private void WaitComplete()
		{
			if (this.FullLevelUps > 0)
			{
				this.SetState(LevelProgressSubview.State.Filling, 1f);
				return;
			}
			this.SetState(LevelProgressSubview.State.FillingPartially, this.EndExp);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00006E38 File Offset: 0x00005038
		private void EmptyComplete()
		{
			if (this.FullLevelUps > 0)
			{
				this.SetState(LevelProgressSubview.State.Filling, 1f);
				return;
			}
			this.SetState(LevelProgressSubview.State.FillingPartially, this.EndExp);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00006E5D File Offset: 0x0000505D
		private void LoopComplete()
		{
			this.FullLevelUps--;
			this.UpdateText();
			this.SetState(LevelProgressSubview.State.Emptying, 0f);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004EB3 File Offset: 0x000030B3
		public void SetItem(int id)
		{
		}

		// Token: 0x040000CD RID: 205
		public TextMeshPro Text;

		// Token: 0x040000CE RID: 206
		public Line ProgressLine;

		// Token: 0x040000CF RID: 207
		public AnimationCurve FillPartialCurve;

		// Token: 0x040000D0 RID: 208
		public AnimationCurve EmptyCurve;

		// Token: 0x040000D1 RID: 209
		public AnimationCurve FillCurve;

		// Token: 0x040000D2 RID: 210
		public AnimationCurve WaitingCurve;

		// Token: 0x040000D3 RID: 211
		private AnimationCurve CurrentCurve;

		// Token: 0x040000D4 RID: 212
		private float CurrentFillAmount;

		// Token: 0x040000D5 RID: 213
		private float LineLength;

		// Token: 0x040000D6 RID: 214
		private int FullLevelUps;

		// Token: 0x040000D7 RID: 215
		private float StartExp;

		// Token: 0x040000D8 RID: 216
		private float EndExp;

		// Token: 0x040000D9 RID: 217
		private int FinalLevel;

		// Token: 0x040000DA RID: 218
		private float AnimationSpeed;

		// Token: 0x040000DB RID: 219
		private float AnimationProgress;

		// Token: 0x040000DC RID: 220
		private float PreviousBar;

		// Token: 0x040000DD RID: 221
		private float TargetBar;

		// Token: 0x040000DE RID: 222
		private LevelProgressSubview.State CurrentState;

		// Token: 0x040000DF RID: 223
		private bool HasStarted;

		// Token: 0x0200004A RID: 74
		private enum State
		{
			// Token: 0x040000E1 RID: 225
			None,
			// Token: 0x040000E2 RID: 226
			Filling,
			// Token: 0x040000E3 RID: 227
			FillingPartially,
			// Token: 0x040000E4 RID: 228
			Emptying,
			// Token: 0x040000E5 RID: 229
			Waiting
		}
	}
}
