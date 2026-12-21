using Mutagen.Bethesda;
using Noggog;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;

internal static class EchoesOfApocryphaPatch
{
    private static readonly FormKey Weather = FormKey.Factory("034CFB:Dragonborn.esm");
    private static readonly FormKey Neighbor = FormKey.Factory("01DFF5:Dragonborn.esm");
    private static readonly FormKey BrokenSound = FormKey.Factory("0FB625:Dragonborn.esm");
    private static readonly ModKey Unofficial = ModKey.FromNameAndExtension("Unofficial Skyrim Special Edition Patch.esp");

    internal static void Apply(IPatcherState<ISkyrimMod, ISkyrimModGetter> state)
    {
        var enabled = state.LoadOrder.ListedOrder.Where(x => x.Enabled && x.Mod is not null).Select(x => x.Mod!).ToArray();
        var dragonborn = enabled.SingleOrDefault(x => x.ModKey == Weather.ModKey);
        var fixes = enabled.SingleOrDefault(x => x.ModKey == Unofficial);
        if (dragonborn is null || !dragonborn.Weathers.ContainsKey(Weather) || !dragonborn.Weathers.ContainsKey(Neighbor) ||
            fixes is null || !fixes.Weathers.TryGetValue(Weather, out var donor) || donor.IsDeleted ||
            donor.Sounds.Count != 0 || fixes.Weathers.ContainsKey(Neighbor))
            throw new InvalidOperationException("Expected both Dragonborn weather records, the explicit empty USSEP correction and no USSEP override of the neighboring weather.");
        IWeatherGetter Winner(FormKey id) => state.PatchMod.Weathers.TryGetValue(id, out var prior) ? prior :
            enabled.Last(m => m.Weathers.ContainsKey(id)).Weathers[id];
        var winner = Winner(Weather);
        var neighbor = Winner(Neighbor);
        if (winner.IsDeleted || neighbor.IsDeleted)
            throw new InvalidOperationException("A required weather record was deleted.");
        if (winner.Sounds.Count == 0) return;
        if (state.PatchMod.SoundDescriptors.ContainsKey(BrokenSound) || enabled.Any(m => m.SoundDescriptors.ContainsKey(BrokenSound)))
            throw new InvalidOperationException("The sound now has a descriptor in this load order. Review the weather audio before removing it.");
        if (neighbor.Sounds.Count != 0 || winner.Sounds.Count != 1 || winner.Sounds[0].Sound.FormKey != BrokenSound ||
            Convert.ToUInt32(winner.Sounds[0].Type) != 0)
            throw new InvalidOperationException("Unrecognized sound configuration. Review the winning weather before changing its audio.");
        var before = winner.DeepCopy();
        var output = state.PatchMod.Weathers.GetOrAddAsOverride(winner);
        output.Sounds.Clear();
        if (output.FormKey != Weather || output.Sounds.Count != 0 ||
            !WeatherMixIn.Equals(before, output, new Weather.TranslationMask(true) { Sounds = false }))
            throw new InvalidOperationException("Weather fields outside Sounds changed.");
    }
}
