using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Small, cached, point-filtered UI artwork; no texture imports required.</summary>
public static class PixelUiSkin
{
    public static readonly Color Ink = new Color32(27, 19, 66, 255);
    public static readonly Color Lavender = new Color32(183, 153, 239, 255);
    public static readonly Color Gold = new Color32(255, 205, 48, 255);

    // Stage 8: use the actual static typefaces, not simulated bold.
    public enum TextWeight { Regular, Medium, SemiBold, Bold }
    private const string FontRoot = "Fonts/PixelifySans/PixelifySans-";
    private static readonly string[] FontNames = { "Regular", "Medium", "SemiBold", "Bold" };
    private static readonly TMP_FontAsset[] TmpFonts = new TMP_FontAsset[4];
    private static readonly Font[] LegacyFonts = new Font[4];
    private static readonly bool[] TmpFontLoadAttempted = new bool[4];
    private static readonly bool[] LegacyFontLoadAttempted = new bool[4];

    // Load only the requested family and weight; keep the asset across scenes.
    private static TMP_FontAsset GetTmpFont(int index)
    {
        if (!TmpFontLoadAttempted[index])
        {
            TmpFontLoadAttempted[index] = true;
            string path = FontRoot + FontNames[index] + " SDF";
            TmpFonts[index] = Resources.Load<TMP_FontAsset>(path);
            if (!TmpFonts[index])
                Debug.LogWarning($"[Hafiza] Missing TMP font: {path}. Using Regular or the original font.");
        }

        if (TmpFonts[index]) return TmpFonts[index];
        return index == 0 ? null : GetTmpFont(0);
    }

    private static Font GetLegacyFont(int index)
    {
        if (!LegacyFontLoadAttempted[index])
        {
            LegacyFontLoadAttempted[index] = true;
            string path = FontRoot + FontNames[index];
            LegacyFonts[index] = Resources.Load<Font>(path);
            if (!LegacyFonts[index])
                Debug.LogWarning($"[Hafiza] Missing Legacy font: {path}. Using Regular or the original font.");
        }

        if (LegacyFonts[index]) return LegacyFonts[index];
        return index == 0 ? null : GetLegacyFont(0);
    }

    private static readonly HashSet<TMP_FontAsset> WarmedTmpFonts = new HashSet<TMP_FontAsset>();
    private const string CommonGameCharacters =
        "Süre Hamle Skor Oyuncu Bot Sıra Sen İpucu Duraklat Devam Et Ana Menü Yeniden Başlat " +
        "Time Moves Score Player Turn You Hint Pause Resume Main Menu Restart 0123456789/.: sn sec";

    // Only warm already-loaded dynamic assets. Never force new font families
    // into memory or change static atlas assets. Missing glyphs retain TMP fallback.
    public static void PrewarmLoadedTmpFont(TextWeight weight)
    {
        var asset = TmpFonts[(int)weight];
        if (!asset || !asset.sourceFontFile || asset.atlasPopulationMode != AtlasPopulationMode.Dynamic)
            return;
        if (!WarmedTmpFonts.Add(asset)) return;
        if (!asset.HasCharacters(CommonGameCharacters))
            asset.TryAddCharacters(CommonGameCharacters);
    }

    public static void SetFont(Graphic graphic, TextWeight weight)
    {
        SetFont(graphic, weight, false);
    }

    // Button labels use the actual SemiBold typeface without first applying
    // simulated bold. Preserve the old bold fallback if no asset is available.
    private static void SetFont(Graphic graphic, TextWeight weight, bool buttonLabel)
    {
        if (!graphic) return;
        int index = (int)weight;
        if (graphic is TMP_Text tmp)
        {
            TMP_FontAsset asset = GetTmpFont(index);
            if (!asset)
            {
                if (buttonLabel && tmp.fontStyle != FontStyles.Bold)
                    tmp.fontStyle = FontStyles.Bold;
                return;
            }

            // A material from the former font can point to the wrong atlas.
            if (tmp.font != asset)
            {
                tmp.font = asset;
                tmp.fontSharedMaterial = asset.material;
            }

            FontStyles style = buttonLabel ? FontStyles.Normal : tmp.fontStyle & ~FontStyles.Bold;
            if (tmp.fontStyle != style) tmp.fontStyle = style;
            if (tmp.fontWeight != TMPro.FontWeight.Regular)
                tmp.fontWeight = TMPro.FontWeight.Regular;
        }
        else if (graphic is Text legacy)
        {
            Font asset = GetLegacyFont(index);
            if (!asset)
            {
                if (buttonLabel && legacy.fontStyle != FontStyle.Bold)
                    legacy.fontStyle = FontStyle.Bold;
                return;
            }

            if (legacy.font != asset) legacy.font = asset;
            // The imported TTF already carries the desired weight.
            FontStyle style = legacy.fontStyle;
            if (buttonLabel || style == FontStyle.Bold) style = FontStyle.Normal;
            else if (style == FontStyle.BoldAndItalic) style = FontStyle.Italic;
            if (legacy.fontStyle != style) legacy.fontStyle = style;
        }
    }

