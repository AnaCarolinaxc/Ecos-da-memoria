using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameTutorial : MonoBehaviour
{
    static readonly Color Navy = new Color32(23, 43, 75, 255);
    static readonly Color Blue = new Color32(38, 90, 165, 255);
    static readonly Vector2 BoardSize = new Vector2(960, 1050);

    [SerializeField] Sprite backArrow;
    [SerializeField] Sprite helpBackground;
    [SerializeField] Sprite memoryCard;
    [SerializeField] Sprite memoryBack;
    [SerializeField] Sprite wordTile;
    [SerializeField] Sprite orderBall;
    [SerializeField] OrderBoard orderPhysics;
    static readonly UnityEngine.Rect OrderArena = new UnityEngine.Rect(-465, -500, 930, 640);
    readonly List<OrderBall> fallingBalls = new List<OrderBall>();
    float orderAccumulator;
    [SerializeField] Texture2D puzzleExample;
    [SerializeField] Sprite puzzleSelectionOutline;

    [SerializeField] Image[] gameBackgrounds;

    RectTransform panel;
    [Header("Narrações do tutorial")]
    [SerializeField] AudioClip memoryNarration;
    [SerializeField] AudioClip puzzleNarration;
    [SerializeField] AudioClip wordNarration;
    [SerializeField] AudioClip orderNarration;

    readonly RectTransform[] pages = new RectTransform[4];
    readonly RectTransform[] boards = new RectTransform[4];
    readonly Func<IEnumerator>[] demonstrations = new Func<IEnumerator>[4];
    AudioSource narration;
    Coroutine animationRoutine;
    RectTransform next;
    UIRouter router;
    int page;

    void Awake()
    {
        router = GetComponent<MuteButton>().router;
        var mute = (RectTransform)transform;
        var help = CreateButton("?", mute.parent, Open);
        help.anchorMin = mute.anchorMin;
        help.anchorMax = mute.anchorMax;
        help.pivot = mute.pivot;
        help.sizeDelta = new Vector2(90, 90);
        help.GetComponent<Image>().sprite = helpBackground;
        help.GetComponentInChildren<TMP_Text>().fontSize = 56;
        help.anchoredPosition = mute.anchoredPosition - Vector2.right * (mute.rect.width * 0.5f + help.sizeDelta.x * 0.5f + 20);
    }

    void OnDisable()
    {
        StopPage();
        if (panel != null)
            panel.gameObject.SetActive(false);
    }

    void Open()
    {
        if (panel == null)
            Build();

        if (router != null)
            router.StopUI();

        panel.SetAsLastSibling();
        panel.gameObject.SetActive(true);
        ShowPage(0);
    }

    void Back()
    {
        if (page > 0)
        {
            ShowPage(page - 1);
            return;
        }

        StopPage();
        panel.gameObject.SetActive(false);
        if (router != null)
            router.PlayUI(router.selectSound);
    }

    void Update()
    {
        if (orderPhysics != null && fallingBalls.Count > 0)
            orderPhysics.AdvancePhysics(fallingBalls, OrderArena, Time.unscaledDeltaTime, ref orderAccumulator);
    }

    void StopPage()
    {
        fallingBalls.Clear();
        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }

        if (narration != null)
            narration.Stop();
    }

    void ShowPage(int index)
    {
        StopPage();
        pages[page].gameObject.SetActive(false);
        page = index;
        pages[page].gameObject.SetActive(true);
        next.gameObject.SetActive(page < pages.Length - 1);

        narration.clip = page switch
        {
            0 => memoryNarration,
            1 => puzzleNarration,
            2 => wordNarration,
            _ => orderNarration
        };
        if (narration.clip != null)
            narration.Play();

        Canvas.ForceUpdateCanvases();
        var board = boards[page];
        var area = ((RectTransform)board.parent).rect;
        float scale = Mathf.Min(1f, area.width / BoardSize.x, area.height / BoardSize.y);
        board.localScale = new Vector3(scale, scale, 1f);
        animationRoutine = StartCoroutine(demonstrations[page]());
    }

    static IEnumerator Move(RectTransform first, Vector2 target, RectTransform second = null)
    {
        Vector2 start = first.anchoredPosition;
        for (float elapsed = 0; elapsed < 0.45f; elapsed += Time.unscaledDeltaTime)
        {
            float progress = Mathf.SmoothStep(0, 1, elapsed / 0.45f);
            first.anchoredPosition = Vector2.Lerp(start, target, progress);
            if (second != null)
                second.anchoredPosition = Vector2.Lerp(target, start, progress);
            yield return null;
        }

        first.anchoredPosition = target;
        if (second != null)
            second.anchoredPosition = start;
    }

    void Build()
    {
        panel = Rect("Tutorial dos jogos", transform.parent);
        Stretch(panel, Vector2.zero, Vector2.zero);
        panel.gameObject.AddComponent<Image>().color = new Color32(246, 249, 255, 255);

        var title = Label("Como jogar", panel, 58, Navy, TextAlignmentOptions.Center);
        title.fontStyle = FontStyles.Bold;
        title.rectTransform.anchorMin = new Vector2(0, 1);
        title.rectTransform.anchorMax = Vector2.one;
        title.rectTransform.offsetMin = new Vector2(240, -164);
        title.rectTransform.offsetMax = new Vector2(-240, -58);

        var back = CreateButton("Voltar", panel, Back);
        back.anchorMin = back.anchorMax = new Vector2(0, 1);
        back.sizeDelta = new Vector2(250, 86);
        back.anchoredPosition = new Vector2(153, -111);
        back.GetComponent<Image>().color = Color.clear;
        var backLabel = back.GetComponentInChildren<TMP_Text>();
        backLabel.color = Navy;
        backLabel.fontSize = 46;
        backLabel.fontStyle = FontStyles.Bold;
        backLabel.textWrappingMode = TextWrappingModes.NoWrap;
        backLabel.rectTransform.offsetMin = new Vector2(64, 0);
        PlaceSprite(back, backArrow, new Vector2(-94, 0), new Vector2(58, 54));

        next = CreateButton("Pr\u00f3ximo", panel, () => ShowPage(page + 1));
        next.anchorMin = next.anchorMax = Vector2.one;
        next.sizeDelta = new Vector2(250, 86);
        next.anchoredPosition = new Vector2(-153, -111);
        next.GetComponent<Image>().color = Color.clear;
        var nextLabel = next.GetComponentInChildren<TMP_Text>();
        nextLabel.color = Navy;
        nextLabel.fontSize = 46;
        nextLabel.fontStyle = FontStyles.Bold;
        nextLabel.textWrappingMode = TextWrappingModes.NoWrap;
        nextLabel.rectTransform.offsetMax = new Vector2(-62, 0);
        var nextArrow = PlaceSprite(next, backArrow, new Vector2(94, 0), new Vector2(58, 54));
        nextArrow.localRotation = Quaternion.Euler(0, 0, 180);

        narration = panel.gameObject.AddComponent<AudioSource>();
        narration.playOnAwake = false;

        var grape = Resources.Load<Sprite>("UnePalavra/Fruta/uva");
        var banana = Resources.Load<Sprite>("UnePalavra/Fruta/banana");
        var pear = Resources.Load<Sprite>("UnePalavra/Fruta/pera");
        BuildMemory(AddGame(0, "Jogo da Memória"), new[] { grape, banana, pear, banana, pear, grape });
        BuildPuzzle(AddGame(1, "Quebra-Cabeça"));
        BuildWords(AddGame(2, "Une Palavra"), new[] { grape, banana, pear });
        BuildOrder(AddGame(3, "Acerte a Ordem"));
    }

    void BuildMemory(RectTransform board, Sprite[] pictures)
    {
        var backs = new RectTransform[pictures.Length];
        for (int i = 0; i < pictures.Length; i++)
        {
            var position = new Vector2((i % 2 - 0.5f) * 294, (1 - i / 2) * 294);
            var size = new Vector2(270, 270);
            var face = PlaceSprite(board, memoryCard, position, size);
            PlaceSprite(face, pictures[i], Vector2.zero, new Vector2(190, 190));
            backs[i] = PlaceSprite(board, memoryBack, position, size);
        }

        demonstrations[0] = () => ShowPairs(backs);
    }

    static IEnumerator ShowPairs(RectTransform[] backs)
    {
        var taps = new[] { 0, 1, 0, 5, 1, 3, 2, 4 };
        while (true)
        {
            foreach (var back in backs)
                back.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(1.4f);

            for (int i = 0; i < taps.Length; i++)
            {
                backs[taps[i]].gameObject.SetActive(false);
                yield return new WaitForSecondsRealtime(0.9f);
                if (i == 1)
                {
                    backs[0].gameObject.SetActive(true);
                    backs[1].gameObject.SetActive(true);
                    yield return new WaitForSecondsRealtime(0.65f);
                }
            }

            yield return new WaitForSecondsRealtime(2.5f);
        }
    }

    void BuildPuzzle(RectTransform board)
    {
        var pieces = new RectTransform[4];
        for (int i = 0; i < pieces.Length; i++)
        {
            var position = new Vector2((i % 2 - 0.5f) * 386, (0.5f - i / 2) * 386);
            pieces[i] = CenteredRect("Peça", board, position, new Vector2(380, 380));
            var image = pieces[i].gameObject.AddComponent<RawImage>();
            image.texture = puzzleExample;
            image.uvRect = new UnityEngine.Rect(i % 2 * 0.5f, (1 - i / 2) * 0.5f, 0.5f, 0.5f);
            image.raycastTarget = false;
        }

        var outline = PlaceSprite(pieces[0], puzzleSelectionOutline, Vector2.zero, Vector2.zero);
        Stretch(outline, Vector2.zero, Vector2.zero);
        outline.GetComponent<Image>().preserveAspect = false;
        outline.gameObject.SetActive(false);

        demonstrations[1] = () => SwapExample(pieces[0], pieces[1], outline.gameObject);
    }

    static IEnumerator SwapExample(RectTransform first, RectTransform second, GameObject outline)
    {
        var left = new Vector2(-193, 193);
        var right = new Vector2(193, 193);
        while (true)
        {
            first.anchoredPosition = right;
            second.anchoredPosition = left;
            outline.SetActive(false);
            yield return new WaitForSecondsRealtime(1.2f);
            outline.SetActive(true);
            yield return new WaitForSecondsRealtime(0.9f);
            outline.SetActive(false);
            yield return Move(first, left, second);
            yield return new WaitForSecondsRealtime(3f);
        }
    }

    void BuildWords(RectTransform board, Sprite[] pictures)
    {
        string[] names = { "UVA", "BANANA", "PERA" };
        int[] wordOrder = { 2, 0, 1 };
        var images = new Image[names.Length];
        var words = new Image[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            var size = new Vector2(394, 220);
            float y = (1 - i) * 246;
            var picture = PlaceSprite(board, wordTile, new Vector2(-222, y), size);
            PlaceSprite(picture, pictures[i], Vector2.zero, new Vector2(176, 176));
            images[i] = picture.GetComponent<Image>();

            int word = wordOrder[i];
            var tile = PlaceSprite(board, wordTile, new Vector2(222, y), size);
            Stretch(Label(names[word], tile, 56, Navy, TextAlignmentOptions.Center).rectTransform, Vector2.zero, Vector2.zero);
            words[word] = tile.GetComponent<Image>();
        }

        demonstrations[2] = () => MatchWords(images, words);
    }

    static IEnumerator MatchWords(Image[] images, Image[] words)
    {
        while (true)
        {
            for (int i = 0; i < images.Length; i++)
                images[i].color = words[i].color = Color.white;
            yield return new WaitForSecondsRealtime(1.4f);

            for (int i = 0; i < images.Length; i++)
            {
                images[i].color = new Color32(255, 224, 134, 255);
                yield return new WaitForSecondsRealtime(0.8f);
                images[i].color = words[i].color = new Color32(139, 232, 160, 255);
                yield return new WaitForSecondsRealtime(0.9f);
            }

            yield return new WaitForSecondsRealtime(2.5f);
        }
    }

    void BuildOrder(RectTransform board)
    {
        var balls = new OrderBall[5];
        float diameter = orderPhysics != null
            ? Mathf.Min(orderPhysics.maxDiameter, OrderArena.width / Mathf.Max(1f, orderPhysics.arenaDivisor))
            : 180f;
        for (int i = 0; i < balls.Length; i++)
        {
            balls[i] = OrderBall.Create(board, null, i + 1, diameter, orderBall, Color.white, Color.red, Navy);
            balls[i].radius = diameter * 0.5f;
            balls[i].SetClickable(false);
        }

        demonstrations[3] = () => PlaceBalls(balls);
    }

    IEnumerator PlaceBalls(OrderBall[] balls)
    {
        var columns = new[] { 2, 0, 2, 1, 3 };
        while (true)
        {
            orderAccumulator = 0f;
            for (int i = 0; i < balls.Length; i++)
            {
                var ball = balls[i];
                float x = (columns[i] - 1.5f) * 205 + (i == 2 ? 38 : 0);
                float y = OrderArena.yMax - ball.radius - (i == 2 ? 0 : 205);
                ball.pos = new Vector2(x, y);
                ball.prev = ball.pos - new Vector2(i % 2 == 0 ? 0.8f : -0.8f, 0);
                ball.ApplyPosition();
                fallingBalls.Add(ball);
            }

            yield return new WaitForSecondsRealtime(1.4f);
            for (int i = 0; i < balls.Length; i++)
            {
                var ball = balls[i];
                fallingBalls.Remove(ball);
                ball.transform.SetAsLastSibling();
                yield return Move(ball.RT, new Vector2((i - 2) * 184, 265));
                yield return new WaitForSecondsRealtime(0.55f);
            }

            yield return new WaitForSecondsRealtime(2.5f);
        }
    }

    RectTransform AddGame(int index, string title)
    {
        var screen = Rect(title, panel);
        Stretch(screen, Vector2.zero, Vector2.zero);
        screen.SetAsFirstSibling();
        var backgroundRect = Rect("Background", screen);
        var background = backgroundRect.gameObject.AddComponent<Image>();
        var source = gameBackgrounds != null && index < gameBackgrounds.Length
            ? gameBackgrounds[index] : null;
        if (source != null)
        {
            background.sprite = source.overrideSprite;
            background.color = source.color;
            background.material = source.material;
            background.type = source.type;
            background.preserveAspect = source.preserveAspect;
        }
        backgroundRect.gameObject.AddComponent<SafeAreaBackground>();

        var header = Rect("Cabeçalho", screen);
        header.anchorMin = new Vector2(0, 1);
        header.anchorMax = Vector2.one;
        header.offsetMin = new Vector2(0, -270);
        header.offsetMax = Vector2.zero;
        var label = Label(title, header, 58, Navy, TextAlignmentOptions.Center);
        label.fontStyle = FontStyles.Bold; 
        Stretch(label.rectTransform, new Vector2(36, 10), new Vector2(-36, -170));

        var area = Rect("Área de jogo", screen);
        Stretch(area, new Vector2(20, 24), new Vector2(-20, -270));
        var board = CenteredRect("Demonstração", area, Vector2.zero, BoardSize);
        pages[index] = screen;
        boards[index] = board;
        screen.gameObject.SetActive(false);
        return board;
    }

    static RectTransform PlaceSprite(RectTransform parent, Sprite sprite, Vector2 position, Vector2 size)
    {
        var rect = CenteredRect("Imagem", parent, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return rect;
    }

    static RectTransform CenteredRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = Rect(name, parent);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    static RectTransform CreateButton(string caption, Transform parent, UnityEngine.Events.UnityAction action)
    {
        var rect = Rect(caption, parent);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = Blue;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        var label = Label(caption, rect, 44, Color.white, TextAlignmentOptions.Center);
        Stretch(label.rectTransform, Vector2.zero, Vector2.zero);
        return rect;
    }

    static TextMeshProUGUI Label(string value, Transform parent, float size, Color color, TextAlignmentOptions alignment)
    {
        var label = Rect(value, parent).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = value;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        return label;
    }

    static RectTransform Rect(string name, Transform parent)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        return rect;
    }

    static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = min;
        rect.offsetMax = max;
    }
}