using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;
using TerrariaQoL.Common;
using VanillaSearchBar = Terraria.GameContent.UI.Elements.UISearchBar;

namespace TerrariaQoL.UI
{
    public static class ResourcePackSearch
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private const float SearchRowShift = 38f;

        private static readonly Color IdleBorderColor = new Color(89, 116, 213) * 0.9f;
        private static readonly Color FocusBorderColor = new Color(240, 190, 80);

        private delegate void OrigBuildPage(UIResourcePackSelectionMenu self);

        private delegate void HookBuildPage(OrigBuildPage orig, UIResourcePackSelectionMenu self);

        private delegate void OrigPopulatePackList(UIResourcePackSelectionMenu self);

        private delegate void HookPopulatePackList(OrigPopulatePackList orig, UIResourcePackSelectionMenu self);

        private delegate void OrigApplyListChanges(UIResourcePackSelectionMenu self);

        private delegate void HookApplyListChanges(OrigApplyListChanges orig, UIResourcePackSelectionMenu self);

        private sealed class SearchSession
        {
            public string Query = string.Empty;

            public bool NeedsRepopulate;
        }

        private static ConditionalWeakTable<UIResourcePackSelectionMenu, SearchSession> _sessions =
            new ConditionalWeakTable<UIResourcePackSelectionMenu, SearchSession>();

        private static Mod _mod;
        private static QueryHistory _history = new QueryHistory();
        private static MethodInfo _populatePackListMethod;
        private static FieldInfo _availableListField;
        private static FieldInfo _enabledListField;
        private static FieldInfo _titleAvailableField;
        private static FieldInfo _titleEnabledField;
        private static FieldInfo _sourceControllerField;
        private static FieldInfo _packsListField;

        public static void Load(Mod mod)
        {
            _mod = mod;
            if (Main.dedServ)
            {
                return;
            }

            Type menuType = typeof(UIResourcePackSelectionMenu);
            MethodInfo buildPageMethod = menuType.GetMethod("BuildPage", InstanceFlags);
            _populatePackListMethod = menuType.GetMethod("PopulatePackList", InstanceFlags);
            MethodInfo applyListChangesMethod = menuType.GetMethod("ApplyListChanges", InstanceFlags);
            _availableListField = menuType.GetField("_availablePacksList", InstanceFlags);
            _enabledListField = menuType.GetField("_enabledPacksList", InstanceFlags);
            _titleAvailableField = menuType.GetField("_titleAvailable", InstanceFlags);
            _titleEnabledField = menuType.GetField("_titleEnabled", InstanceFlags);
            _sourceControllerField = menuType.GetField("_sourceController", InstanceFlags);
            _packsListField = menuType.GetField("_packsList", InstanceFlags);

            if (buildPageMethod == null
                || _populatePackListMethod == null
                || applyListChangesMethod == null
                || _availableListField == null
                || _enabledListField == null
                || _titleAvailableField == null
                || _titleEnabledField == null
                || _sourceControllerField == null
                || _packsListField == null)
            {
                mod.Logger.Warn("TerrariaQoL: Resource Packs UI members were not found; search bar disabled.");
                return;
            }

            // tModLoader exposes no API for adding controls to the Resource Packs screen, so hook the
            // screen's own page builder, list population and apply methods instead of patching internals elsewhere.
            MonoModHooks.Add(buildPageMethod, (HookBuildPage)OnBuildPage);
            MonoModHooks.Add(_populatePackListMethod, (HookPopulatePackList)OnPopulatePackList);
            MonoModHooks.Add(applyListChangesMethod, (HookApplyListChanges)OnApplyListChanges);
            mod.Logger.Info("TerrariaQoL: hooked Terraria's Resource Packs screen.");
        }

        public static void Unload()
        {
            _sessions = new ConditionalWeakTable<UIResourcePackSelectionMenu, SearchSession>();
            _history = new QueryHistory();
            _mod = null;
            _populatePackListMethod = null;
            _availableListField = null;
            _enabledListField = null;
            _titleAvailableField = null;
            _titleEnabledField = null;
            _sourceControllerField = null;
            _packsListField = null;
        }

        private static void LogError(string message, Exception exception)
        {
            _mod?.Logger.Error(message + " " + exception);
        }