    private static Sprite frame, gear, backgroundPattern, checkmark, trophy;
    private static readonly Dictionary<int,Sprite> difficultyGrids = new Dictionary<int,Sprite>();
    private static readonly Dictionary<int,Sprite> hudIcons = new Dictionary<int,Sprite>();

    // White pixel masks tinted by the HUD theme. 0=clock, 1=cards,
    // 2=star, 3=player, 4=turn. Cached for reuse across scenes.
    public static Sprite HudIcon(int kind)
    {
        if(hudIcons.TryGetValue(kind,out var cached) && cached) return cached;
        string[] pixels;
        switch(kind)
        {
            case 0: pixels=new[]{
                "000111111000","001100001100","011000000110","110001000011",
                "100001000001","100001000001","100001110001","100000000001",
                "110000000011","011000000110","001100001100","000111111000"}; break;
            case 1: pixels=new[]{
                "001111110000","001000010000","001011011110","001010010010",
                "001011010010","001000010010","001111110010","000010010010",
                "000010110010","000010000010","000011111110","000000000000"}; break;
            case 2: pixels=new[]{
                "000001100000","000001100000","000011110000","000011110000",
                "111111111111","011111111110","001111111100","000111111000",
                "000111111000","001110011100","001100001100","001000000100"}; break;
            case 3: pixels=new[]{
                "000011110000","000111111000","000111111000","000111111000",
                "000011110000","000000000000","000111111000","001111111100",
                "011111111110","011111111110","011111111110","011111111110"}; break;
            default: pixels=new[]{
                "000000000000","000000100000","000000110000","000000111000",
                "111111111100","111111111110","111111111100","000000111000",
                "000000110000","000000100000","000000000000","000000000000"}; break;
        }
        var texture=Texture(12);
        for(int y=0;y<12;y++) for(int x=0;x<12;x++)
            texture.SetPixel(x,11-y,pixels[y][x]=='1' ? Color.white : Color.clear);
        texture.Apply(false, false);
        var sprite=Sprite.Create(texture,new Rect(0,0,12,12),Vector2.one*.5f,12);
        sprite.name="Pixel HUD Icon "+kind;
        hudIcons[kind]=sprite;
        return sprite;
    }

    /// <summary>Cached pixel-art preview of the actual rows and columns.</summary>
    public static Sprite DifficultyGrid(int rows,int columns)
    {
        int key=rows*100+columns;
        if(difficultyGrids.TryGetValue(key,out var cached) && cached) return cached;

        const int n=80, cardW=8, cardH=10, gap=2;
        var texture=Texture(n);
        texture.SetPixels32(new Color32[n*n]);
        int startX=(n-(columns*cardW+(columns-1)*gap))/2;
        int startY=(n-(rows*cardH+(rows-1)*gap))/2;
        Color edge=Ink;
        Color face=new Color32(105,79,161,255);
        Color shine=new Color32(195,172,244,255);
        Color shadow=new Color32(65,44,117,255);

        for(int row=0;row<rows;row++)
        for(int col=0;col<columns;col++)
        {
            int ox=startX+col*(cardW+gap);
            int oy=startY+row*(cardH+gap);
            for(int y=0;y<cardH;y++)
            for(int x=0;x<cardW;x++)
            {
                bool corner=(x==0 || x==cardW-1) && (y==0 || y==cardH-1);
                if(corner) continue;
                bool border=x==0 || x==cardW-1 || y==0 || y==cardH-1;
                Color color=border ? edge : y==cardH-2 ? shine : y==1 ? shadow : face;
                texture.SetPixel(ox+x,oy+y,color);
            }
            // Small bright marking gives every tile a face-down card look.
            texture.SetPixel(ox+3,oy+5,shine);
            texture.SetPixel(ox+4,oy+5,shine);
            texture.SetPixel(ox+4,oy+4,shine);
            texture.SetPixel(ox+3,oy+3,shine);
        }

        texture.Apply(false, true);
        var sprite=Sprite.Create(texture,new Rect(0,0,n,n),Vector2.one*.5f,n,0,SpriteMeshType.FullRect);
        sprite.name=$"Pixel Difficulty Grid {rows}x{columns}";
        difficultyGrids[key]=sprite;
        return sprite;
    }

