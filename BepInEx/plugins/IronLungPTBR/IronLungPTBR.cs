using BepInEx;
using UnityEngine;
using System.Collections.Generic;

[BepInPlugin("br.pt.ironlung", "Iron Lung PT-BR", "1.0.0")]
public class IronLungPTBR : BaseUnityPlugin
{
    private Dictionary<string, string> traducoes = new Dictionary<string, string>()
    {
        { "Quit game (y/n)?", "Sair do jogo (s/n)?" },
        { "Saving Progress...", "Salvando progresso..." },
        { "WARNING: PRESSURE CRITICAL", "AVISO: PRESSÃO CRÍTICA" },
        { "MAP", "MAPA" },
        { "NAV", "NAVEGAÇÃO" },
        { "PRESSURE", "PRESSÃO" }
    };

    void OnGUI()
    {
        foreach (var kv in traducoes)
        {
            GUI.Label(new Rect(0,0,0,0), "");
        }
    }

    void Update()
    {
        foreach (var text in Resources.FindObjectsOfTypeAll<UnityEngine.UI.Text>())
        {
            if (traducoes.ContainsKey(text.text))
            {
                text.text = traducoes[text.text];
            }
        }
    }
}
