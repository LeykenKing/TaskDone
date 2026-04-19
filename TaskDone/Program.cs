
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

class FolderSync
{
    static void Main(string[] args)
    {
        if (args.Length != 4)
        {
            Console.WriteLine("Usage: FolderSync <source> <replica> <intervalSeconds> <logFile>");
            return;
        }

        string source = args[0]; //Receives THE Source Folder Path
        string replica = args[1]; //Receives THE Replica Folder Path
        int interval = int.Parse(args[2]); //Receives THE Interval Time in seconds, and convert it to an integer, since the arguments are received as strings
        string logFile = args[3]; //Receives THE Log File Path, where the log will be registered
        int numberFile = 2;
        while (true)    //Making shor that the synchronization process is always running
        {
            try
            {


                SynchronizeFolders(source, replica, logFile); //Since we want to allways check if the folder are synchronized
                Log(logFile, $"Synchronization complete");
                //    Console.WriteLine("Synchronization complete."); //Sucess Mensage, every time the synchronization process is complete.
                numberFile++;
                CreateFiles(source, numberFile, logFile); //Create a new file in the source folder
            }
            catch (Exception ex)
            {
                Log(logFile, $"An error occurred:" + ex.Message);//Error Mensage if an error occurs during the synchronization process
                                                                 //   Console.WriteLine("An error occurred: " + ex.Message);
            }
            Thread.Sleep(interval * 1000); //This is in milliseconds, so is multiply by 1000 to get the seconds
            CopyFiles(source, replica, logFile); //Copy the files from the source folder to the replica folder
            DeleteReplicaFiles(replica, logFile); //Delete the replica folder files
        }


    }

    static void SynchronizeFolders(string sourceFolder, string replicaFolder, string logFile) //Receives the Source Folder and the Replica Folder
    {
        // Ensure replica folder exists

        if (!Directory.Exists(replicaFolder))
        {
            Directory.CreateDirectory(replicaFolder); //Using an library to create a Folder\Directory
            Console.WriteLine("Folder created with sucess"); //Sucess Mensage
            Log(logFile, $"Folder created : {replicaFolder}"); //Register  the action in the log file
        }
        else
        {
            Console.WriteLine("The folder already exists."); //Error Mensage if the folder already exists
            Log(logFile, $"Replica Folder already exist: {replicaFolder}"); //Register  the action in the log file
        }

        // Ensure Source folder exists

        if (Directory.Exists(sourceFolder))
        {
            //    Console.WriteLine("The Source folder  exists."); //Confirmation Mensage if the folder already exists
            Log(logFile, $"Source Folder  exist: {sourceFolder}"); //Register  the action in the log file
        }

    }
    static void CopyFiles(string sourceFolder, string replicaFolder, string logFile)
    {
        try
        {
            var arqSource = Directory.GetFiles(sourceFolder); //Get all the files from the Original/Source folder
            var arqDestiny = ""; //Empty
            foreach (string fileInFolder in arqSource) //Checking/Running through all the files in the folder
            {
                arqDestiny = Path.GetFileName(fileInFolder);

                File.Copy(fileInFolder, replicaFolder + "\\" + arqDestiny, true);//Copying the file(fileInFolder) to the replicaFolder(created before) with the same name(arqDestiny).
                                                                                 // "true" to overwrite even the file already exists, not necessary but if the files are changed( the contect) it keeps it updated
                Log(logFile, $"File{fileInFolder} Copied to {replicaFolder}"); //Register  the action in the lof file
            }
        }
        catch (Exception ex)
        {

            Log(logFile, $"Error during the copying process: {ex.Message}"); //Register  the action in the lof file
        }
    }
    static void Log(string logFile, string message)
    {
        string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

        // Written message in the console
        Console.WriteLine(logMessage);

        // Input in LogFile, passes thrown a new line every new mensage
        File.AppendAllText(logFile, logMessage + Environment.NewLine);
    }

    static void DeleteReplicaFolder(string replicaFolder, string logFile) //Delete Folder Method
    {
        if (Directory.Exists(replicaFolder)) //Check if the folder exists
        {
            Directory.Delete(replicaFolder, true);
            Log(logFile, $"Folder Deleted: {replicaFolder}");
        }
        else
        {
            Log(logFile, $"Folder Does not Exists");
        }
    }
    static void DeleteReplicaFiles(string replicaFolder, string logFile) //Delete Files Method
    {

        foreach (var fileInFolder in Directory.GetFiles(replicaFolder)) //Checking/Running through all the files in the folder
        {

            File.Delete(fileInFolder); //Delete the file


            Log(logFile, $"File{fileInFolder} Deleted from {replicaFolder}"); //Register  the action in the lof file
        }
    }
    static void CreateFiles(string Folder, int number, string logFile) //Create Files Method
    {

        if (File.Exists(Folder + "\\File" + number + ".txt")) //Check if the file already exists in the source folder
        {
            Log(logFile, $"File{number} already exists in {Folder}"); //Register  the action in the log file
        }
        else
        {
            File.Create(Folder + "\\File" + number + ".txt"); //Create a new file in the source folder
            Log(logFile, $"File{number} Created in {Folder}");
            
        }
    }
}
