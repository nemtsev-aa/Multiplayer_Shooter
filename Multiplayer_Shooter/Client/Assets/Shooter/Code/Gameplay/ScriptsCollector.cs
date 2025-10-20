using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Gameplay {
    public static class ScriptsCollector {

        [MenuItem("Tools/Export All Scripts Text")]
        public static void ExportAllScriptsText() {
            string scriptsFolder = "Assets/Shooter/Code";
            string outputFile = "Assets/Shooter/Code/AllScriptsCombined.txt";

            if (Directory.Exists(scriptsFolder) == false) {
                Debug.LogError($"Scripts folder not found: {scriptsFolder}");
                return;
            }

            StringBuilder combinedText = new StringBuilder();

            string[] scriptFiles = Directory.GetFiles(scriptsFolder, "*.cs", SearchOption.AllDirectories);

            foreach (string filePath in scriptFiles) {
                string fileName = Path.GetFileName(filePath);
                string fileContent = File.ReadAllText(filePath);

                combinedText.AppendLine($"// ===== {fileName} =====");
                combinedText.AppendLine(fileContent);
                combinedText.AppendLine("\n\n");
            }

            File.WriteAllText(outputFile, combinedText.ToString());
            EditorUtility.RevealInFinder(outputFile);

            Debug.Log($"Successfully exported {scriptFiles.Length} scripts to {outputFile}");
        }
    }
}
