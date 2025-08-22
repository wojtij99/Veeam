using System;
using System.Collections;


class FolderSync{
    private static string sourcePath = "";
    private static string replicaPath = "";
    private static int interval = 0;
    private static string logPath = "";

    static void Main(string[] args){
        if(args.Length != 4){
            Console.WriteLine("Usage: FolderSync <sourcePath> <replicaPath> <interval> <logPath>");
            return;
        }

        sourcePath = args[0];
        replicaPath = args[1];
        if(!int.TryParse(args[2], out interval) || interval <= 0){
            Console.WriteLine("Interval must be a positive integer.");
            return;
        }
        logPath = args[3];

        Log("Starting folder synchronization...");
        Log($"Source Path: {sourcePath}");
        Log($"Replica Path: {replicaPath}");
        Log($"Interval: {interval} seconds");
        Log($"Log Path: {logPath}");

        while(true){
            try{
                Synchronize();
            }catch(Exception ex){
                Log($"Error during synchronization: {ex.Message}");
            }
            System.Threading.Thread.Sleep(interval * 1000);
        }

    }

    private static void Synchronize(){
        Log("Synchronizing folders...");
        
        if(!System.IO.Directory.Exists(sourcePath))
            throw new Exception($"Source path does not exist: {sourcePath}");
        
        if(!System.IO.Directory.Exists(replicaPath))
            System.IO.Directory.CreateDirectory(replicaPath);

        SyncDirectories(sourcePath, replicaPath);
        RemoveExtraFiles(sourcePath, replicaPath);

        Log("Synchronization complete.");
    }

    private static void SyncDirectories(string sourceDir, string replicaDir){
        foreach(var sourceFilePath in System.IO.Directory.GetFiles(sourceDir)){
            string fileName = System.IO.Path.GetFileName(sourceFilePath);
            string replicaFilePath = System.IO.Path.Combine(replicaDir, fileName);

            if(!System.IO.File.Exists(replicaFilePath)){
                System.IO.File.Copy(sourceFilePath, replicaFilePath);
                Log($"Copied new file: {replicaFilePath}");
            }else if(!FilesAreEqual(sourceFilePath, replicaFilePath)){
                System.IO.File.Copy(sourceFilePath, replicaFilePath, true);
                Log($"Updated file: {replicaFilePath}");
            }
        }

        foreach(var sourceSubDir in System.IO.Directory.GetDirectories(sourceDir)){
            string dirName = System.IO.Path.GetFileName(sourceSubDir);
            string replicaSubDir = System.IO.Path.Combine(replicaDir, dirName);

            if(!System.IO.Directory.Exists(replicaSubDir)){
                System.IO.Directory.CreateDirectory(replicaSubDir);
                Log($"Created directory: {replicaSubDir}");
            }

            SyncDirectories(sourceSubDir, replicaSubDir);
        }   
    }

    private static void RemoveExtraFiles(string sourceDir, string replicaDir){
        foreach(var replicaFilePath in System.IO.Directory.GetFiles(replicaDir)){
            string fileName = System.IO.Path.GetFileName(replicaFilePath);
            string sourceFilePath = System.IO.Path.Combine(sourceDir, fileName);

            if(!System.IO.File.Exists(sourceFilePath)){
                System.IO.File.Delete(replicaFilePath);
                Log($"Deleted file: {replicaFilePath}");
            }
        }

        foreach(var replicaSubDir in System.IO.Directory.GetDirectories(replicaDir)){
            string dirName = System.IO.Path.GetFileName(replicaSubDir);
            string sourceSubDir = System.IO.Path.Combine(sourceDir, dirName);

            if(!System.IO.Directory.Exists(sourceSubDir)){
                System.IO.Directory.Delete(replicaSubDir, true);
                Log($"Deleted directory: {replicaSubDir}");
            }else{
                RemoveExtraFiles(sourceSubDir, replicaSubDir);
            }
        }
    }

    private static bool FilesAreEqual(string file1, string file2){
        using var md5 = System.Security.Cryptography.MD5.Create();
        using var stream1 = System.IO.File.OpenRead(file1);
        using var stream2 = System.IO.File.OpenRead(file2);

        byte[] hash1 = md5.ComputeHash(stream1);
        byte[] hash2 = md5.ComputeHash(stream2);

        return StructuralComparisons.StructuralEqualityComparer.Equals(hash1, hash2);
    }

    private static void Log(string message){
        string logMessage = $"{DateTime.Now}: {message}";
        Console.WriteLine(logMessage);

        try{
            string? directory = System.IO.Path.GetDirectoryName(logPath);
            if(!string.IsNullOrEmpty(directory) && !System.IO.Directory.Exists(directory))
                System.IO.Directory.CreateDirectory(directory);

            System.IO.File.AppendAllText(logPath, logMessage + Environment.NewLine);
        }
        catch(Exception ex){
            Console.WriteLine($"Failed to write to log file: {ex.Message}");
        }

    }
}