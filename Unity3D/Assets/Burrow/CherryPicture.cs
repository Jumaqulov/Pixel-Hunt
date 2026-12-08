using System.Collections.Generic;

namespace MosaicBurrow
{
    internal static class CherryPicture
    {
        internal const int Width = 28;
        internal const int Height = 22;

        internal static readonly string[] Rows =
        {
            "dddddddddddddddddddddddddddd",
            "ddddddddddddddddddLLLddYYddd",
            "ddddddddddddddddLLLLLVYuuuYd",
            "ddddddddddddddVLLLLGGYuuuuYd",
            "ccccccccccccVVLLGGGGcYuuuuYc",
            "cccchhcccccVGGVGGGccccYuuuYc",
            "cchhhhhhccVGVccccVGccccffccc",
            "cchhhhhhccVGccccccGVfffffffc",
            "bbbbbbbbbVGbbbbbbbbGffffffbb",
            "bbbbbbbbmmmbbbbbbbmmmbbbbbbb",
            "bbbbbbmPRRRRmbbbPPPPRRRbbbbb",
            "bbbbbPPPPRRRRRbPHHPPRRRRbbbb",
            "uuuumPHHPRRRRRmRHHRRRRRRRuuu",
            "yyyyPRHRRRRRRRRRHRRRRRRRRyyy",
            "yyyrRRRRRRRRmmmRRRRRRRRRRyyy",
            "yyyrRRRRRRRRRmmRRRRRRRRmRyyy",
            "yyyyRRRRRRRRRmrmmRRRRRmmmyyy",
            "YYpprRRRRmmmmmfrmmmmmmmmppYY",
            "YYnnprmmmmmmmfffrmmmmmmppnYY",
            "YYYnnhprmmrrfffffffrrppnnzzY",
            "YYPRRnnhhhhhhhhhhhhhhnnPRRYY",
            "ooRRrzzzznnnnnnnnnnzzzzrRRoo",
        };

        // Shades of a subject stay together so the picture has depth and each crew has a clear role.
        internal static readonly Dictionary<char, (int Crew, string Hex)> Palette = new()
        {
            ['d'] = (3, "#54ABE5"),
            ['c'] = (3, "#81D0F0"),
            ['b'] = (3, "#B3E8F4"),
            ['f'] = (3, "#D4EFF5"),
            ['h'] = (3, "#ECFAFC"),
            ['u'] = (0, "#FFF1BE"),
            ['y'] = (0, "#F5D591"),
            ['Y'] = (0, "#F3C66A"),
            ['o'] = (0, "#CF9046"),
            ['z'] = (4, "#8585AE"),
            ['n'] = (4, "#A0A6CF"),
            ['p'] = (4, "#CDD6EF"),
            ['V'] = (2, "#346B3C"),
            ['G'] = (2, "#61AB43"),
            ['L'] = (2, "#A2D95B"),
            ['r'] = (1, "#8D244D"),
            ['m'] = (1, "#B53153"),
            ['R'] = (1, "#E74760"),
            ['P'] = (1, "#FA667B"),
            ['H'] = (1, "#FFD1C5"),
        };
    }
}
