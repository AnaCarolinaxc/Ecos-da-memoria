using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// </summary>
public class ToastUI : MonoBehaviour
{
    static ToastUI instance;

    CanvasGroup group;
    RectTransform panel;
    Image panelBg;
    TextMeshProUGUI label;
    Coroutine rotina;

    static readonly Color corSucesso = new Color(0.20f, 0.55f, 0.30f, 0.96f);
    static readonly Color corErro    = new Color(0.75f, 0.22f, 0.22f, 0.96f);

    public static void Show(string mensagem, bool sucesso = true, float duracao = 2.5f)
    {
        if (instance == null) Criar();
        instance.Exibir(mensagem, sucesso, duracao);
    }

    static void Criar()
    {
        var go = new GameObject("ToastUI");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<ToastUI>();
        instance.Montar();
    }

    void Montar()
    {
        // Canvas por cima de tudo
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;   // não atrapalha os cliques
        group.interactable = false;

        // Painel
        var panelGo = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panelGo.transform.SetParent(transform, false);
        panel = panelGo.GetComponent<RectTransform>();
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panelBg = panelGo.GetComponent<Image>();
        panelBg.raycastTarget = false;

        var fit = panelGo.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var layout = panelGo.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(72, 72, 56, 56);
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        // Texto
        var textGo = new GameObject("Label", typeof(RectTransform));
        textGo.transform.SetParent(panelGo.transform, false);
        label = textGo.AddComponent<TextMeshProUGUI>();
        label.fontSize = 56;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;

        // a largura é definida em Exibir(), limitada pra quebrar linha em mensagens longas
        textGo.AddComponent<LayoutElement>();
    }

    void Exibir(string mensagem, bool sucesso, float duracao)
    {
        label.text = mensagem;
        panelBg.color = sucesso ? corSucesso : corErro;

        // largura máxima de ~840 (a tela de referência tem 1080)
        label.ForceMeshUpdate();
        float larguraTexto = Mathf.Min(label.preferredWidth, 840f);
        var le = label.GetComponent<LayoutElement>();
        le.preferredWidth = larguraTexto;

        LayoutRebuilder.ForceRebuildLayoutImmediate(panel);

        if (rotina != null) StopCoroutine(rotina);
        rotina = StartCoroutine(Animar(duracao));
    }

    IEnumerator Animar(float duracao)
    {
        const float fade = 0.2f;

        for (float t = 0; t < fade; t += Time.unscaledDeltaTime)
        {
            group.alpha = t / fade;
            yield return null;
        }
        group.alpha = 1f;

        yield return new WaitForSecondsRealtime(duracao);

        for (float t = 0; t < fade; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - t / fade;
            yield return null;
        }
        group.alpha = 0f;
        rotina = null;
    }
}