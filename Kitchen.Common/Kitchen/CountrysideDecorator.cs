using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002DC RID: 732
	public class CountrysideDecorator : Decorator
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x000259B4 File Offset: 0x00023BB4
		public override bool Decorate(Room room)
		{
			CountrysideDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as CountrysideDecorator.DecorationsConfiguration;
			if (decorationsConfiguration != null)
			{
				Bounds bounds = this.Blueprint.GetBounds();
				Vector3 frontDoor = this.Blueprint.GetFrontDoor();
				base.NewPiece(decorationsConfiguration.Ground, 0f, 0f);
				for (float num = bounds.min.x - 4f; num <= bounds.max.x + 4f; num += 1f)
				{
					foreach (CountrysideDecorator.DecorationsConfiguration.Scatter scatter in decorationsConfiguration.Scatters)
					{
						if (global::UnityEngine.Random.value < scatter.Probability)
						{
							base.NewPiece(scatter.Appliance, num, bounds.min.y - 6f);
						}
						if (!decorationsConfiguration.OnlyDecorateLowerHalf && global::UnityEngine.Random.value < scatter.Probability)
						{
							base.NewPiece(scatter.Appliance, num, bounds.max.y + 3f);
						}
					}
				}
				for (float num2 = bounds.min.y - 2f; num2 <= bounds.max.y + 2f; num2 += 1f)
				{
					if (!decorationsConfiguration.OnlyDecorateLowerHalf || num2 < 0f)
					{
						foreach (CountrysideDecorator.DecorationsConfiguration.Scatter scatter2 in decorationsConfiguration.Scatters)
						{
							if (num2 > bounds.min.y && global::UnityEngine.Random.value < scatter2.Probability)
							{
								base.NewPiece(scatter2.Appliance, bounds.min.x - 3f, num2);
							}
							if (global::UnityEngine.Random.value < scatter2.Probability)
							{
								base.NewPiece(scatter2.Appliance, bounds.max.x + 4f, num2);
							}
						}
					}
				}
				if (decorationsConfiguration.Cobblestone != null)
				{
					for (float num3 = (float)this.PathStartLocation; num3 <= frontDoor.x; num3 += 0.8f)
					{
						base.NewPiece(decorationsConfiguration.Cobblestone, num3, bounds.min.y - 1.2f);
					}
				}
				if (decorationsConfiguration.FrontBorder != null)
				{
					for (float num4 = bounds.min.x; num4 <= bounds.max.x; num4 += decorationsConfiguration.BorderSpacing)
					{
						if (Mathf.Abs(num4 - frontDoor.x) >= 0.7f && this.Blueprint[(int)num4, (int)bounds.min.y].Type != RoomType.Garden)
						{
							base.NewPiece(decorationsConfiguration.FrontBorder, num4, bounds.min.y - 0.7f);
						}
					}
				}
				for (float num5 = bounds.min.x - 1f; num5 <= bounds.max.x + 1f; num5 += 1f)
				{
					base.NewPiece(AssetReference.OutdoorMovementBlocker, num5, bounds.min.y - 3f);
				}
				Vector3 nameplateTile = Decorator.GetNameplateTile(frontDoor);
				base.NewPiece(AssetReference.Nameplate, nameplateTile.x, nameplateTile.z);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.min.x - 1f, bounds.min.y - 1f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.min.x - 1f, bounds.min.y - 2f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.max.x + 1f, bounds.min.y - 1f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.max.x + 1f, bounds.min.y - 2f);
				base.NewPiece(this.Profile.ExternalBin, frontDoor.x, frontDoor.z - 3f);
				return true;
			}
			return false;
		}

		// Token: 0x040007BD RID: 1981
		private int PathStartLocation = -20;

		// Token: 0x020002DD RID: 733
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000903 RID: 2307 RVA: 0x00025E28 File Offset: 0x00024028
			public IDecorator Decorator
			{
				get
				{
					return new CountrysideDecorator();
				}
			}

			// Token: 0x040007BE RID: 1982
			public List<CountrysideDecorator.DecorationsConfiguration.Scatter> Scatters;

			// Token: 0x040007BF RID: 1983
			public Appliance Cobblestone;

			// Token: 0x040007C0 RID: 1984
			public Appliance FrontBorder;

			// Token: 0x040007C1 RID: 1985
			public float BorderSpacing;

			// Token: 0x040007C2 RID: 1986
			public Appliance Ground;

			// Token: 0x040007C3 RID: 1987
			public bool OnlyDecorateLowerHalf;

			// Token: 0x020002DE RID: 734
			public struct Scatter
			{
				// Token: 0x040007C4 RID: 1988
				public float Probability;

				// Token: 0x040007C5 RID: 1989
				public Appliance Appliance;
			}
		}
	}
}