        private static void OnBuildPage(OrigBuildPage orig, UIResourcePackSelectionMenu self)
        {
            orig(self);
            try
            {
                AttachSearchBar(self);
            }
            catch (Exception exception)
            {
                LogError("Could not add the Resource Packs search bar.", exception);
            }
        }

        private static void AttachSearchBar(UIResourcePackSelectionMenu self)
        {
            QoLConfig featureConfig = ModContent.GetInstance<QoLConfig>();
            if (featureConfig != null && !featureConfig.PackSearchEnabled)
            {
                return;
            }

            UIElement outer = self.Children.FirstOrDefault();
            UIPanel panel = outer?.Children.FirstOrDefault() as UIPanel;
            UIElement listArea = panel?.Children.FirstOrDefault();
            if (listArea == null)
            {
                return;
            }

            listArea.Height.Set(listArea.Height.Pixels - SearchRowShift, listArea.Height.Percent);

            UIPanel searchPanel = new UIPanel
            {
                Width = new StyleDimension(380f, 0f),
                Height = new StyleDimension(30f, 0f),
                HAlign = 0.5f,
                Top = new StyleDimension(36f, 0f),
                BackgroundColor = new Color(23, 33, 66) * 0.95f,
                BorderColor = IdleBorderColor
            };
            searchPanel.SetPadding(0f);
            panel.Append(searchPanel);

            VanillaSearchBar searchBar = new VanillaSearchBar(Language.GetText("Mods.TerrariaQoL.SearchPlaceholder"), 0.8f);
            searchBar.Left.Set(8f, 0f);
            searchBar.Top.Set(3f, 0f);
            searchBar.Width.Set(-40f, 1f);
            searchBar.Height.Set(-6f, 1f);
            searchPanel.Append(searchBar);

            UIPanel clearPanel = new UIPanel
            {
                Width = new StyleDimension(22f, 0f),
                Height = new StyleDimension(22f, 0f),
                HAlign = 1f,
                Left = new StyleDimension(-4f, 0f),
                Top = new StyleDimension(4f, 0f),
                BackgroundColor = new Color(33, 43, 79) * 0.95f,
                BorderColor = IdleBorderColor
            };
            clearPanel.SetPadding(0f);
            UIText clearText = new UIText("X", 0.8f)
            {
                HAlign = 0.5f,
                VAlign = 0.5f,
                IgnoresMouseInteraction = true
            };
            clearPanel.Append(clearText);
            searchPanel.Append(clearPanel);

            SearchSession session = new SearchSession();
            _sessions.Remove(self);
            _sessions.Add(self, session);

            QoLConfig config = ModContent.GetInstance<QoLConfig>();
            bool remember = config == null || config.PackSearchRememberLastQuery;
            string initialQuery = _history.InitialQuery(remember);

            session.Query = initialQuery;
            searchBar.SetContents(initialQuery, forced: true);
            searchBar.OnLeftClick += (evt, element) =>
            {
                if (!searchBar.IsWritingText)
                {
                    searchBar.ToggleTakingText();
                }
            };
            searchBar.OnStartTakingInput += () => searchPanel.BorderColor = FocusBorderColor;
            searchBar.OnEndTakingInput += () => searchPanel.BorderColor = IdleBorderColor;
            searchBar.OnCanceledTakingInput += () => searchPanel.BorderColor = IdleBorderColor;
            searchBar.OnContentsChanged += query =>
            {
                string next = query ?? string.Empty;
                session.Query = next;
                session.NeedsRepopulate = true;
                _history.Record(next);
            };
            searchBar.OnUpdate += element =>
            {
                if (!session.NeedsRepopulate)
                {
                    return;
                }

                session.NeedsRepopulate = false;
                Repopulate(self);
            };
            clearPanel.OnLeftClick += (evt, element) =>
            {
                if (string.IsNullOrEmpty(session.Query))
                {
                    return;
                }

                SoundEngine.PlaySound(SoundID.MenuTick);
                searchBar.SetContents(string.Empty, forced: true);
            };
            searchPanel.OnUpdate += element =>
            {
                if (element.IsMouseHovering)
                {
                    UICommon.TooltipMouseText(Language.GetTextValue("Mods.TerrariaQoL.SearchHelp"));
                }
            };
        }