    private static readonly Dictionary<string,Sprite> achievementIcons = new Dictionary<string,Sprite>();

    public static Sprite AchievementIcon(string key)
    {
        if(key==AchievementManager.FirstWin) return Trophy;
        if(achievementIcons.TryGetValue(key,out var cached) && cached) return cached;
        string[] pixels;
        switch(key)
        {
            case AchievementManager.NoHintWin: pixels=new[]{
                "0000000000000000","0000000000000000","0011000000000000","0011111111110000",
                "0001111111110000","0000111000110000","0000011100110000","0000001111110000",
                "0000000111100000","0000000111100000","0000000111110000","0000000000111000",
                "0000000110011100","0000000110001110","0000000000000110","0000000000000000"}; break;
            case AchievementManager.PerfectMemory: pixels=new[]{
                "0000000000000000","0000000000000000","0000000000000000","0001111111111000",
                "0001000000001000","0001000000011000","0111000000111110","0111011001111110",
                "0111011101101110","0111001111101110","0001001111001000","0001000110001000",
                "0001111111111000","0000000000000000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.FastPlayer: pixels=new[]{
                "0000000000000000","0000000011100000","0000000011100000","0000011111111100",
                "0000010000000100","0111010001000100","0000010001000100","0000010001000100",
                "1111010001111100","0000010000000100","0000010000000100","0011010000000100",
                "0000010000000100","0000011111111100","0000000000000000","0000000000000000"}; break;
            case AchievementManager.HardModeMaster: pixels=new[]{
                "0000000000000000","0000000000000000","0000000000000000","0011111111111110",
                "0011111111111110","0011000110000110","0011000110001110","0011100110001100",
                "0001100110001100","0001100110001100","0001110110011100","0000111000111000",
                "0000011101110000","0000001111100000","0000000111000000","0000000000000000"}; break;
            case AchievementManager.VeryHardModeConqueror: pixels=new[]{
                "0000000000000000","0000000000000000","0000000110000000","0000000111000000",
                "0011001111000110","0011101111101110","0011111101111110","0001111001111100",
                "0001111000111100","0001100000001100","0001110000011100","0000111111111000",
                "0000111111111000","0000111111110000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.BeatBot: pixels=new[]{
                "0000000000000000","0000001111000000","0000000110000000","0000000110000000",
                "0000000110000000","0001111111111000","0001000000001000","0001011001101000",
                "0111011001101110","0111000000001110","0111000000001110","0111001111001110",
                "0001000000001000","0001111111111000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.FlawlessMaster: pixels=new[]{
                "0000000000000000","0010000000000000","0111000000000000","0010000000000110",
                "0000000000001110","0000000000011100","0000000000011000","0000000000111000",
                "0011000001110000","0011100011100000","0001110011000000","0000111111001000",
                "0000011110011100","0000001100001000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.PerfectGame: pixels=new[]{
                "0000000000000000","0000000011000000","0000001111100000","0000011111110000",
                "0000111000111000","0011110000111100","0111100001111110","0111011001101110",
                "0011111111101100","0001111111011100","0000111111111000","0000111110110000",
                "0000011101110000","0000001111100000","0000000111100000","0000000011000000"}; break;
            case AchievementManager.LastBreath: pixels=new[]{
                "0000000000000000","0000000000000000","0001111111111000","0001111111111000",
                "0000110000011000","0000111000111000","0000011101110000","0000001111100000",
                "0000000111000000","0000001111100000","0000001101110000","0000011111110000",
                "0000111111111000","0001111111111000","0001111111111000","0000000000000000"}; break;
            case AchievementManager.MoveMaster: pixels=new[]{
                "0000000110000000","0000000110000000","0011111111111100","0010000110000100",
                "0010000000000100","0010011111100100","0010010000100100","1111010000101111",
                "1111010000101111","0010010000100100","0010011111100100","0010000000000100",
                "0010000110000100","0011111111111100","0000000110000000","0000000110000000"}; break;
            case AchievementManager.LastResort: pixels=new[]{
                "0000000000000000","0000000000000000","0011111111000000","0010000001000000",
                "0010000001000000","0010001111111100","0010001001000100","0010001001100100",
                "0010001011110100","0010001011110100","0010001001100100","0010001001100100",
                "0011111111000100","0000001000000100","0000001111111100","0000000000000000"}; break;
            case AchievementManager.AllDifficultiesMaster: pixels=new[]{
                "0000000000000000","0000000000000000","0011111001111100","0010001001000100",
                "0010101001010100","0010001001000100","0011111001111100","0000000000000000",
                "0000000000000000","0011111001111100","0010001001000100","0010101001010100",
                "0010001001000100","0011111001111100","0000000000000000","0000000000000000"}; break;
            case AchievementManager.ThemeCollector: pixels=new[]{
                "0000000000000000","0000001111000000","0000001111000000","0011111111111100",
                "0010000000000100","0010111001110100","0010111001110100","0010111001110100",
                "0010000000000100","0010111001110100","0010111001110100","0010000000000100",
                "0011111111111100","0000000000000000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.ThemeMaster: pixels=new[]{
                "0000000000000000","0000000000000000","0000011000011000","0000111100111000",
                "0000111111111100","0000110111101100","0001110011001100","0011100000001110",
                "0011000000000110","0011111111111110","0001100110011000","0001100110011000",
                "0001111111111000","0000000000000000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.DarkMemory: pixels=new[]{
                "0000000000000000","0000000000000000","0000111100000100","0001111100001110",
                "0011111100000100","0011111100000000","0011111100000000","0011111100000000",
                "0011111100000000","0011111100000000","0011111110000000","0011111111110000",
                "0001111111100000","0000111111000000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.NoPreviewWin: pixels=new[]{
                "0000000000000000","0110000000000000","0111000000000000","0011111111110000",
                "0001111111111000","0001111000011100","0011111111001110","0111001111000111",
                "0111001111000111","0011100011101110","0001110001111100","0000111111111000",
                "0000011111111100","0000000000001110","0000000000000110","0000000000000000"}; break;
            case AchievementManager.HardPath: pixels=new[]{
                "0000000000000000","0000000000110000","0000000000111000","0000000000011100",
                "0000000011111110","0000000011111110","0000000011011100","0000000011111000",
                "0000111111110000","0000111111000000","0000110000000000","0000110000000000",
                "0111110000000000","0111110000000000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.FlawlessBotWin: pixels=new[]{
                "0000000000001000","0000000000011100","0000000000001000","0000000000000000",
                "0000001100000000","0000001100000000","0011111111111000","0010000000001000",
                "0110110001101000","0110110001101000","0110000000001000","0010000000001000",
                "0010001110001000","0011111111111000","0000000000000000","0000000000000000"}; break;
            case AchievementManager.DuelWinner: pixels=new[]{
                "0000000000000000","0111000000001110","0111000000001110","0111100000011110",
                "0001110000111000","0000111001110000","0000011111100000","0000001111000000",
                "0000001111000000","0110011111100011","0111111001110111","0011110000111110",
                "0001110000011100","0000111000111000","0000011000110000","0000000000000000"}; break;
            case AchievementManager.FifthWin: pixels=new[]{
                "0000000000000000","0010000000000100","0000111111110000","0000111111110000",
                "0000110000000000","0000110000000000","0000110000000000","0000111111100000",
                "0000111111110000","0000000000110000","0000000000110000","0000000000110000",
                "0000111111110000","0000111111110000","0000000000000000","0000000000000000"}; break;
            default: return HudIcon(2);
        }
        var texture=Texture(16);
        for(int y=0;y<16;y++) for(int x=0;x<16;x++)
            texture.SetPixel(x,15-y,pixels[y][x]=='1' ? Color.white : Color.clear);
        texture.Apply(false, false);
        var sprite=Sprite.Create(texture,new Rect(0,0,16,16),Vector2.one*.5f,16);
        sprite.name="Pixel "+key;
        achievementIcons[key]=sprite;
        return sprite;
    }

