using System;
using System.Collections.Generic;
using Kitchen.Modules;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000150 RID: 336
	public abstract class Menu<T>
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000105BC File Offset: 0x0000E7BC
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x000105C4 File Offset: 0x0000E7C4
		public virtual ElementStyle Style { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060003DA RID: 986 RVA: 0x000105CD File Offset: 0x0000E7CD
		// (set) Token: 0x060003DB RID: 987 RVA: 0x000105D5 File Offset: 0x0000E7D5
		public virtual bool RequiresBackingPanel { get; protected set; } = true;

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060003DC RID: 988 RVA: 0x000105DE File Offset: 0x0000E7DE
		// (set) Token: 0x060003DD RID: 989 RVA: 0x000105E6 File Offset: 0x0000E7E6
		public virtual bool HideOtherElements { get; protected set; }

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060003DE RID: 990 RVA: 0x000105F0 File Offset: 0x0000E7F0
		// (remove) Token: 0x060003DF RID: 991 RVA: 0x00010628 File Offset: 0x0000E828
		public event EventHandler<T> OnRequestAction = delegate
		{
		};

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060003E0 RID: 992 RVA: 0x00010660 File Offset: 0x0000E860
		// (remove) Token: 0x060003E1 RID: 993 RVA: 0x00010698 File Offset: 0x0000E898
		public event EventHandler<ValueTuple<Type, bool>> OnRequestMenu = delegate
		{
		};

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060003E2 RID: 994 RVA: 0x000106D0 File Offset: 0x0000E8D0
		// (remove) Token: 0x060003E3 RID: 995 RVA: 0x00010708 File Offset: 0x0000E908
		public event EventHandler<ValueTuple<Type, bool>> OnRequestSkipStackMenu = delegate
		{
		};

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060003E4 RID: 996 RVA: 0x00010740 File Offset: 0x0000E940
		// (remove) Token: 0x060003E5 RID: 997 RVA: 0x00010778 File Offset: 0x0000E978
		public event EventHandler<Type> OnPreviousMenu = delegate
		{
		};

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060003E6 RID: 998 RVA: 0x000107B0 File Offset: 0x0000E9B0
		// (remove) Token: 0x060003E7 RID: 999 RVA: 0x000107E8 File Offset: 0x0000E9E8
		public event EventHandler OnGoBackToRoot = delegate
		{
		};

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060003E8 RID: 1000 RVA: 0x00010820 File Offset: 0x0000EA20
		// (remove) Token: 0x060003E9 RID: 1001 RVA: 0x00010858 File Offset: 0x0000EA58
		public event EventHandler<string> OnErrorDisplay = delegate
		{
		};

		// Token: 0x060003EA RID: 1002 RVA: 0x0001088D File Offset: 0x0000EA8D
		protected void RequestAction(T action)
		{
			this.OnRequestAction(null, action);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0001089C File Offset: 0x0000EA9C
		protected void RequestPreviousMenu()
		{
			if (this.PreviousMenuRequested)
			{
				return;
			}
			this.PreviousMenuRequested = true;
			this.OnPreviousMenu(null, null);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x000108BB File Offset: 0x0000EABB
		protected void RequestSubMenu(Type type, bool skip_stack = false, bool remove_self_from_stack = false)
		{
			if (skip_stack)
			{
				this.OnRequestSkipStackMenu(null, new ValueTuple<Type, bool>(type, remove_self_from_stack));
				return;
			}
			this.OnRequestMenu(null, new ValueTuple<Type, bool>(type, remove_self_from_stack));
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000108E7 File Offset: 0x0000EAE7
		protected void RequestErrorDisplay(string message)
		{
			this.OnErrorDisplay(null, message);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x000108F6 File Offset: 0x0000EAF6
		protected void RequestMainMenu()
		{
			this.OnGoBackToRoot(null, null);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00010908 File Offset: 0x0000EB08
		public void TriggerRedraw()
		{
			this.Redraw();
			if (this.SelectedIndex != -1)
			{
				for (int i = this.SelectedIndex; i < this.ModuleList.Modules.Count; i++)
				{
					IModule module = this.ModuleList.Modules[i].Module;
					if (module.IsSelectable)
					{
						this.ModuleList.Select(module);
						break;
					}
				}
				this.SelectedIndex = -1;
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void Update()
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000034D0 File Offset: 0x000016D0
		protected virtual void Redraw()
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00010978 File Offset: 0x0000EB78
		protected GlobalLocalisation Localisation
		{
			get
			{
				return GameData.Main.GlobalLocalisation;
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00010984 File Offset: 0x0000EB84
		public Menu(Transform container, ModuleList module_list)
		{
			this.Container = container;
			this.ModuleList = module_list;
		}

		// Token: 0x060003F4 RID: 1012
		public abstract void Setup(int player_id);

		// Token: 0x060003F5 RID: 1013 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void TearDown()
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void CreateSubmenus(ref Dictionary<Type, Menu<T>> menus)
		{
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00010AA6 File Offset: 0x0000ECA6
		protected virtual SelectElement AddSelect<TOpt>(Option<TOpt> option)
		{
			return this.AddSelect(option.Names, new Action<int>(option.SetChosen), option.Chosen, true);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00010AC8 File Offset: 0x0000ECC8
		protected virtual TElement New<TElement>(bool add_to_module_list = true) where TElement : Element
		{
			TElement telement = ModuleDirectory.Add<TElement>(this.Container, default(Vector2));
			if (add_to_module_list)
			{
				this.ModuleList.AddModule(telement);
			}
			return telement;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00010AFF File Offset: 0x0000ECFF
		protected virtual LabelElement AddLabel(string text)
		{
			LabelElement labelElement = this.New<LabelElement>(true);
			labelElement.SetStyle(this.Style);
			labelElement.SetSize(this.DefaultElementSize.x, this.DefaultElementSize.y);
			labelElement.SetLabel(text);
			return labelElement;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00010B3A File Offset: 0x0000ED3A
		protected virtual HeadingElement AddHeading(string text)
		{
			HeadingElement headingElement = this.New<HeadingElement>(true);
			headingElement.SetStyle(this.Style);
			headingElement.SetSize(this.DefaultElementSize.x, this.DefaultElementSize.y);
			headingElement.SetHeading(text);
			return headingElement;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00010B78 File Offset: 0x0000ED78
		protected virtual InfoTextElement AddInfoText(string message)
		{
			InfoTextElement infoTextElement = this.New<InfoTextElement>(true);
			infoTextElement.SetStyle(this.Style);
			infoTextElement.SetSize(this.DefaultElementSize.x * 2f, this.DefaultElementSize.y * 2f);
			infoTextElement.SetLabel(message);
			return infoTextElement;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00010BCA File Offset: 0x0000EDCA
		protected virtual SpinnerElement AddSpinner()
		{
			SpinnerElement spinnerElement = this.New<SpinnerElement>(true);
			spinnerElement.SetSize(this.DefaultElementSize.x, this.DefaultElementSize.y * 2f);
			return spinnerElement;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00010BF8 File Offset: 0x0000EDF8
		protected virtual InfoBoxElement AddInfo(string text)
		{
			InfoBoxElement infoBoxElement = this.New<InfoBoxElement>(true);
			infoBoxElement.SetSize(this.DefaultElementSize.x, infoBoxElement.BoundingBox.size.y);
			infoBoxElement.SetLabel(text);
			infoBoxElement.SetStyle(this.Style);
			return infoBoxElement;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00010C48 File Offset: 0x0000EE48
		protected virtual SelectElement AddSelect(List<string> options, Action<int> on_activate, int index = 0, bool add_to_module_list = true)
		{
			SelectElement selectElement = this.New<SelectElement>(add_to_module_list);
			selectElement.SetSize(this.DefaultElementSize.x, this.DefaultElementSize.y);
			selectElement.SetOptions(options);
			selectElement.SetStyle(this.Style);
			selectElement.Value = index;
			selectElement.OnOptionHighlighted += on_activate;
			return selectElement;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00010CA0 File Offset: 0x0000EEA0
		protected virtual SelectElement AddSelectChooseable(List<string> options, Action<int> on_activate, int index = 0)
		{
			SelectElement selectElement = this.New<SelectElement>(true);
			selectElement.SetSize(this.DefaultElementSize.x, this.DefaultElementSize.y);
			selectElement.SetOptions(options);
			selectElement.SetStyle(this.Style);
			selectElement.Value = index;
			selectElement.OnOptionChosen += on_activate;
			return selectElement;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00010CF4 File Offset: 0x0000EEF4
		protected virtual ButtonElement AddButton(string label, Action<int> on_activate, int arg = 0, float scale = 1f, float padding = 0.2f)
		{
			ButtonElement buttonElement = ModuleDirectory.Add<ButtonElement>(this.Container, Vector2.zero);
			buttonElement.SetSize(this.DefaultElementSize.x * scale, this.DefaultElementSize.y * scale);
			buttonElement.SetLabel(label);
			buttonElement.SetStyle(this.Style);
			buttonElement.OnActivate += delegate
			{
				on_activate(arg);
			};
			this.ModuleList.AddModule(buttonElement);
			return buttonElement;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00010D80 File Offset: 0x0000EF80
		protected virtual PlayerRowElement AddPeerRow(string username, Action<int> on_kick, int arg = 0, float scale = 1f, float padding = 0.2f)
		{
			PlayerRowElement playerRowElement = ModuleDirectory.Add<PlayerRowElement>(this.Container, Vector2.zero);
			playerRowElement.SetPeer(username);
			playerRowElement.OnKick += delegate
			{
				on_kick(arg);
			};
			this.ModuleList.AddModule(playerRowElement);
			playerRowElement.AddSubmodules(this.ModuleList);
			return playerRowElement;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00010DE4 File Offset: 0x0000EFE4
		protected virtual PlayerRowElement AddPlayerRow(string username, PlayerInfo player, Action<int> on_kick, Action<int> on_remove, int arg = 0, float scale = 1f, float padding = 0.2f)
		{
			PlayerRowElement playerRowElement = ModuleDirectory.Add<PlayerRowElement>(this.Container, Vector2.zero);
			playerRowElement.SetPlayer(username, player);
			playerRowElement.OnKick += delegate
			{
				on_kick(arg);
			};
			playerRowElement.OnRemovePlayer += delegate
			{
				on_remove(arg);
			};
			this.ModuleList.AddModule(playerRowElement);
			playerRowElement.AddSubmodules(this.ModuleList);
			return playerRowElement;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00010E64 File Offset: 0x0000F064
		protected virtual ButtonElement AddSubmenuButton(string label, Type menu, bool skip_stack = false)
		{
			return this.AddButton(label, delegate(int i)
			{
				this.RequestSubMenu(menu, skip_stack, false);
			}, 0, 1f, 0.2f);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00010EAC File Offset: 0x0000F0AC
		protected virtual ButtonElement AddActionButton(string label, T action)
		{
			return this.AddButton(label, delegate(int i)
			{
				this.RequestAction(action);
			}, 0, 1f, 0.2f);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00010EEC File Offset: 0x0000F0EC
		protected virtual ButtonElement AddActionButton(string label, T action, ElementStyle style)
		{
			return this.AddButton(label, delegate(int i)
			{
				this.RequestAction(action);
			}, 0, 1f, 0.2f).SetStyle(style);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00010F31 File Offset: 0x0000F131
		protected Option<TOpt> Add<TOpt>(Option<TOpt> opt)
		{
			this.AddSelect<TOpt>(opt);
			return opt;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00010F3C File Offset: 0x0000F13C
		protected void AddBoolOption(Pref pref, List<string> labels = null)
		{
			List<bool> list = new List<bool>();
			list.Add(false);
			list.Add(true);
			bool flag = Preferences.Get<bool>(pref);
			List<string> list2 = labels;
			if (labels == null)
			{
				List<string> list3 = new List<string>();
				list3.Add(this.Localisation["SETTING_DISABLED"]);
				list2 = list3;
				list3.Add(this.Localisation["SETTING_ENABLED"]);
			}
			this.Add<bool>(new Option<bool>(list, flag, list2, null)).OnChanged += delegate(object _, bool f)
			{
				Preferences.Set<bool>(pref, f);
			};
		}

		// Token: 0x04000386 RID: 902
		public bool PreviousMenuRequested;

		// Token: 0x04000387 RID: 903
		public Transform Container;

		// Token: 0x04000388 RID: 904
		public ModuleList ModuleList;

		// Token: 0x04000392 RID: 914
		private int SelectedIndex = -1;

		// Token: 0x04000393 RID: 915
		protected Vector2 DefaultElementSize = new Vector2(3.5f, 0.5f);
	}
}
