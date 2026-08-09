using System;
using System.Collections.Generic;
using Kitchen.Components;
using Shapes;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200060E RID: 1550
	public class MoneyDisplayRow : LabelElement
	{
		// Token: 0x060012E3 RID: 4835 RVA: 0x0004D75B File Offset: 0x0004B95B
		public MoneyDisplayRow SetLine(bool active)
		{
			this.Divider.gameObject.SetActive(active);
			return this;
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0004D76F File Offset: 0x0004B96F
		public MoneyDisplayRow QueueAfter(MoneyDisplayRow row)
		{
			this.WaitingFor = row;
			return this;
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0004D779 File Offset: 0x0004B979
		public MoneyDisplayRow AddToSum(MoneyDisplayRow row)
		{
			if (this.SumUp == null)
			{
				this.SumUp = new List<MoneyDisplayRow>();
			}
			this.SumUp.Add(row);
			return this;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0004D79B File Offset: 0x0004B99B
		public void StartLerp()
		{
			this.WaitingFor = null;
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0004D7A4 File Offset: 0x0004B9A4
		public MoneyDisplayRow SetValue(int value)
		{
			this.Target = value;
			this.TotalInterpTime = (this.Interpolate ? Mathf.Log10((float)(value * 10)) : 0f);
			this.InterpTime = this.TotalInterpTime;
			this.HasFinished = false;
			return this;
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0004D7E0 File Offset: 0x0004B9E0
		public void FinishNow()
		{
			if (!this.SumUp.IsNullOrEmpty<MoneyDisplayRow>())
			{
				using (List<MoneyDisplayRow>.Enumerator enumerator = this.SumUp.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MoneyDisplayRow moneyDisplayRow = enumerator.Current;
						moneyDisplayRow.FinishNow();
					}
					return;
				}
			}
			this.InterpTime = 0f;
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0004D848 File Offset: 0x0004BA48
		public bool IsFinished()
		{
			if (!this.SumUp.IsNullOrEmpty<MoneyDisplayRow>())
			{
				using (List<MoneyDisplayRow>.Enumerator enumerator = this.SumUp.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.HasFinished)
						{
							return false;
						}
					}
				}
				return true;
			}
			return this.HasFinished;
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0004D8B8 File Offset: 0x0004BAB8
		private void Update()
		{
			if (!this.SumUp.IsNullOrEmpty<MoneyDisplayRow>())
			{
				int num = 0;
				foreach (MoneyDisplayRow moneyDisplayRow in this.SumUp)
				{
					num += moneyDisplayRow.Current;
				}
				this.Value.text = Mathf.RoundToInt((float)num).ToString();
				return;
			}
			if (this.InterpTime <= 0f)
			{
				if (!this.HasFinished)
				{
					this.Current = this.Target;
					this.HasFinished = true;
					this.Value.text = this.Target.ToString();
				}
				return;
			}
			if (this.WaitingFor != null && !this.WaitingFor.HasFinished)
			{
				return;
			}
			this.InterpTime -= Time.unscaledDeltaTime;
			float num2 = (float)(this.Target - this.Start);
			if (this.InterpolationCurve != null)
			{
				float num3 = (this.TotalInterpTime - this.InterpTime) / this.TotalInterpTime;
				int num4 = this.Target - this.Start;
				num2 = this.InterpolationCurve.Evaluate(num3) * (float)num4;
			}
			if (this.CoinsPerSound > 0 && this.Current > this.LastSoundPlayed + this.CoinsPerSound)
			{
				this.LastSoundPlayed = this.Current;
				this.PlaySound();
			}
			this.Current = Mathf.RoundToInt((float)this.Start + num2);
			this.Value.text = this.Current.ToString();
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0004DA54 File Offset: 0x0004BC54
		private void PlaySound()
		{
			if (this.Sources.Count == 0)
			{
				for (int i = 0; i < 5; i++)
				{
					SoundSource soundSource = new GameObject
					{
						transform = 
						{
							parent = base.transform
						}
					}.AddComponent<SoundSource>();
					soundSource.Configure(SoundCategory.Effects, this.Sound.Clip);
					soundSource.TransitionTime = 0f;
					this.Sound.Pitch += this.PitchShiftPerSound;
					soundSource.Pitch = this.Sound.Pitch;
					soundSource.ShouldLoop = false;
					this.Sources.Add(soundSource);
				}
			}
			if (this.Sound == null)
			{
				return;
			}
			this.Sound.Pitch += this.PitchShiftPerSound;
			foreach (SoundSource soundSource2 in this.Sources)
			{
				if (!soundSource2.IsPlaying)
				{
					soundSource2.Pitch = this.Sound.Pitch;
					soundSource2.Play();
					break;
				}
			}
		}

		// Token: 0x04001008 RID: 4104
		[Header("References")]
		[SerializeField]
		private SoundSource Sound;

		// Token: 0x04001009 RID: 4105
		[SerializeField]
		private Line Divider;

		// Token: 0x0400100A RID: 4106
		[Header("Configuration")]
		[SerializeField]
		protected TextMeshPro Value;

		// Token: 0x0400100B RID: 4107
		[Header("Configuration")]
		public bool Interpolate = true;

		// Token: 0x0400100C RID: 4108
		public int CoinsPerSound = 1;

		// Token: 0x0400100D RID: 4109
		public float PitchShiftPerSound = 0.001f;

		// Token: 0x0400100E RID: 4110
		public AnimationCurve InterpolationCurve;

		// Token: 0x0400100F RID: 4111
		[Header("State")]
		private int Target;

		// Token: 0x04001010 RID: 4112
		public int Current;

		// Token: 0x04001011 RID: 4113
		private int Start;

		// Token: 0x04001012 RID: 4114
		private float InterpTime;

		// Token: 0x04001013 RID: 4115
		private float TotalInterpTime;

		// Token: 0x04001014 RID: 4116
		private bool HasFinished;

		// Token: 0x04001015 RID: 4117
		private MoneyDisplayRow WaitingFor;

		// Token: 0x04001016 RID: 4118
		private List<MoneyDisplayRow> SumUp;

		// Token: 0x04001017 RID: 4119
		private int LastSoundPlayed;

		// Token: 0x04001018 RID: 4120
		private List<SoundSource> Sources = new List<SoundSource>();
	}
}