    // Result icons reuse the same point-filtered white-mask style as the HUD.
    private static readonly Dictionary<int,Sprite> resultIcons = new Dictionary<int,Sprite>();
    public static Sprite ResultIcon(int kind)
    {
        if(kind==2 || kind==4) return Trophy;
        if(resultIcons.TryGetValue(kind,out var cached) && cached) return cached;
        string[] pixels;
        if(kind==1) pixels=new[]{
            "000000000000","011100001110","011100001110","011100001110",
            "011100001110","011100001110","011100001110","011100001110",
            "011100001110","011100001110","011100001110","000000000000"};
        else if(kind==3) pixels=new[]{
            "000000000000","110000000011","111000000111","011100001110",
            "001110011100","000111111000","000111111000","001110011100",
            "011100001110","111000000111","110000000011","000000000000"};
        else pixels=new[]{
            "000000000000","000000000000","000000000000","111111111111",
            "111111111111","000000000000","000000000000","111111111111",
            "111111111111","000000000000","000000000000","000000000000"};
        var texture=Texture(12);
        for(int y=0;y<12;y++) for(int x=0;x<12;x++)
            texture.SetPixel(x,11-y,pixels[y][x]=='1' ? Color.white : Color.clear);
        texture.Apply(false, false);
        var sprite=Sprite.Create(texture,new Rect(0,0,12,12),Vector2.one*.5f,12);
        sprite.name="Pixel Result Icon "+kind;
        resultIcons[kind]=sprite;
        return sprite;
    }

