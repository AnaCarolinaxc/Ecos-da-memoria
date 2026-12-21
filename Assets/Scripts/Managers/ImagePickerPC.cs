using System.Collections;
using UnityEngine;

public class ImagePickerPC : MonoBehaviour
{
    public GalleryUI gallery;
    public ConfigProgressivo configProgressivo;

    [Header("Seleção múltipla")]
    [Tooltip("Se marcado, só adiciona as imagens que faltam pra completar o tabuleiro")]
    public bool limitarAoNecessario = true;

    bool carregando;

    public void PickImage()
    {
        if (carregando) return;

        // Android e iOS 14+ suportam seleção múltipla
        if (NativeGallery.CanSelectMultipleFilesFromGallery())
            NativeGallery.GetImagesFromGallery(OnImagensEscolhidas, "Selecione as imagens");
        else
            PickImageUnica(); // editor ou aparelhos sem suporte
    }

    void OnImagensEscolhidas(string[] paths)
    {
        if (paths == null || paths.Length == 0)
        {
            Debug.Log("Usuário cancelou");
            return;
        }
        StartCoroutine(CarregarImagens(paths));
    }

    IEnumerator CarregarImagens(string[] paths)
    {
        carregando = true;

        int limite = paths.Length;
        if (limitarAoNecessario && GameManager.I != null)
        {
            int faltam = GameManager.I.PairCount - gallery.GetAllSprites().Count;
            if (faltam > 0) limite = Mathf.Min(limite, faltam);
        }

        int adicionadas = 0;
        for (int i = 0; i < limite; i++)
        {
            if (string.IsNullOrEmpty(paths[i])) continue;

            Texture2D tex = NativeGallery.LoadImageAtPath(paths[i], 1024, false);
            if (tex == null)
            {
                Debug.Log("Falha ao carregar imagem: " + paths[i]);
                continue;
            }

            gallery.AddImage(tex);
            adicionadas++;

            yield return null; // 1 imagem por frame, evita travada
        }

        if (adicionadas > 0)
            configProgressivo?.OnImagemAdicionada();

        carregando = false;
    }

    // Comportamento antigo (1 imagem por vez)
    void PickImageUnica()
    {
        NativeGallery.GetImageFromGallery(
            (path) =>
            {
                if (path == null) return;

                Texture2D texture = NativeGallery.LoadImageAtPath(path, 1024, false);
                if (texture == null)
                {
                    Debug.Log("Falha ao carregar imagem");
                    return;
                }

                gallery.AddImage(texture);
                configProgressivo?.OnImagemAdicionada();
            },
            "Selecione uma imagem"
        );
    }
}