        private static void Repopulate(UIResourcePackSelectionMenu self)
        {
            if (_populatePackListMethod == null)
            {
                return;
            }

            try
            {
                _populatePackListMethod.Invoke(self, null);
            }
            catch (TargetInvocationException exception)
            {
                LogError("Could not refresh the Resource Packs list after a search change.", exception.InnerException ?? exception);
            }
            catch (Exception exception)
            {
                LogError("Could not refresh the Resource Packs list after a search change.", exception);
            }
        }

        private static void OnPopulatePackList(OrigPopulatePackList orig, UIResourcePackSelectionMenu self)
        {
            orig(self);
            try
            {
                ApplyFilter(self);
            }
            catch (Exception exception)
            {
                LogError("Could not filter the Resource Packs list.", exception);
            }
        }

        private static void ApplyFilter(UIResourcePackSelectionMenu self)
        {
            if (!_sessions.TryGetValue(self, out SearchSession session))
            {
                return;
            }

            UIList available = _availableListField.GetValue(self) as UIList;
            UIList enabled = _enabledListField.GetValue(self) as UIList;
            if (available == null || enabled == null)
            {
                return;
            }

            string query = session.Query ?? string.Empty;
            QoLConfig config = ModContent.GetInstance<QoLConfig>();
            if (config != null && !config.PackSearchEnabled)
            {
                return;
            }
            bool searchAvailable = config == null || config.PackSearchAvailablePacks;
            bool searchEnabled = config == null || config.PackSearchEnabledPacks;
            SearchOptions options = new SearchOptions(config == null || config.PackSearchAccentInsensitive);
            bool queryActive = SearchFilter.HasTerms(query);
            int totalAvailable = available.Count;
            int totalEnabled = enabled.Count;
            int matchedAvailable = searchAvailable ? FilterList(available, query, options) : totalAvailable;
            int matchedEnabled = searchEnabled ? FilterList(enabled, query, options) : totalEnabled;
            UpdateTitles(
                self,
                searchAvailable && queryActive,
                matchedAvailable,
                totalAvailable,
                searchEnabled && queryActive,
                matchedEnabled,
                totalEnabled);
        }

        private static int FilterList(UIList list, string query, SearchOptions options)
        {
            for (int i = list._items.Count - 1; i >= 0; i--)
            {
                UIResourcePack item = list._items[i] as UIResourcePack;
                if (item == null)
                {
                    continue;
                }

                ResourcePack pack = item.ResourcePack;
                if (!SearchFilter.Matches(query, pack.Name, pack.Author, pack.Description, pack.FileName, options))
                {
                    list.Remove(item);
                }
            }

            return list.Count;
        }

        private static void UpdateTitles(
            UIResourcePackSelectionMenu self,
            bool filterAvailable,
            int matchedAvailable,
            int totalAvailable,
            bool filterEnabled,
            int matchedEnabled,
            int totalEnabled)
        {
            UIText titleAvailable = _titleAvailableField.GetValue(self) as UIText;
            UIText titleEnabled = _titleEnabledField.GetValue(self) as UIText;
            if (titleAvailable == null || titleEnabled == null)
            {
                return;
            }

            if (filterAvailable)
            {
                titleAvailable.SetText(Language.GetText("Mods.TerrariaQoL.AvailableFiltered").FormatWith(new
                {
                    Matched = matchedAvailable,
                    Total = totalAvailable
                }));
            }
            else
            {
                titleAvailable.SetText(Language.GetText("UI.AvailableResourcePacksTitle").FormatWith(new { Amount = totalAvailable }));
            }

            if (filterEnabled)
            {
                titleEnabled.SetText(Language.GetText("Mods.TerrariaQoL.EnabledFiltered").FormatWith(new
                {
                    Matched = matchedEnabled,
                    Total = totalEnabled
                }));
            }
            else
            {
                titleEnabled.SetText(Language.GetText("UI.EnabledResourcePacksTitle").FormatWith(new { Amount = totalEnabled }));
            }
        }

        private static void OnApplyListChanges(OrigApplyListChanges orig, UIResourcePackSelectionMenu self)
        {
            if (_sourceControllerField.GetValue(self) is AssetSourceController controller
                && _packsListField.GetValue(self) is ResourcePackList packs)
            {
                controller.UseResourcePacks(new ResourcePackList(packs.EnabledPacks));
                return;
            }

            orig(self);
        }
    }
}