    public static Sprite Trophy
    {
        get
        {
            if(trophy) return trophy;
            string[] pixels={
                "0000000000000000",
                "0011111111111100",
                "1111111111111111",
                "1101111111111011",
                "1101111111111011",
                "0111111111111110",
                "0011111111111100",
                "0001111111111000",
                "0000111111110000",
                "0000011111100000",
                "0000001111000000",
                "0000001111000000",
                "0000001111000000",
                "0000111111110000",
                "0001111111111000",
                "0000000000000000"
            };
            var texture=Texture(16);
            for(int y=0;y<16;y++)
            for(int x=0;x<16;x++)
                texture.SetPixel(x,15-y,pixels[y][x]=='1' ? Color.white : Color.clear);
            texture.Apply(false, false);
            trophy=Sprite.Create(texture,new Rect(0,0,16,16),Vector2.one*.5f,16);
            trophy.name="Pixel Score Trophy";
            return trophy;
        }
    }

    // Gold icons stay yellow in light mode; a one-texel outline preserves contrast.
    // Cache the derived sprites so theme/achievement refreshes do not allocate textures.
    private static readonly Dictionary<Sprite, Sprite> lightGoldIcons = new Dictionary<Sprite, Sprite>();

    public static void GoldIcon(Image image, Sprite mask, bool dark)
    {
        if (!image || !mask) return;
        image.sprite = dark ? mask : OutlinedGoldIcon(mask);
        image.color = dark ? Gold : Color.white;
    }

