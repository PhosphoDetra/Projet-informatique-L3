using UnityEngine;
using System.IO;

public static class SaveManager
{
    // Chemin de sauvegarde sécurisé (AppData sur Windows)
    private static string GetPath(string agentID)
    {
        return Application.persistentDataPath + "/Stats_" + agentID + ".json";
    }

    // Convertit les stats en texte et les enregistre
    public static void Save(PlayerStats stats, string agentID)
    {
        string json = JsonUtility.ToJson(stats, true); // true = formatage lisible
        File.WriteAllText(GetPath(agentID), json);
        Debug.Log("Sauvegarde réussie pour " + agentID + " à : " + GetPath(agentID));
    }

    // Lit le fichier texte et le reconvertit en stats
    public static PlayerStats Load(string agentID)
    {
        string path = GetPath(agentID);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<PlayerStats>(json);
        }
        else
        {
            // Si c'est la toute première fois, on retourne des stats à zéro
            Debug.Log("Aucune sauvegarde trouvée, création d'un nouveau profil.");
            return new PlayerStats();
        }
    }
}