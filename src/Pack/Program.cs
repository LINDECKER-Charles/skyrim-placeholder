using Pack;

if (args is not (["build"] or ["build", "--game", _] or ["verify"] or ["package"]))
{
    Console.Error.WriteLine("dotnet run --project src/Pack -- build [--game <dossier>] | verify | package");
    return 2;
}
try
{
    var files = await Build.AssembleAsync(args.Length == 3 ? args[2] : null);
    if (args[0] == "build") Build.Install(files);
    Build.CheckDist(files);
    if (args.Length == 3) Scripts.SaveMenu(files);
    if (args[0] == "package") Build.Package(files);
    Console.WriteLine("Skyrim Placeholders " + Build.Version + " — vérification réussie.");
    return 0;
}
catch (Exception error) when (error is IOException or InvalidDataException or HttpRequestException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
