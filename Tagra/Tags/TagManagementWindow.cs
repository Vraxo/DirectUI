using DirectUI;
using DirectUI.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using DirectUI.Styling;
using Tagra.Catalog;
using Tagra.Core;

namespace Tagra.Tags;

public static class TagManagementWindow
{
    private static readonly IReadOnlyList<string> ColorPalette = new List<string>
    {
        "#e53935", "#d81b60", "#8e24aa", "#5e35b1", "#3949ab", "#1e88e5",
        "#039be5", "#00acc1", "#00897b", "#43a047", "#7cb342", "#c0ca33",
        "#fdd835", "#ffb300", "#fb8c00", "#f4511e", "#6d4c41", "#757575",
        "#546e7a", "#FFFFFF", "#000000"
    }.AsReadOnly();

    public static void Draw(App app)
    {
        var host = app.Host;
        var innerWidth = 380f; // Modal content width

        // This action will hold our state-changing logic so it can be executed
        // after the entire UI has been drawn for this frame.
        Action? deferredAction = null;

        UI.BeginVBoxContainer("tag_manage_vbox", new Vector2(10, 10), gap: 10f);

        // If a delete is pending, show confirmation UI instead of the main UI
        if (app.TagIdToDelete.HasValue)
        {
            var tagToDelete = app.AllTags.FirstOrDefault(t => t.Id == app.TagIdToDelete.Value);
            if (tagToDelete != null)
            {
                UI.Text("delete_header", "Confirm Deletion");
                UI.Separator(innerWidth);
                UI.WrappedText("delete_confirm_text", $"Are you sure you want to delete the tag '{tagToDelete.Name}'? This will remove it from {tagToDelete.FileCount} file(s) and cannot be undone.", new Vector2(innerWidth, 0));

                UI.BeginHBoxContainer("delete_confirm_buttons", UI.Context.Layout.GetCurrentPosition(), gap: 10f);
                if (UI.Button("delete_yes", "Yes, Delete"))
                {
                    // Defer the database action
                    deferredAction = () => {
                        app.DbManager.DeleteTag(app.TagIdToDelete.Value);
                        app.TagIdToDelete = null;
                        app.RefreshAllData();
                    };
                }
                if (UI.Button("delete_no", "Cancel"))
                {
                    app.TagIdToDelete = null; // This is safe to do immediately
                }
                UI.EndHBoxContainer();
            }
            else
            {
                app.TagIdToDelete = null; // Tag was not found, clear request
            }
        }
        else // Show the main tag management UI
        {
            UI.Text("manage_tags_header", "Manage Tags");
            UI.Separator(innerWidth);

            // --- New Tag Creation ---
            UI.BeginHBoxContainer("new_tag_hbox", UI.Context.Layout.GetCurrentPosition(), gap: 5f);
            UI.InputText("new_tag_input", ref app.NewTagName, new Vector2(innerWidth - 85, 28f), placeholderText: "New Tag Name");
            if (UI.Button("create_tag_btn", "Add Tag", new Vector2(80, 28)))
            {
                if (!string.IsNullOrWhiteSpace(app.NewTagName))
                {
                    // Defer the database action
                    deferredAction = () => {
                        app.DbManager.AddTag(app.NewTagName);
                        app.NewTagName = "";
                        app.RefreshAllData();
                    };
                }
            }
            UI.EndHBoxContainer();
            // --- End New Tag Creation ---

            UI.Separator(innerWidth);

            // --- Tag List ---
            UI.BeginScrollableRegion("tags_manage_scroll", new Vector2(innerWidth, 250), out var scrollInnerWidth);
            foreach (var tag in app.AllTags)
            {
                // *** THE FIX ***
                // Create a local copy of the loop variable. The closure for the deferred action
                // will capture this copy, not the loop variable itself.
                var currentTag = tag;

                UI.BeginVBoxContainer($"tag_vbox_wrapper_{currentTag.Id}", UI.Context.Layout.GetCurrentPosition(), gap: 2);

                UI.BeginHBoxContainer($"tag_manage_hbox_{currentTag.Id}", UI.Context.Layout.GetCurrentPosition(), gap: 5, verticalAlignment: VAlignment.Center, fixedRowHeight: 24f);

                var color = ParseColorHex(currentTag.ColorHex);
                var swatchTheme = StyleManager.Get<ButtonStylePack>("ColorSwatch");
                swatchTheme.FillColor = color;

                if (UI.Button($"color_swatch_{currentTag.Id}", "", new Vector2(24, 24), theme: swatchTheme))
                {
                    app.ActiveColorPickerTagId = app.ActiveColorPickerTagId == currentTag.Id ? null : currentTag.Id;
                }

                string emoji = currentTag.Emoji ?? "";
                var emojiInputResult = UI.InputText($"emoji_input_{currentTag.Id}", ref emoji, new Vector2(30, 24), maxLength: 4);
                if (emojiInputResult.ValueChanged)
                {
                    deferredAction = () =>
                    {
                        app.DbManager.UpdateTagEmoji(currentTag.Id, emoji);
                        app.RefreshAllData();
                    };
                }

                UI.Text($"tag_name_{currentTag.Id}", $"{currentTag.Name} ({currentTag.FileCount})", new Vector2(scrollInnerWidth - 160, 24));

                if (UI.Button($"rename_tag_btn_{currentTag.Id}", "Rename", new Vector2(60, 24), disabled: true)) { /* TODO */ }

                if (UI.Button($"delete_tag_btn_{currentTag.Id}", "X", new Vector2(24, 24)))
                {
                    app.TagIdToDelete = currentTag.Id;
                }
                UI.EndHBoxContainer();

                if (app.ActiveColorPickerTagId == currentTag.Id)
                {
                    string? newlySelectedColor = null;
                    UI.AutoPanel($"color_picker_panel_{currentTag.Id}", scrollInnerWidth, (innerWidth) =>
                    {
                        if (UI.ColorSelector($"picker_{currentTag.Id}", currentTag.ColorHex, ColorPalette, new Vector2(20, 20), out var tempNewColor, gap: 5f))
                        {
                            newlySelectedColor = tempNewColor;
                        }
                    });

                    if (newlySelectedColor is not null)
                    {
                        // Schedule the state change, using the captured `currentTag` variable.
                        deferredAction = () => {
                            app.DbManager.UpdateTagColor(currentTag.Id, newlySelectedColor);
                            app.RefreshAllData();
                            app.ActiveColorPickerTagId = null;
                        };
                    }
                }
                UI.EndVBoxContainer();
            }
            UI.EndScrollableRegion();

            UI.Separator(innerWidth);

            if (UI.Button("close_tags_modal_btn", "Close", new Vector2(80, 32)))
            {
                host.ModalWindowService.CloseModalWindow(0);
            }
        }

        UI.EndVBoxContainer();

        // Now that the entire UI for this frame has been processed, execute any pending action.
        deferredAction?.Invoke();
    }

    private static Color ParseColorHex(string hex)
    {
        if (!string.IsNullOrEmpty(hex) && hex.StartsWith("#") && hex.Length == 7)
        {
            try
            {
                byte r = Convert.ToByte(hex.Substring(1, 2), 16);
                byte g = Convert.ToByte(hex.Substring(3, 2), 16);
                byte b = Convert.ToByte(hex.Substring(5, 2), 16);
                return new Color(r, g, b, 255);
            }
            catch
            {
                return DefaultTheme.Accent;
            }
        }
        return DefaultTheme.Accent;
    }
}