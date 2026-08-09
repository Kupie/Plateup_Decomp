using System;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002ED RID: 749
	public class TrainStationDecorator : Decorator
	{
		// Token: 0x06000929 RID: 2345 RVA: 0x00027164 File Offset: 0x00025364
		public override bool Decorate(Room room)
		{
			TrainStationDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as TrainStationDecorator.DecorationsConfiguration;
			if (decorationsConfiguration != null)
			{
				Bounds bounds = this.Blueprint.GetBounds();
				Vector3 frontDoor = this.Blueprint.GetFrontDoor();
				if (decorationsConfiguration.FrontBorder != null)
				{
					for (float num = bounds.min.x; num <= bounds.max.x; num += decorationsConfiguration.BorderSpacing)
					{
						if (Mathf.Abs(num - frontDoor.x) >= 0.7f && this.Blueprint[(int)num, (int)bounds.min.y].Type != RoomType.Garden)
						{
							base.NewPiece(decorationsConfiguration.FrontBorder, num, bounds.min.y - 0.5f);
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x020002EE RID: 750
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000065 RID: 101
			// (get) Token: 0x0600092B RID: 2347 RVA: 0x00027228 File Offset: 0x00025428
			public IDecorator Decorator
			{
				get
				{
					return new TrainStationDecorator();
				}
			}

			// Token: 0x040007E7 RID: 2023
			public Appliance FrontBorder;

			// Token: 0x040007E8 RID: 2024
			public float BorderSpacing;
		}
	}
}
