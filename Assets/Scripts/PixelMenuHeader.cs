using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Localized bitmap lettering and the game's own card characters.</summary>
public class PixelMenuHeader : MonoBehaviour
{
    private Image title;
    private static Sprite brandLogo;
    private readonly List<Image> cardFrames = new List<Image>();
    private Language language;
    private static readonly Dictionary<Language, Sprite> TitleSprites = new Dictionary<Language, Sprite>(2);
    private static readonly Sprite[] MenuArt = new Sprite[3];
    private static readonly Dictionary<char,string> Glyphs = new Dictionary<char,string>
    {
        {'H',"10001/10001/10001/11111/10001/10001/10001"},
        {'A',"01110/10001/10001/11111/10001/10001/10001"},
        {'F',"11111/10000/10000/11110/10000/10000/10000"},
        {'I',"11111/00100/00100/00100/00100/00100/11111"},
        {'Z',"11111/00001/00010/00100/01000/10000/11111"},
        {'O',"01110/10001/10001/10001/10001/10001/01110"},
        {'Y',"10001/10001/01010/00100/00100/00100/00100"},
        {'U',"10001/10001/10001/10001/10001/10001/01110"},
        {'N',"10001/11001/11001/10101/10011/10011/10001"},
        {'M',"10001/11011/10101/10101/10001/10001/10001"},
        {'E',"11111/10000/10000/11110/10000/10000/11111"},
        {'R',"11110/10001/10001/11110/10100/10010/10001"},
        {'G',"01110/10001/10000/10111/10001/10001/01110"}
    };

    public static void Create(RectTransform parent)
    {
        var header=parent.gameObject.AddComponent<PixelMenuHeader>();
        header.title=MakeImage(parent,"PixelTitle");
        SetRect(header.title.rectTransform,0,39,610,106);
        string[] names={"Cat","Strawberry","Smile"};
        for(int i=0;i<3;i++)
        {
            var card=MakeImage(parent,"HeaderCard"+names[i]);
            SetRect(card.rectTransform,(i-1)*100,-52,76,76);
            header.cardFrames.Add(card);

            var image=MakeImage(card.transform,"Header"+names[i]);
            if(!MenuArt[i]) MenuArt[i]=Resources.Load<Sprite>("MenuArt/"+names[i]);
            image.sprite=MenuArt[i];
            SetRect(image.rectTransform,0,0,58,58);
        }
        header.RefreshTitle();
        header.RefreshTheme();
    }

    public void RefreshTheme()
    {
        Color cardColor = GameSettings.SelectedVisualTheme == VisualTheme.Dark
            ? PixelUiSkin.Lavender
            : new Color32(226, 211, 252, 255);
        foreach (var card in cardFrames)
            PixelUiSkin.Panel(card, cardColor);
    }

    private static Image MakeImage(Transform parent,string name)
    {
        var image=new GameObject(name,typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent,false);image.raycastTarget=false;image.preserveAspect=true;
        return image;
    }
    private static void SetRect(RectTransform r,float x,float y,float w,float h)
    {
        r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;
        r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);
    }
    private void LateUpdate()
    {
        if(language!=GameSettings.SelectedLanguage) RefreshTitle();
    }
    private void RefreshTitle()
    {
        language=GameSettings.SelectedLanguage;
        if (!brandLogo)
        {
            var texture = Resources.Load<Texture2D>("Branding/MemoryMZLogo");

            if (texture)
            {
                brandLogo = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    Vector2.one * 0.5f,
                    100f,
                    0,
                    SpriteMeshType.FullRect
                );

                brandLogo.name = "MemoryMZ Logo";
            }
        }

        if (brandLogo)
        {
            title.sprite = brandLogo;
            return;
        }

        string text = "MEMORYMZ";
        // Reuse the same bitmap on scene return and language changes.
        Language cacheKey=language==Language.English ? Language.English : Language.Turkish;
        if(TitleSprites.TryGetValue(cacheKey,out var cached) && cached)
        {
            title.sprite=cached;
            return;
        }
        int width=text.Length*6+4, height=13;
        var titleTexture=new Texture2D(width,height,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};
        var pixels=new Color[width*height];
        var filled=new List<Vector2Int>();
        for(int i=0;i<text.Length;i++)
        {
            if(!Glyphs.TryGetValue(text[i],out string glyph)) continue;
            string[] rows=glyph.Split('/');
            for(int y=0;y<7;y++) for(int x=0;x<5;x++)
                if(rows[y][x]=='1') filled.Add(new Vector2Int(i*6+x+2,10-y));
        }
        foreach(var p in filled)
            for(int y=-2;y<=1;y++) for(int x=-1;x<=1;x++)
                pixels[(p.y+y)*width+p.x+x]=PixelUiSkin.Ink;
        foreach(var p in filled) pixels[p.y*width+p.x]=p.y>7?Color.white:new Color32(222,207,255,255);
        titleTexture.SetPixels(pixels);titleTexture.Apply();
        var titleSprite=Sprite.Create(titleTexture,new Rect(0,0,width,height),Vector2.one*.5f,1);
        titleSprite.name="Pixel Menu Title "+cacheKey;
        TitleSprites[cacheKey]=titleSprite;
        title.sprite=titleSprite;
    }
}
