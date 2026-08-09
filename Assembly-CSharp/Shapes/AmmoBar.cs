using System;
using UnityEngine;

namespace Shapes
{
	// Token: 0x02000019 RID: 25
	public class AmmoBar : MonoBehaviour
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x0000499C File Offset: 0x00002B9C
		private Vector2 GetBulletEjectPos(Vector2 origin, float t)
		{
			Vector2 vector = new Vector2(this.bulletEjectX.Evaluate(t), this.bulletEjectY.Evaluate(t));
			return origin + vector * this.bulletEjectScale;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000049DA File Offset: 0x00002BDA
		public bool HasBulletsLeft
		{
			get
			{
				return this.bullets > 0;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000049E8 File Offset: 0x00002BE8
		public void Fire()
		{
			float[] array = this.bulletFireTimes;
			int num = this.bullets - 1;
			this.bullets = num;
			array[num] = Time.time;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004A12 File Offset: 0x00002C12
		public void Reload()
		{
			this.bullets = this.totalBullets;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004A20 File Offset: 0x00002C20
		private void Awake()
		{
			this.bulletFireTimes = new float[this.totalBullets];
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004A34 File Offset: 0x00002C34
		public void DrawBar(FpsController fpsController, float barRadius)
		{
			float ammoBarThickness = fpsController.ammoBarThickness;
			float ammoBarOutlineThickness = fpsController.ammoBarOutlineThickness;
			float num = -fpsController.ammoBarAngularSpanRad / 2f;
			float num2 = fpsController.ammoBarAngularSpanRad / 2f;
			Draw.LineEndCaps = LineEndCap.Round;
			float num3 = (barRadius - ammoBarThickness / 2f) * fpsController.ammoBarAngularSpanRad / (float)this.totalBullets * this.bulletThicknessScale;
			for (int i = 0; i < this.totalBullets; i++)
			{
				float num4 = (float)i / ((float)this.totalBullets - 1f);
				Vector2 vector = ShapesMath.AngToDir(Mathf.Lerp(num, num2, num4));
				Vector2 vector2 = vector * barRadius;
				Vector2 vector3 = vector * (ammoBarThickness / 2f - ammoBarOutlineThickness * 1.5f);
				float num5 = 1f;
				if (i >= this.bullets && Application.isPlaying)
				{
					float num6 = Time.time - this.bulletFireTimes[i];
					float num7 = Mathf.Clamp01(num6 / this.bulletDisappearTime);
					num5 = 1f - num7;
					vector2 = this.GetBulletEjectPos(vector2, num7);
					float num8 = num6 * (this.bulletEjectAngSpeed + Mathf.Cos((float)i * 92372.8f) * this.ejectRotSpeedVariance);
					vector3 = ShapesMath.Rotate(vector3, num8);
				}
				Vector2 vector4 = vector2 + vector3;
				Vector2 vector5 = vector2 - vector3;
				Draw.Line(vector4, vector5, num3, new Color(1f, 1f, 1f, num5));
			}
			FpsController.DrawRoundedArcOutline(Vector2.zero, barRadius, ammoBarThickness, ammoBarOutlineThickness, num, num2);
		}

		// Token: 0x040000C6 RID: 198
		public int totalBullets = 20;

		// Token: 0x040000C7 RID: 199
		public int bullets = 15;

		// Token: 0x040000C8 RID: 200
		[Header("Style")]
		[Range(0f, 1f)]
		public float bulletThicknessScale = 1f;

		// Token: 0x040000C9 RID: 201
		[Range(0f, 0.5f)]
		public float bulletEjectScale = 0.5f;

		// Token: 0x040000CA RID: 202
		[Header("Animation")]
		public float bulletDisappearTime = 1f;

		// Token: 0x040000CB RID: 203
		[Range(0f, 6.2831855f)]
		public float bulletEjectAngSpeed = 0.5f;

		// Token: 0x040000CC RID: 204
		[Range(0f, 6.2831855f)]
		public float ejectRotSpeedVariance = 1f;

		// Token: 0x040000CD RID: 205
		public AnimationCurve bulletEjectX = AnimationCurve.Constant(0f, 1f, 0f);

		// Token: 0x040000CE RID: 206
		public AnimationCurve bulletEjectY = AnimationCurve.Constant(0f, 1f, 0f);

		// Token: 0x040000CF RID: 207
		private float[] bulletFireTimes;
	}
}
