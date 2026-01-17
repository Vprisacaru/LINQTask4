using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

static class DirectoryHelper
{
    public static string[] GetFileNamesFromDirectories(List<string> paths)
    {
        return paths
            .Where(Directory.Exists)
            .SelectMany(Directory.GetFiles)
            .Select(Path.GetFileName)
            .ToArray();
    }
}

class Program
{
    static void Main()
    {
        var dirs = new List<string>
        {
            @"C:\Windows",
            @"C:\NuExista"
        };

        var files = DirectoryHelper.GetFileNamesFromDirectories(dirs);

        foreach (var f in files)
            Console.WriteLine(f);
    }
}
