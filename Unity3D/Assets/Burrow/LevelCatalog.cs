namespace MosaicBurrow
{
    internal sealed class LevelInfo
    {
        internal readonly string Name;
        internal readonly string[] Rows;
        internal readonly int Seats, Columns;
        internal readonly bool FrontOnly;
        internal readonly (int Lane, char Symbol, int Size, int Order)[] Deal;

        internal LevelInfo(string name, string[] rows, int seats, int columns,
            (int Lane, char Symbol, int Size, int Order)[] deal, bool frontOnly = false)
        {
            Name = name;
            Rows = rows;
            Seats = seats;
            Columns = columns;
            Deal = deal;
            FrontOnly = frontOnly;
        }
    }

    internal static class LevelCatalog
    {
        // The last number on each card gives Hint a tested preference among legal moves.
        // A picture uses the same palette and row order as its playable 3D beads.
        internal static readonly LevelInfo[] All =
        {
            // One reachable color. The first pickup under the heart exposes its red tip.
            new LevelInfo("Candy Heart", new[]
            {
                "TTTTTTT",
                "TPPTPPT",
                "TPPPRRT",
                "TPPRRRT",
                "TTRRRTT",
                "TTTRTTT",
                "TTTTTTT"
            }, 2, 3, new (int, char, int, int)[]
            {
                (0, 'T', 31, 0), (1, 'R', 9, 1), (2, 'P', 9, 2)
            }),

            // The two gold corners tempt an early move. The rest of that card
            // needs a path through the petals, so keep a seat for the cream box.
            new LevelInfo("Sunny Daisy", new[]
            {
                "HVVIIIVVH",
                "VIVIIIVIV",
                "IIIIIIIII",
                "VIIHHHIIV",
                "VVIHHHIVV",
                "VIIHHHIIV",
                "VIIVIVIIV",
                "VVVVGVVVV",
                "VGLVGVLGV",
                "VVGGGGGVV"
            }, 2, 3, new (int, char, int, int)[]
            {
                (0, 'V', 20, 0), (1, 'I', 32, 1), (2, 'H', 11, 2),
                (0, 'L', 2, 4),  (1, 'G', 9, 3),  (2, 'V', 16, 5)
            }),

            // A third seat helps manage repeated colors. Cocoa appears in both
            // the outline and the face. The moon and the bell share gold.
            new LevelInfo("Moon Cat", new[]
            {
                "HHHVVVVVVHV",
                "HHVVVVVVHHH",
                "HHHVVVVVVHV",
                "VKVVVVVVVKV",
                "VKKVVVVVKKV",
                "VKPKKKKKPKV",
                "KOOONONOOOK",
                "KOKOOOOOKOK",
                "KOOIIKIIOOK",
                "VKPIIIIIPKV",
                "VVKOIHIOKVV",
                "VVVKKKKKVVV"
            }, 3, 4, new (int, char, int, int)[]
            {
                (0, 'V', 25, 0), (1, 'K', 20, 1), (2, 'O', 20, 3), (3, 'H', 14, 8),
                (0, 'P', 4, 7),  (1, 'I', 11, 4), (2, 'V', 25, 2), (3, 'K', 11, 5),
                (1, 'N', 2, 6)
            }),

            // Only the lagoon water touches the outline. It starts on the two side edges.
            new LevelInfo("Coral Fish", new[]
            {
                "DDDDDDDDDDDDDDDD",
                "DDMMDDDDDDDMMDDD",
                "DMMMMDDDDDMMMMDD",
                "TTTTTTTTTTTTTTTT",
                "TTTTTTKKKKTTTITT",
                "TTTTTKOOIIKTTTTT",
                "TKTTKROIIOOKTITT",
                "TOKKROIIORKOKTTT",
                "TKOKROIIORKOKTTT",
                "TKOKROIIORPPKTTT",
                "TOKKROIIOROOKTTT",
                "TKTTKROIIOOKTTTT",
                "TTTTTKOOIIKTTTTT",
                "TTTTTTKKKKTTTTTT",
                "TTTTTTTTTTTTTTTT",
                "DDMMMDDDDMMMMDDD",
                "DDDDDDDDDDDDDDDD"
            }, 3, 4, new (int, char, int, int)[]
            {
                (0, 'T', 35, 0), (1, 'D', 31, 1), (2, 'K', 32, 3), (3, 'O', 26, 5),
                (0, 'M', 19, 9), (1, 'T', 35, 2), (2, 'R', 10, 6), (3, 'I', 18, 7),
                (0, 'D', 30, 8), (1, 'P', 2, 10), (2, 'T', 34, 4)
            }),

            // Three star colors also occur inside the rocket. Save a seat to keep clearing sky.
            new LevelInfo("Star Rocket", new[]
            {
                "DDDDDDDDDDDDDDDDHDDD",
                "DIDDDDDDDDDDDDDHHHVV",
                "IIIDDDDDDKKDDDDDHVVV",
                "DIDDDDDDKRRKDDVVVVVV",
                "DDDDDDDKRPPRKVVVVVVV",
                "DDDDDDKRRRPRRKVVVVVV",
                "DDDDDDKIIIIIIKVVVVPV",
                "DDHDDDKIKKKKIKVVVPPP",
                "DHHHVVKKTMMTKKVVVVPV",
                "DDHVVVKKTMMTKKVVVVVV",
                "VVVVVVKKTTTTKKVVVVVV",
                "VVVVVVKIKKKKIKVVVVVV",
                "VVVVVKKIIIIBIKKVVVVV",
                "PVVVKRKIIIIBIKRKVVVV",
                "PPVKRPKIIIIBIKPRKVVV",
                "PVVKRRKIIIIBIKRRKVDD",
                "VVVKRRKKRRRRKKRRKDDD",
                "VVVKRKVKOOOOKVKRKDDD",
                "VVVKKVVKOHHOKDDKKDDD",
                "VVVVVVVVKHHKDDDDDDID",
                "VVVVVVVVKHHKDDDDDIII",
                "VVHVVVDDDKKDDDDDDDID",
                "VHHHDDDDDDDDDDDDDDDD",
                "VVHDDDDDDDDDDDDDDDDD"
            }, 3, 5, new (int, char, int, int)[]
            {
                (0, 'D', 37, 0), (1, 'H', 21, 13), (2, 'V', 33, 1), (3, 'I', 20, 11), (4, 'P', 14, 14),
                (0, 'K', 36, 3), (1, 'V', 34, 2), (2, 'R', 27, 10), (3, 'D', 37, 4), (4, 'V', 33, 5),
                (0, 'V', 33, 7), (1, 'D', 37, 6), (2, 'I', 20, 12), (3, 'K', 38, 9), (4, 'D', 38, 8),
                (0, 'B', 4, 18), (1, 'T', 8, 16), (2, 'M', 4, 17), (3, 'O', 6, 15)
            }),

            new LevelInfo("Berry Swirl", BerryPicture.Rows, 5, 5, BerryDeck.Deal),

            // The second outline card has exposed targets from the start.
            // Sending the turquoise sky brings it to the front of its lane.
            new LevelInfo("Ruby Cap", new[]
            {
                "TTTKKKTTT",
                "TTKRRRKTT",
                "TKIIRRIKT",
                "TKIRRIIKT",
                "KRRRRRRRK",
                "KRIIRRIRK",
                "KKKKKKKKK",
                "TTKIIIKTT",
                "TTKIIIKTT",
                "TTTKKKTTT"
            }, 2, 3, new (int, char, int, int)[]
            {
                (0, 'T', 28, 0), (1, 'K', 15, 1), (2, 'R', 18, 3),
                (0, 'K', 14, 2), (1, 'I', 15, 4)
            }, frontOnly: true)
        };
    }
}
