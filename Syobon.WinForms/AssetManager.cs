using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using Syobon.Core;

namespace Syobon.WinForms;

/// <summary>
/// Loads external graphics (res/*.PNG), fonts (res/sazanami-gothic.ttf), and icon.ico
/// relative to the executable directory. Slices sprites safely (clipping out-of-bounds
/// coordinates from loadg.cpp) and caches horizontally mirrored variants.
/// </summary>
public sealed class AssetManager : IDisposable
{
    private readonly Bitmap?[] _mgrap = new Bitmap?[GameConstants.MgrapSlots];
    private readonly Bitmap?[,] _grap = new Bitmap?[GameConstants.GrapSlots, GameConstants.GrapGroups];
    private readonly Bitmap?[,] _grapFlipped = new Bitmap?[GameConstants.GrapSlots, GameConstants.GrapGroups];
    private readonly Bitmap?[,] _grapVertFlipped = new Bitmap?[GameConstants.GrapSlots, GameConstants.GrapGroups];
    private readonly PrivateFontCollection _fonts = new PrivateFontCollection();
    private readonly Dictionary<int, Font> _fontCache = new Dictionary<int, Font>();
    private readonly List<string> _warnings = new List<string>();
    private FontFamily? _loadedFamily;
    private bool _disposed;

    public Icon? AppIcon { get; private set; }
    public int LoadedSheetCount { get; private set; }
    public int LoadedSpriteCount { get; private set; }
    public IReadOnlyList<string> Warnings => _warnings;

    public void LoadAll(string baseDirectory, GameState state)
    {
        Color colorKey = Color.FromArgb(
            GameConstants.ColorKeyR,
            GameConstants.ColorKeyG,
            GameConstants.ColorKeyB);

        // External window icon (not embedded in .exe)
        string iconPath = AssetManifest.Resolve(baseDirectory, AssetManifest.IconFile);
        if (File.Exists(iconPath))
        {
            try
            {
                AppIcon = new Icon(iconPath);
            }
            catch (Exception ex)
            {
                _warnings.Add($"Failed to load {AssetManifest.IconFile}: {ex.Message}");
            }
        }
        else
        {
            _warnings.Add($"Missing icon: {AssetManifest.IconFile}");
        }

        // Font (res/sazanami-gothic.ttf)
        string fontPath = AssetManifest.Resolve(baseDirectory, AssetManifest.FontFile);
        if (File.Exists(fontPath))
        {
            try
            {
                _fonts.AddFontFile(fontPath);
                if (_fonts.Families.Length > 0)
                {
                    _loadedFamily = _fonts.Families[0];
                }
            }
            catch (Exception ex)
            {
                _warnings.Add($"Failed to load font {AssetManifest.FontFile}: {ex.Message}");
            }
        }
        else
        {
            _warnings.Add($"Missing font: {AssetManifest.FontFile}");
        }

        // Raw sprite sheets (mgrap[])
        foreach (var kv in AssetManifest.SpriteSheets)
        {
            string sheetPath = AssetManifest.Resolve(baseDirectory, kv.Value);
            if (!File.Exists(sheetPath))
            {
                _warnings.Add($"Missing sprite sheet: {kv.Value}");
                continue;
            }

            try
            {
                // Copy into memory-backed bitmap so the file handle is released immediately.
                using var temp = new Bitmap(sheetPath);
                var copy = new Bitmap(temp.Width, temp.Height, PixelFormat.Format32bppArgb);
                using (var g = Graphics.FromImage(copy))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.DrawImageUnscaled(temp, 0, 0);
                }
                _mgrap[kv.Key] = copy;
                LoadedSheetCount++;
            }
            catch (Exception ex)
            {
                _warnings.Add($"Failed to load {kv.Value}: {ex.Message}");
            }
        }

        // Derived sprites (grap[i, j]) with safe bounds clipping & color-key transparency
        foreach (var slice in AssetManifest.SpriteSlices)
        {
            Bitmap? src = _mgrap[slice.SourceMgrap];
            if (src == null) continue;

            var sprite = SliceSprite(src, slice.X, slice.Y, slice.Width, slice.Height, colorKey);
            _grap[slice.Index, slice.Group]?.Dispose();
            _grap[slice.Index, slice.Group] = sprite;
            LoadedSpriteCount++;
        }