    private static Sprite OutlinedGoldIcon(Sprite mask)
    {
        if (lightGoldIcons.TryGetValue(mask, out var cached) && cached) return cached;
        // The supplied masks are readable, point-filtered runtime textures.
        Rect rect = mask.rect;
        int width = Mathf.RoundToInt(rect.width), height = Mathf.RoundToInt(rect.height);
        int sourceX = Mathf.RoundToInt(rect.x), sourceY = Mathf.RoundToInt(rect.y);
        Color32[] source = mask.texture.GetPixels32();
        int sourceWidth = mask.texture.width;
        int w = width + 2, h = height + 2;
        var pixels = new Color32[w * h];
        var outline = new Color32(98, 66, 15, 255);
        Color32 fill = Gold;
        // First expand the silhouette by one pixel in all directions.
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            if (source[(sourceY + y) * sourceWidth + sourceX + x].a == 0) continue;
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                pixels[(y + 1 + dy) * w + x + 1 + dx] = outline;
        }
        // Restore the original mask in gold, keeping the outline behind it.
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            if (source[(sourceY + y) * sourceWidth + sourceX + x].a == 0) continue;
            pixels[(y + 1) * w + x + 1] = fill;
        }
        var texture = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        var sprite = Sprite.Create(texture, new Rect(0, 0, w, h), Vector2.one * .5f,
            mask.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        sprite.name = mask.name + " (Outlined Gold)";
        lightGoldIcons[mask] = sprite;
        return sprite;
    }

    public static Sprite Frame
    {
        get
        {
            if (frame != null) return frame;
            const int n = 24;
            var texture = Texture(n);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                int edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(n - 1 - x, n - 1 - y));
                bool corner = (x < 3 || x >= n - 3) && (y < 3 || y >= n - 3);
                Color color = corner ? Color.clear : edge < 2 ? new Color(.16f,.12f,.30f) :
                    edge < 4 ? (y < n / 2 ? new Color(.55f,.45f,.72f) : Color.white) :
                    y < 6 ? new Color(.72f,.65f,.85f) : new Color(.94f,.91f,1f);
                texture.SetPixel(x,y,color);
            }
            texture.Apply(false, true);
            frame = Sprite.Create(texture, new Rect(0,0,n,n), Vector2.one*.5f, 100, 0,
                SpriteMeshType.FullRect, new Vector4(6,6,6,6));
            frame.name = "Pixel UI Frame";
            return frame;
        }
    }

    public static Sprite Gear
    {
        get
        {
            if (gear != null) return gear;
            string[] pixels = {
                "00000111100000", "00000111100000", "00111111111100", "00111111111100",
                "00111000011100", "11110000001111", "11110000001111", "11110000001111",
                "11110000001111", "00111000011100", "00111111111100", "00111111111100",
                "00000111100000", "00000111100000" };
            var texture = Texture(14);
            for(int y=0;y<14;y++) for(int x=0;x<14;x++)
                texture.SetPixel(x,13-y,pixels[y][x]=='1' ? Ink : Color.clear);
            texture.Apply(false, true);
            gear = Sprite.Create(texture,new Rect(0,0,14,14),Vector2.one*.5f,14,0,SpriteMeshType.FullRect);
            gear.name = "Pixel Settings Gear";
            return gear;
        }
    }

    public static Sprite BackgroundPattern
    {
        get
        {
            if (backgroundPattern != null) return backgroundPattern;
            const int n = 16;
            var texture = new Texture2D(n, n, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                hideFlags = HideFlags.DontSave
            };
            var clear = new Color32(255, 255, 255, 0);
            var soft = new Color32(255, 255, 255, 180);
            var accent = new Color32(255, 255, 255, 255);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                // Subtle pixel-art diamond & dot motif that tiles cleanly at low opacity.
                int dx = Mathf.Abs(x - 4);
                int dy = Mathf.Abs(y - 4);
                bool diamond = dx + dy == 2;
                bool dot = (x == 12 && y == 12) || (x == 4 && y == 4);
                texture.SetPixel(x, y, dot ? accent : diamond ? soft : clear);
            }
            texture.Apply(false, true);
            backgroundPattern = Sprite.Create(texture, new Rect(0, 0, n, n), Vector2.one * .5f, 16, 0, SpriteMeshType.FullRect);
            backgroundPattern.name = "Pixel Background Pattern";
            return backgroundPattern;
        }
    }

    public static Sprite Checkmark
    {
        get
        {
            if (checkmark != null) return checkmark;
            string[] pixels = {
                "000000000000",
                "000000000010",
                "000000000111",
                "000000001110",
                "000000011100",
                "010000111000",
                "111001110000",
                "011111100000",
                "001111000000",
                "000110000000",
                "000000000000",
                "000000000000"
            };
            var texture = Texture(12);
            for (int y = 0; y < 12; y++)
            for (int x = 0; x < 12; x++)
                texture.SetPixel(x, 11 - y, pixels[y][x] == '1' ? Color.white : Color.clear);
            texture.Apply(false, true);
            checkmark = Sprite.Create(texture, new Rect(0, 0, 12, 12), Vector2.one * .5f, 12, 0, SpriteMeshType.FullRect);
            checkmark.name = "Pixel Checkmark";
            return checkmark;
        }
    }

    // Display-only sprites release CPU pixel data after upload. Icon masks remain
    // readable because OutlinedGoldIcon builds light-theme variants on demand.
    private static Texture2D Texture(int size) => new Texture2D(size,size,TextureFormat.RGBA32,false)
    { filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp, hideFlags=HideFlags.DontSave };

    public static void Panel(Image image, Color color)
    {
        if (!image) return;
        image.sprite=Frame;
        image.type=Image.Type.Sliced;
        image.pixelsPerUnitMultiplier=.55f;
        image.color=color;
    }

    public static void Button(Button button, bool primary)
    {
        Button(button,primary ? Gold : Lavender);
    }

    // Custom button colors are used by the difficulty screen only.
    // Its generated labels are laid out separately from normal button labels.
    public static void Button(Button button,Color baseColor,bool styleText=true)
    {
        if(!button) return;
        Panel(button.GetComponent<Image>(), Color.white);
        var colors = button.colors;
        colors.normalColor = baseColor;
        colors.highlightedColor = Color.Lerp(baseColor, Color.white, 0.25f);
        colors.pressedColor = Color.Lerp(baseColor, Ink, 0.28f);
        colors.selectedColor = Color.Lerp(baseColor, Color.white, 0.12f);
        colors.disabledColor = new Color(baseColor.r * 0.65f, baseColor.g * 0.65f, baseColor.b * 0.65f, 0.75f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.05f;
        button.colors = colors;
        button.transition = Selectable.Transition.ColorTint;
        if (!button.GetComponent<PixelButtonFeedback>())
            button.gameObject.AddComponent<PixelButtonFeedback>();
        if(!styleText) return;
        foreach(var text in button.GetComponentsInChildren<TMP_Text>(true))
        {
            text.color=Ink; text.enableAutoSizing=true; text.fontSizeMin=16; text.fontSizeMax=28;
            text.alignment=TextAlignmentOptions.Center;
            text.raycastTarget=false;
            Inset(text.rectTransform);
            SetFont(text, TextWeight.SemiBold, true);
        }
        foreach(var text in button.GetComponentsInChildren<Text>(true))
        {
            text.color=Ink; text.resizeTextForBestFit=true; text.resizeTextMinSize=16;
            text.resizeTextMaxSize=28; text.alignment=TextAnchor.MiddleCenter;
            text.raycastTarget=false; Inset(text.rectTransform);
            SetFont(text, TextWeight.SemiBold, true);
        }
    }

    // Presentation only. Track layout-owned base scale separately from the feedback multiplier.
    private sealed class PixelButtonFeedback : MonoBehaviour, IPointerEnterHandler,
        IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private Button button;
        private Vector3 baseScale, appliedScale;
        private float multiplier = 1f, targetScale = 1f, startMultiplier = 1f, transitionElapsed;
        private bool hovered, pressed;

        private void OnEnable()
        {
            button = GetComponent<Button>();
            baseScale = appliedScale = transform.localScale;
            multiplier = targetScale = startMultiplier = 1f;
            transitionElapsed = 0f;
            hovered = pressed = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!Application.isMobilePlatform) hovered = true;
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && button && button.IsInteractable())
                pressed = true;
        }
        public void OnPointerUp(PointerEventData eventData) { pressed = false; }
        public void OnPointerExit(PointerEventData eventData) { hovered = pressed = false; }
        private void OnApplicationFocus(bool focused) { if (!focused) hovered = pressed = false; }

        private void LateUpdate()
        {
            // Layout passes may replace localScale while the pointer is over the button.
            if (transform.localScale != appliedScale) baseScale = transform.localScale;
            if (!button || !button.IsInteractable() || !Application.isFocused) hovered = pressed = false;
            if (!GameSettings.SpatialMotionEnabled)
            {
                multiplier = targetScale = startMultiplier = 1f;
                transitionElapsed = 0f;
                transform.localScale = appliedScale = baseScale;
                return;
            }
            float target = pressed ? .96f : hovered ? 1.025f : 1f;
            float duration = pressed ? .08f : .1f;
            if (targetScale != target)
            {
                startMultiplier = multiplier;
                targetScale = target;
                transitionElapsed = 0f;
            }
            transitionElapsed = Mathf.Min(duration, transitionElapsed + Time.unscaledDeltaTime);
            multiplier = Mathf.SmoothStep(startMultiplier, targetScale, transitionElapsed / duration);
            Vector3 next = baseScale * multiplier;
            if (transform.localScale != next) transform.localScale = next;
            appliedScale = next;
        }

        private void OnDisable()
        {
            if (transform.localScale == appliedScale) transform.localScale = baseScale;
            hovered = pressed = false;
            multiplier = 1f;
        }
    }

    private static void Inset(RectTransform rect)
    {
        rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one;
        rect.offsetMin=new Vector2(16,8); rect.offsetMax=new Vector2(-16,-8);
    }

    public static void Card(Card card)
    {
        Panel(card.GetComponent<Image>(), GameSettings.SelectedVisualTheme==VisualTheme.Dark
            ? Lavender : new Color32(226,211,252,255));
        if(card.iconBack) card.iconBack.color=Color.white;
        if(card.iconFront) card.iconFront.color=Color.white;
    }

    public static void Slider(Slider slider, bool dark)
    {
        if (!slider) return;
        var bg = slider.transform.Find("Background")?.GetComponent<Image>();
        Panel(bg, dark ? new Color32(43, 31, 82, 255) : new Color32(114, 96, 158, 255));

        var fill = slider.fillRect ? slider.fillRect.GetComponent<Image>() : null;
        if (fill) Panel(fill, Gold);

        var handle = slider.handleRect ? slider.handleRect.GetComponent<Image>() : null;
        if (handle)
        {
            Panel(handle, Color.white);
            slider.handleRect.sizeDelta = new Vector2(22, 32);
            var colors = slider.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.96f, 0.78f, 1f);
            colors.pressedColor = new Color(0.82f, 0.78f, 0.90f, 1f);
            colors.selectedColor = Color.white;
            colors.fadeDuration = 0.05f;
            slider.colors = colors;
            slider.transition = Selectable.Transition.ColorTint;
        }
    }

    // Stage 11: shared by layout and skin refresh, so switching profiles or
    // themes restores the correct size without changing Toggle state or callbacks.
    public static void ResizeToggle(Toggle toggle, bool phone)
    {
        if (!toggle) return;
        var bg = toggle.transform.Find("Background") as RectTransform;
        if (!bg) return;
        bg.sizeDelta = Vector2.one * (phone ? 44f : 34f);
        var check = bg.Find("Checkmark") as RectTransform;
        if (check) check.sizeDelta = Vector2.one * (phone ? 30f : 22f);
    }

    public static void Toggle(Toggle toggle, Color textColor)
    {
        if (!toggle) return;
        var bg = toggle.transform.Find("Background")?.GetComponent<Image>();
        if (bg)
        {
            Panel(bg, Color.white);
            toggle.targetGraphic = bg;
            var colors = toggle.colors;
            colors.normalColor = Lavender;
            colors.highlightedColor = Color.Lerp(Lavender, Color.white, 0.25f);
            colors.pressedColor = Color.Lerp(Lavender, Ink, 0.28f);
            colors.selectedColor = Lavender;
            colors.fadeDuration = 0.05f;
            toggle.colors = colors;
            toggle.transition = Selectable.Transition.ColorTint;

            var check = bg.transform.Find("Checkmark")?.GetComponent<Image>();
            if (check)
            {
                check.sprite = Checkmark;
                check.type = Image.Type.Simple;
                check.preserveAspect = true;
                check.color = Gold;
                check.raycastTarget = false;
                var crt = check.rectTransform;
                crt.anchorMin = new Vector2(0.5f, 0.5f);
                crt.anchorMax = new Vector2(0.5f, 0.5f);
                crt.pivot = new Vector2(0.5f, 0.5f);
                crt.anchoredPosition = Vector2.zero;
                crt.sizeDelta = new Vector2(22, 22);
            }
        }
        foreach (var tmp in toggle.GetComponentsInChildren<TMP_Text>(true))
        {
            tmp.color = textColor;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.raycastTarget = false;
        }
        foreach (var legacy in toggle.GetComponentsInChildren<Text>(true))
        {
            legacy.color = textColor;
            legacy.alignment = TextAnchor.MiddleLeft;
            legacy.raycastTarget = false;
        }
    }
}
