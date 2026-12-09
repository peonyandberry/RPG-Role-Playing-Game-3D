using Godot;
using RPG3D.Autoloads;
using RPG3D.Components;
using RPG3D.Player;
using RPG3D.Resources;
using System;

namespace RPG3D.UI
{
    /// <summary>
    /// Skrin inventori: ringkasan statistik watak, grid slot item, dan butang guna item.
    /// Dibuka/tutup dengan butang I atau Tab (menukar GameState ke/daripada InMenu).
    /// </summary>
    public partial class InventoryUI : Control
    {
        private GridContainer _itemGrid;
        private Label _statsLabel;
        private Label _selectionNameLabel;
        private Label _selectionDescLabel;
        private Button _useItemButton;
        private int _selectedIndex = -1;

        private static readonly StyleBoxFlat PanelStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.07f, 0.09f, 0.13f, 0.94f),
            CornerRadiusTopLeft = 10,
            CornerRadiusTopRight = 10,
            CornerRadiusBottomLeft = 10,
            CornerRadiusBottomRight = 10,
            BorderColor = new Color(0.55f, 0.62f, 0.78f),
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 2,
            ContentMarginLeft = 20,
            ContentMarginRight = 20,
            ContentMarginTop = 16,
            ContentMarginBottom = 16
        };

        private static readonly StyleBoxFlat SlotStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.16f, 0.19f, 0.25f),
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            BorderColor = new Color(0.35f, 0.42f, 0.55f),
            BorderWidthLeft = 1,
            BorderWidthTop = 1,
            BorderWidthRight = 1,
            BorderWidthBottom = 1,
            ContentMarginLeft = 8,
            ContentMarginRight = 8,
            ContentMarginTop = 8,
            ContentMarginBottom = 8
        };

        public override void _Ready()
        {
            Visible = false;
            BuildLayout();
        }

        private void BuildLayout()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);

            var dim = new ColorRect { Color = new Color(0, 0, 0, 0.45f) };
            dim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            AddChild(dim);

            var panel = new PanelContainer { Name = "InventoryPanel" };
            panel.AddThemeStyleboxOverride("panel", PanelStyle);
            panel.SetAnchorsPreset(Control.LayoutPreset.Center);
            panel.OffsetLeft = -430;
            panel.OffsetRight = 430;
            panel.OffsetTop = -280;
            panel.OffsetBottom = 280;
            AddChild(panel);

            var mainHBox = new HBoxContainer();
            mainHBox.AddThemeConstantOverride("separation", 20);
            panel.AddChild(mainHBox);

            // --- Kolum kiri: statistik watak ---
            var leftVBox = new VBoxContainer();
            leftVBox.CustomMinimumSize = new Vector2(220, 0);
            leftVBox.AddThemeConstantOverride("separation", 10);
            mainHBox.AddChild(leftVBox);

            var title = new Label { Text = "INVENTORY" };
            title.AddThemeFontSizeOverride("font_size", 26);
            title.AddThemeColorOverride("font_color", new Color(0.95f, 0.85f, 0.45f));
            leftVBox.AddChild(title);

            _statsLabel = new Label { Text = "" };
            _statsLabel.AddThemeFontSizeOverride("font_size", 15);
            leftVBox.AddChild(_statsLabel);

            // --- Kolum kanan: grid item + butiran ---
            var rightVBox = new VBoxContainer();
            rightVBox.SizeFlagsHorizontal = Control.SizeFlags.Expand;
            rightVBox.AddThemeConstantOverride("separation", 10);
            mainHBox.AddChild(rightVBox);

            _itemGrid = new GridContainer { Columns = 4 };
            _itemGrid.AddThemeConstantOverride("h_separation", 8);
            _itemGrid.AddThemeConstantOverride("v_separation", 8);
            rightVBox.AddChild(_itemGrid);

            var spacer = new Control { CustomMinimumSize = new Vector2(0, 8) };
            rightVBox.AddChild(spacer);

            _selectionNameLabel = new Label { Text = "Select an item..." };
            _selectionNameLabel.AddThemeFontSizeOverride("font_size", 18);
            rightVBox.AddChild(_selectionNameLabel);

            _selectionDescLabel = new Label { Text = "", AutowrapMode = TextServer.AutowrapMode.WordSmart };
            _selectionDescLabel.AddThemeFontSizeOverride("font_size", 14);
            _selectionDescLabel.AddThemeColorOverride("font_color", new Color(0.80f, 0.84f, 0.90f));
            _selectionDescLabel.CustomMinimumSize = new Vector2(0, 50);
            rightVBox.AddChild(_selectionDescLabel);

            var buttonRow = new HBoxContainer();
            buttonRow.AddThemeConstantOverride("separation", 12);
            rightVBox.AddChild(buttonRow);

            _useItemButton = new Button { Text = "Use Item", Disabled = true };
            _useItemButton.CustomMinimumSize = new Vector2(120, 36);
            _useItemButton.Pressed += OnUseItemPressed;
            buttonRow.AddChild(_useItemButton);

            var closeButton = new Button { Text = "Close [I]" };
            closeButton.CustomMinimumSize = new Vector2(120, 36);
            closeButton.Pressed += Close;
            buttonRow.AddChild(closeButton);
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (@event.IsActionPressed("toggle_inventory"))
            {
                if (GameManager.Instance == null) return;

                if (!Visible && GameManager.Instance.CurrentState == GameManager.GameState.Playing)
                {
                    Open();
                }
                else if (Visible && GameManager.Instance.CurrentState == GameManager.GameState.InMenu)
                {
                    Close();
                }
            }
        }

        private void Open()
        {
            Visible = true;
            _selectedIndex = -1;
            GameManager.Instance.SetGameState(GameManager.GameState.InMenu);
            RefreshContents();
        }

        private void Close()
        {
            Visible = false;
            GameManager.Instance.SetGameState(GameManager.GameState.Playing);
        }

        private void RefreshContents()
        {
            var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
            if (player?.Stats == null || player.Inventory == null) return;

            var stats = player.Stats;
            _statsLabel.Text = $"Name: {stats.BaseStats.CharacterName}\n" +
                               $"Level: {stats.CurrentLevel}\n" +
                               $"HP: {Mathf.RoundToInt(stats.CurrentHealth)} / {Mathf.RoundToInt(stats.MaxHealth)}\n" +
                               $"Attack: {stats.CurrentAttack}\n" +
                               $"Defense: {stats.CurrentDefense}";

            // Kosongkan grid lama
            foreach (var child in _itemGrid.GetChildren())
            {
                child.QueueFree();
            }

            _selectedIndex = -1;
            _selectionNameLabel.Text = "Select an item...";
            _selectionDescLabel.Text = "";
            _useItemButton.Disabled = true;

            int slotIndex = 0;
            foreach (var slot in player.Inventory.Slots)
            {
                int capturedIndex = slotIndex;
                var slotPanel = new Button { CustomMinimumSize = new Vector2(110, 90) };
                slotPanel.AddThemeStyleboxOverride("normal", SlotStyle);
                slotPanel.AddThemeStyleboxOverride("hover", SlotStyle);
                slotPanel.AddThemeStyleboxOverride("pressed", SlotStyle);
                slotPanel.Pressed += () => OnSlotSelected(capturedIndex);

                var slotVBox = new VBoxContainer();
                slotVBox.MouseFilter = Control.MouseFilterEnum.Ignore;
                slotPanel.AddChild(slotVBox);

                var nameLabel = new Label { Text = slot.Item.ItemName, AutowrapMode = TextServer.AutowrapMode.WordSmart };
                nameLabel.AddThemeFontSizeOverride("font_size", 12);
                slotVBox.AddChild(nameLabel);

                var qtyLabel = new Label { Text = $"x{slot.Quantity}" };
                qtyLabel.AddThemeFontSizeOverride("font_size", 12);
                qtyLabel.AddThemeColorOverride("font_color", new Color(0.65f, 0.80f, 0.95f));
                slotVBox.AddChild(qtyLabel);

                _itemGrid.AddChild(slotPanel);
                slotIndex++;
            }
        }

        private void OnSlotSelected(int index)
        {
            var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
            if (player == null || index < 0 || index >= player.Inventory.Slots.Count) return;

            _selectedIndex = index;
            InventorySlot slot = player.Inventory.Slots[index];

            _selectionNameLabel.Text = slot.Item.ItemName;
            _selectionDescLabel.Text = $"{slot.Item.Description}\nQuantity: {slot.Quantity}";
            _useItemButton.Disabled = slot.Item.Type != ItemData.ItemType.Consumable;
        }

        private void OnUseItemPressed()
        {
            var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
            if (player == null || _selectedIndex < 0) return;

            player.Inventory.UseItemAtSlot(_selectedIndex);
            RefreshContents();
        }
    }
}