        // Populate enemy dimensions anx/any (loadg.cpp:171-186)
        for (int t = 0; t <= 140; t++)
        {
            Bitmap? spr = _grap[t, 3];
            if (spr != null)
            {
                state.Anx[t] = spr.Width * GameConstants.Scale;
                state.Any[t] = spr.Height * GameConstants.Scale;
            }
            else
            {
                state.Anx[t] = 0;
                state.Any[t] = 0;
            }
        }
        state.Anx[79] = 120 * 100;
        state.Any[79] = 15 * 100;
        state.Anx[85] = 25 * 100;
        state.Any[85] = 30 * 10 * 100;

        // Populate background dimensions ne/nf (loadg.cpp:190-200)
        for (int t = 0; t < 40; t++)
        {
            Bitmap? spr = _grap[t, 4];
            if (spr != null)
            {
                state.Ne[t] = spr.Width;
                state.Nf[t] = spr.Height;
            }
            else
            {
                state.Ne[t] = 0;
                state.Nf[t] = 0;
            }
        }
    }

    public Bitmap? GetSheet(int index) =>
        index >= 0 && index < _mgrap.Length ? _mgrap[index] : null;

    public Bitmap? GetSprite(int index, int group, bool mirror = false)
    {
        if (index < 0 || index >= GameConstants.GrapSlots || group < 0 || group >= GameConstants.GrapGroups)
        {
            return null;
        }

        Bitmap? normal = _grap[index, group];
        if (!mirror || normal == null)
        {
            return normal;
        }

        Bitmap? flipped = _grapFlipped[index, group];
        if (flipped == null)
        {
            flipped = (Bitmap)normal.Clone();
            flipped.RotateFlip(RotateFlipType.RotateNoneFlipX);
            _grapFlipped[index, group] = flipped;
        }

        return flipped;
    }

    public Bitmap? GetSpriteVertFlipped(int index, int group)
    {
        if (index < 0 || index >= GameConstants.GrapSlots || group < 0 || group >= GameConstants.GrapGroups)
        {
            return null;
        }

        Bitmap? normal = _grap[index, group];
        if (normal == null)
        {
            return null;
        }

        Bitmap? flipped = _grapVertFlipped[index, group];
        if (flipped == null)
        {
            flipped = (Bitmap)normal.Clone();
            flipped.RotateFlip(RotateFlipType.Rotate180FlipNone);
            _grapVertFlipped[index, group] = flipped;
        }

        return flipped;
    }

    public Font GetFont(int pixelSize)
    {
        if (_fontCache.TryGetValue(pixelSize, out Font? cached))
        {
            return cached;
        }

        Font created;
        if (_loadedFamily != null)
        {
            created = new Font(_loadedFamily, pixelSize, FontStyle.Regular, GraphicsUnit.Pixel);
        }
        else
        {
            created = new Font("MS Gothic", pixelSize, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        _fontCache[pixelSize] = created;
        return created;
    }

    private static Bitmap SliceSprite(Bitmap src, int x, int y, int w, int h, Color colorKey)
    {
        var dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(dst))
        {
            g.Clear(Color.Transparent);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            // Clip to source bitmap bounds (loadg.cpp exceeds bounds on brock.PNG and haikei.PNG).
            int clipX = Math.Max(0, x);
            int clipY = Math.Max(0, y);
            int clipW = Math.Min(src.Width - clipX, w - (clipX - x));
            int clipH = Math.Min(src.Height - clipY, h - (clipY - y));
            if (clipW > 0 && clipH > 0)
            {
                var srcRect = new Rectangle(clipX, clipY, clipW, clipH);
                var dstRect = new Rectangle(clipX - x, clipY - y, clipW, clipH);
                g.DrawImage(src, dstRect, srcRect, GraphicsUnit.Pixel);
            }
        }

        dst.MakeTransparent(colorKey);
        return dst;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var font in _fontCache.Values)
        {
            font.Dispose();
        }
        _fontCache.Clear();
        _fonts.Dispose();

        for (int i = 0; i < _mgrap.Length; i++)
        {
            _mgrap[i]?.Dispose();
            _mgrap[i] = null;
        }

        for (int i = 0; i < GameConstants.GrapSlots; i++)
        {
            for (int j = 0; j < GameConstants.GrapGroups; j++)
            {
                _grap[i, j]?.Dispose();
                _grap[i, j] = null;
                _grapFlipped[i, j]?.Dispose();
                _grapFlipped[i, j] = null;
                _grapVertFlipped[i, j]?.Dispose();
                _grapVertFlipped[i, j] = null;
            }
        }

        AppIcon?.Dispose();
        AppIcon = null;
    }
}
