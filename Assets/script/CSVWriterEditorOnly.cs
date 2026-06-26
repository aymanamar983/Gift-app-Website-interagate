using System.IO;
using System.Text;
using UnityEngine;

public static class CSVWriterEditorOnly
{

    private static string fileName = "userdata.csv";

    public static void SaveUsersToCSV(User[] users)
    {
        string folderPath = Application.persistentDataPath;
        string filePath = Path.Combine(folderPath, fileName);

        // Create directory if not exists
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        bool writeHeader = !File.Exists(filePath); // Only write header if file doesn't exist

        StringBuilder csv = new StringBuilder();

        if (writeHeader)
            csv.AppendLine("Name,Email,Phone");

        foreach (User user in users)
        {
            string name = Sanitize(user.name);
            string email = Sanitize(user.email);
            string phone = Sanitize(user.phone);
            csv.AppendLine($"\"{name}\",\"{email}\",\"{phone}\"");
        }

        File.AppendAllText(filePath, csv.ToString());
        Debug.Log($"✅ CSV saved/updated at: {filePath}");
    }

    private static string Sanitize(string input)
    {
        return input.Replace(",", " ").Replace("\"", "\"\"");
    }
}
