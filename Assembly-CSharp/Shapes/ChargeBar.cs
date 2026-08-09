using System;
using UnityEngine;

namespace Shapes
{
	// Token: 0x0200001A RID: 26
	public class ChargeBar : MonoBehaviour
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00004C44 File Offset: 0x00002E44
		public void UpdateCharge()
		{
			if (this.isCharging)
			{
				this.charge += this.chargeSpeed * Time.deltaTime;
			}
			else
			{
				this.charge -= this.chargeDecaySpeed * Time.deltaTime;
			}
			this.charge = Mathf.Clamp01(this.charge);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004CA0 File Offset: 0x00002EA0
		public void DrawBar(FpsController fpsController, float barRadius)
		{
			float ammoBarThickness = fpsController.ammoBarThickness;
			float ammoBarOutlineThickness = fpsController.ammoBarOutlineThickness;
			float num = -fpsController.ammoBarAngularSpanRad / 2f;
			float num2 = fpsController.ammoBarAngularSpanRad / 2f;
			float num3 = num + 3.1415927f;
			float num4 = num2 + 3.1415927f;
			float num5 = barRadius + ammoBarThickness / 2f;
			float num6 = this.chargeFillCurve.Evaluate(this.charge);
			float num7 = this.animChargeShakeMagnitude.Evaluate(num6) * this.chargeShakeMagnitude;
			Vector2 shake = fpsController.GetShake(this.chargeShakeSpeed, num7);
			float num8 = Mathf.Lerp(num4, num3, num6);
			Color color = this.chargeFillGradient.Evaluate(num6);
			Draw.Arc(shake, fpsController.ammoBarRadius, ammoBarThickness, num4, num8, color);
			Vector2 vector = shake + ShapesMath.AngToDir(num8) * barRadius;
			Draw.Disc(shake + ShapesMath.AngToDir(num4) * barRadius, ammoBarThickness / 2f, color);
			Draw.LineEndCaps = LineEndCap.None;
			for (int i = 0; i < 7; i++)
			{
				float num9 = (float)i / 6f;
				float num10 = Mathf.Lerp(num4, num3, num9);
				Vector2 vector2 = ShapesMath.AngToDir(num10);
				Vector2 vector3 = shake + vector2 * num5;
				bool flag = i % 3 == 0;
				Vector2 vector4 = vector3 + vector2 * (flag ? this.tickSizeLorge : this.tickSizeSmol);
				Draw.Line(vector3, vector4, this.tickTickness, this.tickColor);
				float num11 = num9 - num6;
				float num12 = ((num11 < 0f) ? this.fontGrowRangePrev : this.fontGrowRangeNext);
				float num13 = 1f - ShapesMath.SmoothCos01(Mathf.Clamp01(Mathf.Abs(num11) / num12));
				Draw.FontSize = ShapesMath.Eerp(this.fontSize, this.fontSizeLorge, num13);
				Vector2 vector5 = vector3 + vector2 * this.percentLabelOffset;
				string text = Mathf.RoundToInt(num9 * 100f).ToString() + "%";
				Draw.Text(vector5, num10 + 3.1415927f, text, TextAlign.Right);
			}
			Draw.Disc(vector, ammoBarThickness / 2f + ammoBarOutlineThickness / 2f);
			Draw.Disc(vector, ammoBarThickness / 2f - ammoBarOutlineThickness / 2f, color);
			FpsController.DrawRoundedArcOutline(shake, barRadius, ammoBarThickness, ammoBarOutlineThickness, num3, num4);
			Draw.LineEndCaps = LineEndCap.Round;
			Draw.BlendMode = ShapesBlendMode.Additive;
			Draw.DiscGradientRadial(vector, ammoBarThickness * 2f, color, Color.clear);
			Draw.BlendMode = ShapesBlendMode.Transparent;
		}

		// Token: 0x040000D0 RID: 208
		[Header("Gameplay")]
		[SerializeField]
		private float chargeSpeed = 1f;

		// Token: 0x040000D1 RID: 209
		[SerializeField]
		private float chargeDecaySpeed = 1f;

		// Token: 0x040000D2 RID: 210
		[NonSerialized]
		public bool isCharging;

		// Token: 0x040000D3 RID: 211
		private float charge;

		// Token: 0x040000D4 RID: 212
		[Header("Style")]
		public Color tickColor = Color.white;

		// Token: 0x040000D5 RID: 213
		public Gradient chargeFillGradient;

		// Token: 0x040000D6 RID: 214
		[Range(0f, 0.1f)]
		public float tickSizeSmol = 0.1f;

		// Token: 0x040000D7 RID: 215
		[Range(0f, 0.1f)]
		public float tickSizeLorge = 0.1f;

		// Token: 0x040000D8 RID: 216
		[Range(0f, 0.05f)]
		public float tickTickness;

		// Token: 0x040000D9 RID: 217
		[Range(0f, 0.5f)]
		public float fontSize = 0.1f;

		// Token: 0x040000DA RID: 218
		[Range(0f, 0.5f)]
		public float fontSizeLorge = 0.1f;

		// Token: 0x040000DB RID: 219
		[Range(0f, 0.1f)]
		public float percentLabelOffset = 0.1f;

		// Token: 0x040000DC RID: 220
		[Range(0f, 0.4f)]
		public float fontGrowRangePrev = 0.1f;

		// Token: 0x040000DD RID: 221
		[Range(0f, 0.4f)]
		public float fontGrowRangeNext = 0.1f;

		// Token: 0x040000DE RID: 222
		[Header("Animation")]
		public AnimationCurve chargeFillCurve;

		// Token: 0x040000DF RID: 223
		public AnimationCurve animChargeShakeMagnitude = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		// Token: 0x040000E0 RID: 224
		[Range(0f, 0.05f)]
		public float chargeShakeMagnitude = 0.1f;

		// Token: 0x040000E1 RID: 225
		public float chargeShakeSpeed = 1f;
	}
}
