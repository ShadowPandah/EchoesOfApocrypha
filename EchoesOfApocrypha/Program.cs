using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;

if (args.Length == 0 || args[0] is "-h" or "--help")
{
    Console.WriteLine("Echoes of Apocrypha — Remove one invalid sound reference from an Apocrypha weather.");
    Console.WriteLine("Run from a Skyrim Special Edition Synthesis group. See README.md for the required sources.");
    return args.Length == 0 ? 2 : 0;
}

return await SynthesisPipeline.Instance
    .AddPatch<ISkyrimMod, ISkyrimModGetter>(EchoesOfApocryphaPatch.Apply)
    .SetTypicalOpen(GameRelease.SkyrimSE, "EchoesOfApocrypha.esp")
    .Run(args);
