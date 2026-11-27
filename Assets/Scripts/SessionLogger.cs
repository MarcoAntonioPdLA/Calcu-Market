using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public sealed class SessionLogger
{
    private string filePath;
    private StreamWriter writer;

    public string FilePath => filePath;

    public void StartSession(string studentCode)
    {
        Close();
        string safeCode = SanitizeCode(studentCode);
        string fileName = safeCode + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
        filePath = Path.Combine(Application.persistentDataPath, fileName);
        writer = new StreamWriter(filePath, false);
        writer.WriteLine("fecha_hora,nivel,acierto,tiempo_respuesta,intentos_usados,regla_aplicada");
        writer.AutoFlush = true;
    }

    public void Log(int level, bool correct, float responseTime, int attempts, AdaptiveRule rule)
    {
        if (writer == null) return;
        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        string time = responseTime.ToString("0.00", CultureInfo.InvariantCulture);
        writer.WriteLine(string.Join(",", new[]
        {
            date,
            level.ToString(CultureInfo.InvariantCulture),
            correct ? "1" : "0",
            time,
            attempts.ToString(CultureInfo.InvariantCulture),
            rule.ToString()
        }));
    }

    public void Close()
    {
        if (writer == null) return;
        writer.Flush();
        writer.Dispose();
        writer = null;
    }

    private string SanitizeCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return "estudiante";
        foreach (char invalid in Path.GetInvalidFileNameChars()) code = code.Replace(invalid.ToString(), "_");
        code = code.Trim().Replace(' ', '_');
        return string.IsNullOrEmpty(code) ? "estudiante" : code;
    }
}
