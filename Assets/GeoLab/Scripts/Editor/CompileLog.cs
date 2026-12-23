using System;
using System.IO;
using UnityEditor;
using UnityEditor.Compilation;

/// <summary>
/// Écrit le résultat de chaque compilation des scripts dans Logs/compilation.txt :
/// on voit les erreurs sans ouvrir la console de Unity.
/// </summary>
[InitializeOnLoad]
static class CompileLog
{
    const string FilePath = "Logs/compilation.txt";

    static CompileLog()
    {
        Directory.CreateDirectory("Logs");
        CompilationPipeline.compilationStarted -= Started;
        CompilationPipeline.compilationStarted += Started;
        CompilationPipeline.assemblyCompilationFinished -= Finished;
        CompilationPipeline.assemblyCompilationFinished += Finished;
        // Rechargement après une compilation réussie.
        File.AppendAllText(FilePath, $"{DateTime.Now:HH:mm:ss} scripts chargés (compilation réussie)\n");
    }

    static void Started(object context) =>
        File.WriteAllText(FilePath, $"{DateTime.Now:HH:mm:ss} compilation en cours\n");

    static void Finished(string assembly, CompilerMessage[] messages)
    {
        int errors = 0;
        foreach (var message in messages)
        {
            if (message.type != CompilerMessageType.Error) continue;
            errors++;
            File.AppendAllText(FilePath, $"ERREUR {message.file}({message.line}): {message.message}\n");
        }
        File.AppendAllText(FilePath, $"{Path.GetFileName(assembly)} : {errors} erreur(s)\n");
    }
}
