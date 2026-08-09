using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;

namespace Kitchen
{
	// Token: 0x02000300 RID: 768
	public class LayoutDecorator
	{
		// Token: 0x06000946 RID: 2374 RVA: 0x000286D4 File Offset: 0x000268D4
		public LayoutDecorator(LayoutBlueprint blueprint, LayoutProfile profile, RestaurantSetting setting)
		{
			this.Blueprint = blueprint;
			this.Profile = profile;
			this.Setting = setting;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x000286F4 File Offset: 0x000268F4
		public void AttemptDecoration()
		{
			this.Decorations = new List<CLayoutAppliancePlacement>();
			Decorator decorator = new DiningDecorator().Setup(this.Blueprint, this.Profile, null, this.Decorations);
			Decorator decorator2 = new KitchenDecorator().Setup(this.Blueprint, this.Profile, null, this.Decorations);
			foreach (Room room in this.Blueprint.Rooms())
			{
				if (room.Type == RoomType.Dining)
				{
					int num = 5;
					while (num-- > 0 && !decorator.Decorate(room))
					{
					}
					if (num <= 0)
					{
						throw new LayoutFailureException("Failed to decorate dining room");
					}
				}
				if (room.Type == RoomType.Kitchen)
				{
					decorator2.Decorate(room);
				}
			}
			foreach (IDecorationConfiguration decorationConfiguration in this.Setting.Decorators)
			{
				try
				{
					Decorator decorator3 = (Decorator)decorationConfiguration.Decorator;
					decorator3.Setup(this.Blueprint, this.Profile, decorationConfiguration, this.Decorations);
					decorator3.Decorate(default(Room));
				}
				catch (Exception ex)
				{
					throw new LayoutFailureException(string.Format("Failed to apply decorator {0}: {1}", decorationConfiguration.Decorator, ex));
				}
			}
		}

		// Token: 0x04000817 RID: 2071
		private LayoutBlueprint Blueprint;

		// Token: 0x04000818 RID: 2072
		private LayoutProfile Profile;

		// Token: 0x04000819 RID: 2073
		private RestaurantSetting Setting;

		// Token: 0x0400081A RID: 2074
		public List<CLayoutAppliancePlacement> Decorations;
	}
}
