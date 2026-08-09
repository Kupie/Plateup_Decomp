using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200013B RID: 315
	public abstract class LocalMenuView<T> : MonoBehaviour, IInputConsumer
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual bool LowPriorityInputConsumer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000EAAD File Offset: 0x0000CCAD
		protected bool HasPlayer
		{
			get
			{
				return this.ActivePlayer != 0;
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000EAB8 File Offset: 0x0000CCB8
		public void Redraw()
		{
			if (this.ActiveMenuStack == null || this.ActiveMenuStack.Count == 0)
			{
				return;
			}
			Type type = this.ActiveMenuStack.Peek();
			Menu<T> menu;
			if (this == null || type == null || !this.Menus.TryGetValue(type, out menu) || menu == null)
			{
				return;
			}
			menu.TriggerRedraw();
			base.transform.localPosition = -menu.ModuleList.BoundingBox.center;
			this.SetPanelTarget(menu.RequiresBackingPanel ? this.ModuleList : null);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000EB50 File Offset: 0x0000CD50
		protected virtual void CreateForPlayer(int player)
		{
			if (InputSourceIdentifier.DefaultInputSource == null)
			{
				return;
			}
			if (this.Panel == null)
			{
				this.Panel = ModuleDirectory.Add<PanelElement>(this.ButtonContainer, default(Vector2));
			}
			this.ActivePlayer = player;
			this.IsDismissed = false;
			foreach (Type type in this.ActiveMenuStack)
			{
				Menu<T> menu;
				if (this.Menus.TryGetValue(type, out menu))
				{
					menu.TearDown();
				}
			}
			this.Menus.Clear();
			this.ActiveMenuStack.Clear();
			this.SetupMenus();
			foreach (KeyValuePair<Type, Menu<T>> keyValuePair in this.Menus)
			{
				keyValuePair.Value.OnRequestAction += delegate(object _, T action)
				{
					this.PerformAction(action);
				};
				keyValuePair.Value.OnPreviousMenu += delegate(object _, Type action)
				{
					this.GoBack();
				};
				keyValuePair.Value.OnRequestMenu += delegate(object _, ValueTuple<Type, bool> action)
				{
					this.SetMenu(action.Item1, false, action.Item2);
				};
				keyValuePair.Value.OnRequestSkipStackMenu += delegate(object _, ValueTuple<Type, bool> action)
				{
					this.SetMenu(action.Item1, true, action.Item2);
				};
				keyValuePair.Value.OnGoBackToRoot += delegate(object _, EventArgs action)
				{
					this.GoBackToRoot(true);
				};
				keyValuePair.Value.OnErrorDisplay += delegate(object _, string message)
				{
					this.ShowErrorMenu(message);
				};
			}
			this.Container.SetActive(true);
			InputSourceIdentifier.DefaultInputSource.MakeRequest(player, GameStateRequest.InLocalMenu);
			this.GlobalLock = InputSourceIdentifier.DefaultInputSource.SetLock(PlayerLockState.PauseAndLockMenu);
		}

		// Token: 0x0600036F RID: 879
		protected abstract void SetupMenus();

		// Token: 0x06000370 RID: 880 RVA: 0x0000ED08 File Offset: 0x0000CF08
		protected virtual void AddMenu(Type type, Menu<T> instance)
		{
			this.Menus.Add(type, instance);
			instance.CreateSubmenus(ref this.Menus);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000ED24 File Offset: 0x0000CF24
		public virtual void Hide()
		{
			if (this.IsDismissed)
			{
				return;
			}
			this.IsDismissed = true;
			foreach (Type type in this.ActiveMenuStack)
			{
				Menu<T> menu;
				if (this.Menus.TryGetValue(type, out menu))
				{
					menu.TearDown();
				}
			}
			base.gameObject.SetActive(false);
			if (InputSourceIdentifier.DefaultInputSource != null)
			{
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.GlobalLock);
			}
			this.ActivePlayer = 0;
			global::UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000EDCC File Offset: 0x0000CFCC
		public virtual void Start()
		{
			LocalInputSourceConsumers.Register(this, this.LowPriorityInputConsumer);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000EDDA File Offset: 0x0000CFDA
		public virtual void OnDestroy()
		{
			LocalInputSourceConsumers.Remove(this);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000EDE4 File Offset: 0x0000CFE4
		protected virtual void Update()
		{
			if (this.ActiveMenuStack == null || this.ActiveMenuStack.Count == 0)
			{
				return;
			}
			Type type = this.ActiveMenuStack.Peek();
			Menu<T> menu;
			if (this == null || type == null || !this.Menus.TryGetValue(type, out menu) || menu == null)
			{
				return;
			}
			menu.Update();
		}

		// Token: 0x06000375 RID: 885
		public abstract InputConsumerState TakeInput(int player_id, InputState state);

		// Token: 0x06000376 RID: 886 RVA: 0x0000EE40 File Offset: 0x0000D040
		protected virtual void SetMenu(Type menu_type, bool skip_stack = false, bool remove_current_from_stack = false)
		{
			Menu<T> menu;
			if (menu_type == null || !this.Menus.TryGetValue(menu_type, out menu))
			{
				this.PerformAction(default(T));
				return;
			}
			Menu<T> menu2;
			if (remove_current_from_stack && this.ActiveMenuStack.Pop() != null && this.Menus.TryGetValue(menu_type, out menu2))
			{
				menu2.TearDown();
			}
			this.Clear();
			menu.Setup(this.ActivePlayer);
			menu.PreviousMenuRequested = false;
			if (!skip_stack)
			{
				this.ActiveMenuStack.Push(menu_type);
			}
			base.transform.localPosition = -menu.ModuleList.BoundingBox.center;
			this.SetPanelTarget(menu.RequiresBackingPanel ? this.ModuleList : null);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000EF04 File Offset: 0x0000D104
		protected virtual void ShowErrorMenu(string message)
		{
			Menu<T> menu;
			if (this.Menus.TryGetValue(typeof(ErrorMenu<MenuAction>), out menu))
			{
				ErrorMenu<MenuAction> errorMenu = menu as ErrorMenu<MenuAction>;
				if (errorMenu != null)
				{
					this.GoBackToRoot(false);
					errorMenu.SetError(message);
					this.SetMenu(errorMenu.GetType(), false, false);
					return;
				}
			}
			this.GoBackToRoot(true);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000EF58 File Offset: 0x0000D158
		protected virtual void GoBackToRoot(bool activate_root = true)
		{
			if (this.ActiveMenuStack.Count <= 1)
			{
				this.Hide();
				return;
			}
			while (this.ActiveMenuStack.Count > 1)
			{
				Type type = this.ActiveMenuStack.Pop();
				Menu<T> menu;
				if (this.Menus.TryGetValue(type, out menu))
				{
					menu.TearDown();
				}
			}
			if (activate_root)
			{
				this.SetMenu(this.ActiveMenuStack.Peek(), true, false);
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000EFC0 File Offset: 0x0000D1C0
		protected virtual void GoBack()
		{
			if (this.ActiveMenuStack.Count <= 1)
			{
				this.Hide();
				return;
			}
			Type type = this.ActiveMenuStack.Pop();
			Menu<T> menu;
			if (this.Menus.TryGetValue(type, out menu))
			{
				menu.TearDown();
			}
			this.SetMenu(this.ActiveMenuStack.Peek(), true, false);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000F017 File Offset: 0x0000D217
		protected virtual void SetPanelTarget(IModule target)
		{
			this.Panel.SetTarget(target);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000F025 File Offset: 0x0000D225
		protected void Clear()
		{
			ModuleList moduleList = this.ModuleList;
			if (moduleList == null)
			{
				return;
			}
			moduleList.Clear();
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000F038 File Offset: 0x0000D238
		protected virtual void SetPlayer(int player)
		{
			this.ActivePlayer = player;
			Color color = (Players.Main.Has(player) ? Players.Main.Get(player).Profile.Colour : Color.grey);
			this.Panel.SetColour(color);
		}

		// Token: 0x0600037D RID: 893
		protected abstract void PerformAction(T action = default(T));

		// Token: 0x0400033A RID: 826
		protected Dictionary<Type, Menu<T>> Menus = new Dictionary<Type, Menu<T>>();

		// Token: 0x0400033B RID: 827
		public GameObject Container;

		// Token: 0x0400033C RID: 828
		public Transform ButtonContainer;

		// Token: 0x0400033D RID: 829
		protected int ActivePlayer;

		// Token: 0x0400033E RID: 830
		protected PanelElement Panel;

		// Token: 0x0400033F RID: 831
		protected ModuleList ModuleList = new ModuleList();

		// Token: 0x04000340 RID: 832
		protected bool IsDismissed;

		// Token: 0x04000341 RID: 833
		protected InputLock.Lock GlobalLock;

		// Token: 0x04000342 RID: 834
		protected InputLock.Lock Lock;

		// Token: 0x04000343 RID: 835
		protected Stack<Type> ActiveMenuStack = new Stack<Type>();
	}
}
