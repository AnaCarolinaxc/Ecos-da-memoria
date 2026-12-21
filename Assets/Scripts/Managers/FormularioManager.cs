using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class FormularioManager : MonoBehaviour
{
    [Header("Áudio")]
    public UIRouter router;            // usado para tocar o áudio no mesmo AudioSource das telas
    public AudioClip formularioSound;  // áudio do formulário (formulario)

    [Header("UI - Popup")]
    public GameObject popupFormulario;
    public Transform containerPerguntas;
    public GameObject prefabPergunta;
    public Button btnEnviar;
    public Button btnFechar;

    public GameObject popupFormulario_pzg;
    public Transform containerPerguntas_pzg;
    public GameObject prefabPergunta_pzg;
    public Button btnEnviar_pzg;
    public Button btnFechar_pzg;

    public GameObject popupFormulario_upg;
    public Transform containerPerguntas_upg;
    public GameObject prefabPergunta_upg;
    public Button btnEnviar_upg;
    public Button btnFechar_upg;

    public GameObject popupFormulario_aog;
    public Transform containerPerguntas_aog;
    public GameObject prefabPergunta_aog;
    public Button btnEnviar_aog;
    public Button btnFechar_aog;

    [Header("Mensagens de feedback")]
    public string mensagemSucesso = "Respostas enviadas com sucesso!";
    public string mensagemErro = "Não foi possível enviar. Tente novamente.";

    private List<PerguntaItem> perguntaItems = new List<PerguntaItem>();
    private List<PerguntaItem> perguntaItems_pzg = new List<PerguntaItem>();
    private List<PerguntaItem> perguntaItems_upg = new List<PerguntaItem>();
    private List<PerguntaItem> perguntaItems_aog = new List<PerguntaItem>();

    void Start()
    {
        popupFormulario.SetActive(false);
        btnEnviar.onClick.AddListener(EnviarFormulario);
        btnFechar.onClick.AddListener(FecharFormulario);

        popupFormulario_pzg.SetActive(false);
        btnEnviar_pzg.onClick.AddListener(EnviarFormulario_pzg);
        btnFechar_pzg.onClick.AddListener(FecharFormulario_pzg);

        popupFormulario_upg.SetActive(false);
        btnEnviar_upg.onClick.AddListener(EnviarFormulario_upg);
        btnFechar_upg.onClick.AddListener(FecharFormulario_upg);

        popupFormulario_aog.SetActive(false);
        btnEnviar_aog.onClick.AddListener(EnviarFormulario_aog);
        btnFechar_aog.onClick.AddListener(FecharFormulario_aog);
    }

    // ------------------------------------------------------------------ Abrir / Fechar

    public void AbrirFormulario()
    {
        popupFormulario.SetActive(true);
        PlayFormSound();
        StartCoroutine(CarregarEExibir(containerPerguntas, prefabPergunta, perguntaItems));
    }

    public void AbrirFormulario_pzg()
    {
        popupFormulario_pzg.SetActive(true);
        PlayFormSound();
        StartCoroutine(CarregarEExibir(containerPerguntas_pzg, prefabPergunta_pzg, perguntaItems_pzg));
    }

    public void AbrirFormulario_upg()
    {
        popupFormulario_upg.SetActive(true);
        PlayFormSound();
        StartCoroutine(CarregarEExibir(containerPerguntas_upg, prefabPergunta_upg, perguntaItems_upg));
    }

    public void AbrirFormulario_aog()
    {
        popupFormulario_aog.SetActive(true);
        PlayFormSound();
        StartCoroutine(CarregarEExibir(containerPerguntas_aog, prefabPergunta_aog, perguntaItems_aog));
    }

    public void FecharFormulario()     { popupFormulario.SetActive(false);     StopFormSound(); }
    public void FecharFormulario_pzg() { popupFormulario_pzg.SetActive(false); StopFormSound(); }
    public void FecharFormulario_upg() { popupFormulario_upg.SetActive(false); StopFormSound(); }
    public void FecharFormulario_aog() { popupFormulario_aog.SetActive(false); StopFormSound(); }

    // ------------------------------------------------------------------ Carregar perguntas

    private IEnumerator CarregarEExibir(Transform container, GameObject prefab, List<PerguntaItem> itens)
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);
        itens.Clear();

        string path = Path.Combine(Application.streamingAssetsPath, "questions.json");

        #if UNITY_ANDROID && !UNITY_EDITOR
        UnityWebRequest www = UnityWebRequest.Get(path);
        yield return www.SendWebRequest();
        string json = www.downloadHandler.text;
        #else
        string json = File.ReadAllText(path);
        yield return null;
        #endif

        var data = JsonUtility.FromJson<FormularioData>(json);

        foreach (var pergunta in data.perguntas)
        {
            GameObject obj = Instantiate(prefab, container);
            PerguntaItem item = obj.GetComponent<PerguntaItem>();
            item.Configurar(pergunta);
            itens.Add(item);
        }
    }

    // ------------------------------------------------------------------ Enviar

    void EnviarFormulario()     { if (Enviar(perguntaItems,     "resposta_memoria_")) FecharFormulario(); }
    void EnviarFormulario_pzg() { if (Enviar(perguntaItems_pzg, "resposta_puzzle_"))  FecharFormulario_pzg(); }
    void EnviarFormulario_upg() { if (Enviar(perguntaItems_upg, "resposta_word_"))    FecharFormulario_upg(); }
    void EnviarFormulario_aog() { if (Enviar(perguntaItems_aog, "resposta_order_"))   FecharFormulario_aog(); }

    // Monta, salva e mostra o aviso. Retorna true se deu certo
    // (se falhar, o formulário continua aberto pra tentar de novo).
    bool Enviar(List<PerguntaItem> itens, string prefixoArquivo)
    {
        RespostasData respostas = new RespostasData();
        respostas.dataHora = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        respostas.respostas = new List<Resposta>();

        foreach (var item in itens)
        {
            respostas.respostas.Add(new Resposta
            {
                perguntaId = item.pergunta.id,
                textoPergunta = item.pergunta.texto,
                respostaSelecionada = item.RespostaSelecionada()
            });
        }

        bool ok = SalvarRespostas(respostas, prefixoArquivo);
        ToastUI.Show(ok ? mensagemSucesso : mensagemErro, ok);
        return ok;
    }

    bool SalvarRespostas(RespostasData respostas, string prefixoArquivo)
    {
        try
        {
            string json = JsonUtility.ToJson(respostas, true);

            #if UNITY_ANDROID && !UNITY_EDITOR
            string pasta = "/storage/emulated/0/Download/EcosDaMemoria";
            #else
            string pasta = Path.Combine(Application.persistentDataPath, "Respostas");
            #endif

            if (!Directory.Exists(pasta))
                Directory.CreateDirectory(pasta);

            string nomeArquivo = prefixoArquivo +
                System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json";
            string caminhoCompleto = Path.Combine(pasta, nomeArquivo);

            File.WriteAllText(caminhoCompleto, json);
            Debug.Log("Respostas salvas em: " + caminhoCompleto);
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("[FormularioManager] Falha ao salvar respostas: " + e);
            return false;
        }
    }

    // ------------------------------------------------------------------ Áudio

    void PlayFormSound()
    {
        if (router != null) router.PlayUI(formularioSound);
    }

    void StopFormSound()
    {
        if (router != null) router.StopUI();
    }
}