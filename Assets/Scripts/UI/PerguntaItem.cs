using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PerguntaItem : MonoBehaviour
{
    [HideInInspector] public Pergunta pergunta;

    // Índice da estrela escolhida (-1 = sem resposta)
    private int selecionado = -1;
    private readonly List<Image> estrelas = new List<Image>();
    private TextMeshProUGUI txtSelecionada;

    static readonly Color corEstrelaOff = new Color(0.82f, 0.82f, 0.86f);
    static readonly Color corEstrelaOn  = new Color(1f, 0.76f, 0.10f);

    public void Configurar(Pergunta p)
    {
        pergunta = p;

        VerticalLayoutGroup vlg = gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 8;
        vlg.padding = new RectOffset(12, 12, 12, 12);
        vlg.childControlWidth = true;
        vlg.childForceExpandWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = gameObject.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Image bg = gameObject.AddComponent<Image>();
        bg.sprite = Resources.Load<Sprite>("Rectangle 2");
        bg.color = Color.white;
        bg.type = Image.Type.Sliced;

        // Texto da pergunta
        GameObject txtObj = new GameObject("TxtPergunta");
        txtObj.transform.SetParent(transform, false);
        TextMeshProUGUI txt = txtObj.AddComponent<TextMeshProUGUI>();
        txt.text = p.texto;
        txt.fontSize = 40;
        txt.color = new Color(0.4f, 0.3f, 0.6f);
        txt.fontStyle = FontStyles.Bold;
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.sizeDelta = new Vector2(0, 30);
        ContentSizeFitter txtCsf = txtObj.AddComponent<ContentSizeFitter>();
        txtCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        CriarLinhaEstrelas(p.opcoes.Count);
        CriarLegendas(p.opcoes);
    }

    // ------------------------------------------------------------------ UI

    void CriarLinhaEstrelas(int quantidade)
    {
        GameObject row = new GameObject("LinhaEstrelas", typeof(RectTransform));
        row.transform.SetParent(transform, false);
        row.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 110);

        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 24;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        Sprite sprite = SpriteEstrela();

        for (int i = 0; i < quantidade; i++)
        {
            int indice = i;

            GameObject s = new GameObject("Estrela_" + (i + 1), typeof(RectTransform));
            s.transform.SetParent(row.transform, false);

            LayoutElement le = s.AddComponent<LayoutElement>();
            le.preferredWidth = 100;
            le.preferredHeight = 100;

            Image img = s.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.color = corEstrelaOff;

            Button btn = s.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => Selecionar(indice));

            estrelas.Add(img);
        }
    }

    void CriarLegendas(List<string> opcoes)
    {
        // Extremos: esquerda = primeira opção, direita = última opção
        GameObject row = new GameObject("LegendasExtremos", typeof(RectTransform));
        row.transform.SetParent(transform, false);
        row.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 45);

        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(8, 8, 0, 0);
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        CriarTexto(row.transform, "Esquerda", opcoes[0], 30, TextAlignmentOptions.MidlineLeft,
                   new Color(0.35f, 0.35f, 0.4f), FontStyles.Normal);
        CriarTexto(row.transform, "Direita", opcoes[opcoes.Count - 1], 30, TextAlignmentOptions.MidlineRight,
                   new Color(0.35f, 0.35f, 0.4f), FontStyles.Normal);

        // Opção escolhida (ajuda a saber o que as estrelas do meio significam)
        txtSelecionada = CriarTexto(transform, "OpcaoSelecionada", "", 34, TextAlignmentOptions.Center,
                                    new Color(0.4f, 0.3f, 0.6f), FontStyles.Bold);
        txtSelecionada.rectTransform.sizeDelta = new Vector2(0, 45);
    }

    TextMeshProUGUI CriarTexto(Transform pai, string nome, string texto, float tamanho,
                               TextAlignmentOptions alinhamento, Color cor, FontStyles estilo)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tamanho;
        t.alignment = alinhamento;
        t.color = cor;
        t.fontStyle = estilo;
        t.raycastTarget = false;
        return t;
    }

    // ------------------------------------------------------------------ Seleção

    void Selecionar(int indice)
    {
        // tocar de novo na estrela já escolhida limpa a resposta
        selecionado = (selecionado == indice) ? -1 : indice;
        AtualizarVisual();
    }

    void AtualizarVisual()
    {
        for (int i = 0; i < estrelas.Count; i++)
            estrelas[i].color = (i <= selecionado) ? corEstrelaOn : corEstrelaOff;

        txtSelecionada.text = selecionado >= 0 ? pergunta.opcoes[selecionado] : "";
    }

    public string RespostaSelecionada()
    {
        if (selecionado >= 0 && selecionado < pergunta.opcoes.Count)
            return pergunta.opcoes[selecionado];
        return "Sem resposta";
    }

    // ------------------------------------------------------------------ Sprite da estrela (gerado por código)

    static Sprite estrelaSprite;

    static Sprite SpriteEstrela()
    {
        if (estrelaSprite != null) return estrelaSprite;

        const int tam = 128;
        const int ss = 4; // supersampling pra bordas suaves
        const float raioExterno = 60f;
        const float raioInterno = 27f;

        // 10 vértices alternando raio externo/interno, ponta pra cima
        Vector2[] v = new Vector2[10];
        Vector2 c = new Vector2(tam / 2f, tam / 2f - 3f);
        for (int i = 0; i < 10; i++)
        {
            float ang = Mathf.PI / 2f + i * Mathf.PI / 5f;
            float r = (i % 2 == 0) ? raioExterno : raioInterno;
            v[i] = c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
        }

        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color32[] px = new Color32[tam * tam];
        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                int dentro = 0;
                for (int sy = 0; sy < ss; sy++)
                    for (int sx = 0; sx < ss; sx++)
                    {
                        Vector2 pt = new Vector2(x + (sx + 0.5f) / ss, y + (sy + 0.5f) / ss);
                        if (PontoNoPoligono(pt, v)) dentro++;
                    }
                byte a = (byte)(255f * dentro / (ss * ss));
                px[y * tam + x] = new Color32(255, 255, 255, a);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();

        estrelaSprite = Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), 100f);
        return estrelaSprite;
    }

    static bool PontoNoPoligono(Vector2 p, Vector2[] poly)
    {
        bool dentro = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                dentro = !dentro;
        }
        return dentro;
    }
}